using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

/// <summary>
/// Subscriptions: a user buys a plan for one parking or one zone and pays through the same Stripe flow as reservations.
/// A paid subscription is never cancelled; it expires. An admin only views them.
/// </summary>
public class SubscriptionService : BaseReadService<Subscription, SubscriptionResponse, SubscriptionSearch>, ISubscriptionService
{
    private static readonly TimeSpan UnpaidLifetime = TimeSpan.FromDays(1);
    private readonly IAuthenticatedUserAccessor _currentUser;

    public SubscriptionService(ParkNowDbContext dbContext, IMapper mapper, IAuthenticatedUserAccessor currentUser)
        : base(dbContext, mapper)
    {
        _currentUser = currentUser;
    }

    protected override string EntityDisplayName => "Pretplata";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "CreatedAt", "StartDate", "EndDate" };

    protected override string DefaultSort => "CreatedAt desc";

    protected override IQueryable<Subscription> IncludeRelatedEntities(IQueryable<Subscription> query, SubscriptionSearch search) => WithIncludes(query);

    protected override IQueryable<Subscription> IncludeDetails(IQueryable<Subscription> query) => Scope(WithIncludes(query));

    private static IQueryable<Subscription> WithIncludes(IQueryable<Subscription> query) => query
        .Include(s => s.User)
        .Include(s => s.SubscriptionPlan)
        .Include(s => s.Parking).ThenInclude(p => p!.City)
        .Include(s => s.Zone).ThenInclude(z => z!.City);

    private IQueryable<Subscription> Scope(IQueryable<Subscription> query)
        => _currentUser.IsInRole(Roles.Admin) ? query : query.Where(s => s.UserId == _currentUser.GetRequiredUserId());

    protected override IQueryable<Subscription> ApplyFilters(IQueryable<Subscription> query, SubscriptionSearch search)
    {
        query = Scope(query);
        if (_currentUser.IsInRole(Roles.Admin) && search.UserId.HasValue) query = query.Where(s => s.UserId == search.UserId);
        if (!string.IsNullOrWhiteSpace(search.FTS))
        {
            var text = search.FTS.Trim();
            query = query.Where(s => (s.User.FirstName + " " + s.User.LastName).Contains(text) || s.User.Email.Contains(text));
        }

        if (search.SubscriptionPlanId.HasValue) query = query.Where(s => s.SubscriptionPlanId == search.SubscriptionPlanId);
        if (search.Status.HasValue) query = query.Where(s => s.Status == search.Status);
        return query;
    }

    protected override Task EnrichAsync(IReadOnlyList<SubscriptionResponse> items, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetUserId();
        foreach (var item in items)
        {
            var isOwner = item.UserId == userId;
            item.CanPay = isOwner && item.Status == SubscriptionStatus.PendingPayment;
            item.CanRenew = isOwner && item.Status == SubscriptionStatus.Active;
        }

        return Task.CompletedTask;
    }

    public async Task<SubscriptionResponse> InsertAsync(SubscriptionInsertRequest request, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        if (request.ParkingId.HasValue == request.ZoneId.HasValue)
        {
            throw new ClientException("Odaberite parking ili zonu (tačno jedno).");
        }

        var plan = await _dbContext.SubscriptionPlans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.SubscriptionPlanId, cancellationToken)
            ?? throw new ClientException("Odabrani plan ne postoji.");
        if (!plan.IsActive)
        {
            throw new ClientException($"Plan \"{plan.Name}\" trenutno nije dostupan.");
        }

        if (request.ParkingId.HasValue && !await _dbContext.Parkings.AnyAsync(p => p.Id == request.ParkingId && p.IsActive, cancellationToken))
        {
            throw new ClientException("Odabrani parking ne postoji.");
        }

        if (request.ZoneId.HasValue && !await _dbContext.Zones.AnyAsync(z => z.Id == request.ZoneId, cancellationToken))
        {
            throw new ClientException("Odabrana zona ne postoji.");
        }

        // Pressing "Kupi" twice must not create two unpaid subscriptions.
        var existing = await _dbContext.Subscriptions.AsNoTracking()
            .Where(s => s.UserId == userId && s.Status == SubscriptionStatus.PendingPayment && s.SubscriptionPlanId == plan.Id
                && s.ParkingId == request.ParkingId && s.ZoneId == request.ZoneId)
            .Select(s => (int?)s.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existing.HasValue)
        {
            return await GetByIdAsync(existing.Value, cancellationToken);
        }

        var subscription = new Subscription
        {
            UserId = userId,
            SubscriptionPlanId = plan.Id,
            ParkingId = request.ParkingId,
            ZoneId = request.ZoneId,
            Status = SubscriptionStatus.PendingPayment,
            PricePaid = plan.Price,
            DiscountPercent = plan.DiscountPercent
        };
        _dbContext.Subscriptions.Add(subscription);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(subscription.Id, cancellationToken);
    }

    public async Task<bool> ActivateInCurrentTransactionAsync(int subscriptionId, CancellationToken cancellationToken = default)
    {
        var subscription = await _dbContext.Subscriptions.Include(s => s.SubscriptionPlan)
            .FirstOrDefaultAsync(s => s.Id == subscriptionId, cancellationToken)
            ?? throw new NotFoundException("Pretplata nije pronađena.");
        if (subscription.Status == SubscriptionStatus.Active)
        {
            return false;
        }

        var now = DateTime.UtcNow;
        var currentEnd = await _dbContext.Subscriptions
            .Where(s => s.Id != subscription.Id && s.UserId == subscription.UserId && s.Status == SubscriptionStatus.Active
                && s.ParkingId == subscription.ParkingId && s.ZoneId == subscription.ZoneId && s.EndDate > now)
            .MaxAsync(s => s.EndDate, cancellationToken);

        subscription.StartDate = currentEnd ?? now;
        subscription.EndDate = subscription.StartDate.Value.AddDays(subscription.SubscriptionPlan.DurationDays);
        subscription.Status = SubscriptionStatus.Active;

        _dbContext.Notifications.Add(new Notification
        {
            UserId = subscription.UserId,
            Type = NotificationType.SubscriptionActivated,
            Title = "Pretplata aktivirana",
            Body = $"Pretplata \"{subscription.SubscriptionPlan.Name}\" ({subscription.DiscountPercent}% popusta) važi od " +
                $"{Pricing.LocalTime.ToLocal(subscription.StartDate.Value):dd.MM.yyyy.} do {Pricing.LocalTime.ToLocal(subscription.EndDate.Value):dd.MM.yyyy.}"
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int> ExpireAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var unpaidBefore = now - UnpaidLifetime;
        var due = await _dbContext.Subscriptions
            .Where(s => (s.Status == SubscriptionStatus.Active && s.EndDate <= now) ||
                (s.Status == SubscriptionStatus.PendingPayment && s.CreatedAt <= unpaidBefore &&
                 !_dbContext.Payments.Any(p => p.SubscriptionId == s.Id && p.Status == PaymentStatus.Succeeded)))
            .ToListAsync(cancellationToken);

        foreach (var subscription in due)
        {
            subscription.Status = SubscriptionStatus.Expired;
        }

        if (due.Count > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return due.Count;
    }
}
