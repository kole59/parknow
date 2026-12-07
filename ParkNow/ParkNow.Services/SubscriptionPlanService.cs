using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

public class SubscriptionPlanService
    : BaseCRUDService<SubscriptionPlan, SubscriptionPlanResponse, SubscriptionPlanSearch, SubscriptionPlanUpsertRequest, SubscriptionPlanUpsertRequest>,
      ISubscriptionPlanService
{
    public SubscriptionPlanService(ParkNowDbContext dbContext, IMapper mapper, IValidator<SubscriptionPlanUpsertRequest> validator)
        : base(dbContext, mapper, validator, validator)
    {
    }

    protected override string EntityDisplayName => "Plan pretplate";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "Name", "DurationDays", "Price", "DiscountPercent" };

    protected override string DefaultSort => "DurationDays asc";

    protected override IQueryable<SubscriptionPlan> ApplyFilters(IQueryable<SubscriptionPlan> query, SubscriptionPlanSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(p => p.Name.Contains(search.Name.Trim()));
        }

        if (search.IsActive.HasValue)
        {
            query = query.Where(p => p.IsActive == search.IsActive);
        }

        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<SubscriptionPlanResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var all = await _dbContext.Subscriptions.Where(s => ids.Contains(s.SubscriptionPlanId))
            .GroupBy(s => s.SubscriptionPlanId).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        var active = await _dbContext.Subscriptions.Where(s => ids.Contains(s.SubscriptionPlanId) && s.Status == SubscriptionStatus.Active)
            .GroupBy(s => s.SubscriptionPlanId).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);

        foreach (var item in items)
        {
            item.ActiveSubscriptionCount = active.Count(item.Id);
        }

        DeleteGuard.Apply(items, p =>
            all.Count(p.Id) > 0
                ? $"Plan se ne može obrisati jer je vezan za {DeleteGuard.Plural(all.Count(p.Id), "pretplatu", "pretplate", "pretplata")}. Umjesto toga ga deaktivirajte."
                : null);
    }

    protected override Task BeforeInsertAsync(SubscriptionPlanUpsertRequest request, SubscriptionPlan entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    protected override Task BeforeUpdateAsync(SubscriptionPlanUpsertRequest request, SubscriptionPlan entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    protected override async Task BeforeDeleteAsync(SubscriptionPlan entity, CancellationToken cancellationToken)
    {
        var response = new SubscriptionPlanResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }
    }

    private async Task NormalizeAndCheckAsync(SubscriptionPlan entity, CancellationToken cancellationToken)
    {
        entity.Name = entity.Name.Trim();
        if (await _dbContext.SubscriptionPlans.AnyAsync(p => p.Name == entity.Name && p.Id != entity.Id, cancellationToken))
        {
            throw new ClientException($"Plan '{entity.Name}' već postoji.");
        }
    }
}
