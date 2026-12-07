using System.Data;
using FluentValidation;
using MapsterMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Messages;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;
using ParkNow.Services.Messaging;
using ParkNow.Services.Options;
using ParkNow.Services.Realtime;
using ParkNow.Services.Reservations;
using ParkNow.Services.ReservationStateMachine;

namespace ParkNow.Services;

/// <summary>
/// Reservations: reading (own for a user, all for an admin), quote, create and every status change.
/// Each change runs in one explicit transaction through the state machine; messages go out only after the commit.
/// </summary>
public class ReservationService : BaseReadService<Reservation, ReservationResponse, ReservationSearch>, IReservationService
{
    private readonly IAuthenticatedUserAccessor _currentUser;
    private readonly ReservationStateFactory _states;
    private readonly IReservationPricingService _pricing;
    private readonly IValidator<ReservationInsertRequest> _insertValidator;
    private readonly IValidator<ReservationQuoteRequest> _quoteValidator;
    private readonly RefundPolicy _refundPolicy;
    private readonly IMessagePublisher _publisher;
    private readonly ReservationOptions _options;
    private readonly ILogger<ReservationService> _logger;
    private readonly RealtimeDispatcher _realtime;

    public ReservationService(
        ParkNowDbContext dbContext,
        IMapper mapper,
        IAuthenticatedUserAccessor currentUser,
        ReservationStateFactory states,
        IReservationPricingService pricing,
        IValidator<ReservationInsertRequest> insertValidator,
        IValidator<ReservationQuoteRequest> quoteValidator,
        RefundPolicy refundPolicy,
        IMessagePublisher publisher,
        IOptions<ReservationOptions> options,
        ILogger<ReservationService> logger,
        RealtimeDispatcher realtime)
        : base(dbContext, mapper)
    {
        _realtime = realtime;
        _currentUser = currentUser;
        _states = states;
        _pricing = pricing;
        _insertValidator = insertValidator;
        _quoteValidator = quoteValidator;
        _refundPolicy = refundPolicy;
        _publisher = publisher;
        _options = options.Value;
        _logger = logger;
    }

    protected override string EntityDisplayName => "Rezervacija";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "StartTime", "EndTime", "CreatedAt", "TotalPrice", "Code" };

    protected override string DefaultSort => "StartTime desc";

    protected override IQueryable<Reservation> IncludeRelatedEntities(IQueryable<Reservation> query, ReservationSearch search) => WithListIncludes(query);

    protected override IQueryable<Reservation> IncludeDetails(IQueryable<Reservation> query) => Scope(WithListIncludes(query));

    private static IQueryable<Reservation> WithListIncludes(IQueryable<Reservation> query) => query
        .Include(r => r.User)
        .Include(r => r.ParkingSpot).ThenInclude(s => s.Parking).ThenInclude(p => p.City)
        .Include(r => r.ParkingSpot).ThenInclude(s => s.Parking).ThenInclude(p => p.Zone)
        .Include(r => r.Vehicle).ThenInclude(v => v.VehicleType)
        .Include(r => r.Status)
        .Include(r => r.Event)
        .Include(r => r.PromoCode);

    /// <summary>A regular user sees only their own reservations; others look like they do not exist.</summary>
    private IQueryable<Reservation> Scope(IQueryable<Reservation> query)
        => _currentUser.IsInRole(Roles.Admin) ? query : query.Where(r => r.UserId == _currentUser.GetRequiredUserId());

    protected override IQueryable<Reservation> ApplyFilters(IQueryable<Reservation> query, ReservationSearch search)
    {
        query = Scope(query);
        if (_currentUser.IsInRole(Roles.Admin) && search.UserId.HasValue)
        {
            query = query.Where(r => r.UserId == search.UserId);
        }

        if (!string.IsNullOrWhiteSpace(search.FTS))
        {
            var text = search.FTS.Trim();
            query = query.Where(r => r.Code.Contains(text) || r.Vehicle.LicensePlate.Contains(text) ||
                (r.User.FirstName + " " + r.User.LastName).Contains(text));
        }

        if (!string.IsNullOrWhiteSpace(search.LicensePlate)) query = query.Where(r => r.Vehicle.LicensePlate.Contains(search.LicensePlate.Trim()));
        if (search.DateFrom.HasValue) query = query.Where(r => r.EndTime > search.DateFrom);
        if (search.DateTo.HasValue) query = query.Where(r => r.StartTime < search.DateTo);
        if (search.CityId.HasValue) query = query.Where(r => r.ParkingSpot.Parking.CityId == search.CityId);
        if (search.ZoneId.HasValue) query = query.Where(r => r.ParkingSpot.Parking.ZoneId == search.ZoneId);
        if (search.ParkingId.HasValue) query = query.Where(r => r.ParkingSpot.ParkingId == search.ParkingId);
        if (search.Status.HasValue) query = query.Where(r => r.Status.Code == search.Status);

        if (search.IsActive.HasValue)
        {
            var now = DateTime.UtcNow;
            System.Linq.Expressions.Expression<Func<Reservation, bool>> active = r => r.EndTime > now &&
                (r.Status.Code == ReservationStatusCode.Confirmed ||
                 (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now));
            query = search.IsActive.Value ? query.Where(active) : query.Where(r => !(r.EndTime > now &&
                (r.Status.Code == ReservationStatusCode.Confirmed ||
                 (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now))));
        }

        return query;
    }

    public override async Task<ReservationResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await base.GetByIdAsync(id, cancellationToken);
        response.AuditLog = await _dbContext.ReservationAuditLogs.AsNoTracking()
            .Where(a => a.ReservationId == id)
            .OrderBy(a => a.ChangedAt).ThenBy(a => a.Id)
            .Select(a => new ReservationAuditLogResponse
            {
                FromStatusName = a.FromStatus != null ? a.FromStatus.Name : null,
                ToStatusName = a.ToStatus.Name,
                ToStatusColorHex = a.ToStatus.ColorHex,
                ChangedBy = a.ChangedByUser != null ? a.ChangedByUser.FirstName + " " + a.ChangedByUser.LastName : "Sistem",
                ChangedAt = a.ChangedAt,
                Reason = a.Reason
            })
            .ToListAsync(cancellationToken);
        return response;
    }

    protected override async Task EnrichAsync(IReadOnlyList<ReservationResponse> items, CancellationToken cancellationToken)
    {
        if (items.Count == 0)
        {
            return;
        }

        var ids = items.Select(i => i.Id).ToList();
        var paidStatuses = new[] { PaymentStatus.Succeeded, PaymentStatus.Refunded, PaymentStatus.PartiallyRefunded };
        var paid = await _dbContext.Payments.AsNoTracking()
            .Where(p => p.ReservationId != null && ids.Contains(p.ReservationId.Value) && paidStatuses.Contains(p.Status))
            .GroupBy(p => p.ReservationId!.Value)
            .Select(g => new { ReservationId = g.Key, Amount = g.Sum(p => p.AmountReceived ?? p.Amount) })
            .ToDictionaryAsync(x => x.ReservationId, x => x.Amount, cancellationToken);
        var refunded = await _dbContext.Refunds.AsNoTracking()
            .Where(r => ids.Contains(r.ReservationId) && r.Status != RefundStatus.Failed)
            .GroupBy(r => r.ReservationId)
            .Select(g => new { ReservationId = g.Key, Amount = g.Sum(r => r.Amount) })
            .ToDictionaryAsync(x => x.ReservationId, x => x.Amount, cancellationToken);
        // One review per user and parking, so any reservation at an already reviewed parking counts as reviewed.
        var userIds = items.Select(i => i.UserId).Distinct().ToList();
        var parkingIds = items.Select(i => i.ParkingId).Distinct().ToList();
        var reviewedPairs = await _dbContext.Reviews.AsNoTracking()
            .Where(r => userIds.Contains(r.UserId) && parkingIds.Contains(r.ParkingId))
            .Select(r => new { r.UserId, r.ParkingId })
            .ToListAsync(cancellationToken);

        var userId = _currentUser.GetUserId();
        var isAdmin = _currentUser.IsInRole(Roles.Admin);
        var now = DateTime.UtcNow;

        foreach (var item in items)
        {
            item.IsPaid = paid.ContainsKey(item.Id);
            item.AmountPaid = item.IsPaid ? paid[item.Id] : null;
            item.AmountRefunded = refunded.TryGetValue(item.Id, out var r) ? r : null;

            var isOwner = userId == item.UserId;
            var stub = new Reservation { UserId = item.UserId, StartTime = item.StartTime, EndTime = item.EndTime, PaymentDeadline = item.PaymentDeadline };
            var context = new ReservationActionContext(isOwner, isAdmin, item.IsPaid, reviewedPairs.Any(p => p.UserId == item.UserId && p.ParkingId == item.ParkingId), now);
            item.AllowedActions = _states.Get(item.StatusCode).GetAllowedActions(stub, context).ToList();
            item.CanReview = item.AllowedActions.Contains(ReservationActions.Review);

            if (item.AllowedActions.Contains(ReservationActions.Cancel))
            {
                if (item.StatusCode == ReservationStatusCode.Confirmed)
                {
                    var decision = _refundPolicy.Evaluate(item.AmountPaid ?? 0m, item.StartTime, now, isAdmin && !isOwner);
                    item.CancelRefundPreview = new CancelRefundPreview { Percent = decision.Percent, Amount = decision.Amount, Message = decision.Message };
                }
                else
                {
                    item.CancelRefundPreview = new CancelRefundPreview { Message = "Rezervacija nije plaćena, pa otkazivanje nema povrata." };
                }
            }
        }
    }

    public async Task<ReservationQuoteResponse> QuoteAsync(ReservationQuoteRequest request, CancellationToken cancellationToken = default)
    {
        await _quoteValidator.ValidateAndThrowAsync(request, cancellationToken);
        var quote = await _pricing.QuoteAsync(_currentUser.GetRequiredUserId(), request.ParkingId, request.StartTime, request.EndTime,
            request.EventId, request.PromoCode, cancellationToken);

        var response = _mapper.Map<ReservationQuoteResponse>(quote.Breakdown);
        response.ParkingId = request.ParkingId;
        response.StartTime = request.StartTime;
        response.EndTime = request.EndTime;
        response.SubscriptionDiscount = quote.SubscriptionDiscount;
        response.SubscriptionName = quote.SubscriptionName;
        response.PromoDiscount = quote.PromoDiscount;
        response.PromoCode = quote.PromoCode;
        response.TotalPrice = quote.TotalPrice;
        response.EventId = quote.EventId;
        response.EventName = quote.EventName;
        return response;
    }

    public async Task<ReservationResponse> InsertAsync(ReservationInsertRequest request, CancellationToken cancellationToken = default)
    {
        await _insertValidator.ValidateAndThrowAsync(request, cancellationToken);
        var userId = _currentUser.GetRequiredUserId();

        Reservation reservation;
        try
        {
            // Serializable: the overlap check and the insert are atomic, so two users cannot book the same spot and time.
            await using var transaction = await BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            reservation = await _states.Get(null).InsertAsync(request, userId, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception ex) when (IsConcurrencyConflict(ex))
        {
            _logger.LogWarning(ex, "Concurrent booking of spot {SpotId}", request.ParkingSpotId);
            throw new ClientException("Mjesto je upravo rezervisao neko drugi. Odaberite drugo mjesto ili pokušajte ponovo.");
        }

        _logger.LogInformation("Reservation {Code} created by user {UserId}", reservation.Code, userId);
        await PublishStatusChangedAsync(reservation.Id, null, null, null, cancellationToken);
        return await GetByIdAsync(reservation.Id, cancellationToken);
    }

    public async Task<ReservationResponse> CancelAsync(int id, ReservationCancelRequest request, CancellationToken cancellationToken = default)
    {
        var actor = new ReservationActor(_currentUser.GetRequiredUserId(), _currentUser.IsInRole(Roles.Admin));

        CancellationResult result;
        string oldStatus;
        await using (var transaction = await BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken))
        {
            var reservation = await LoadForChangeAsync(id, cancellationToken);
            if (!actor.IsAdmin && reservation.UserId != actor.UserId)
            {
                throw new NotFoundException("Rezervacija nije pronađena.");
            }

            oldStatus = reservation.Status.Name;
            result = await _states.Get(reservation.Status.Code).CancelAsync(reservation, actor, request.Reason, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        _logger.LogInformation("Reservation {Id} cancelled by user {UserId}, refund {Amount}", id, actor.UserId, result.RefundAmount);
        await PublishStatusChangedAsync(id, oldStatus, null, result.RefundAmount, cancellationToken);
        if (result.RefundAmount > 0)
        {
            await PublishRefundIssuedAsync(id, cancellationToken);
        }

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task ConfirmPaymentAsync(int reservationId, CancellationToken cancellationToken = default)
    {
        string? oldStatus;
        await using (var transaction = await BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken))
        {
            oldStatus = await ConfirmPaymentInCurrentTransactionAsync(reservationId, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        if (oldStatus != null)
        {
            await PublishStatusChangedAsync(reservationId, oldStatus, cancellationToken);
        }
    }

    public async Task<string?> ConfirmPaymentInCurrentTransactionAsync(int reservationId, CancellationToken cancellationToken = default)
    {
        var reservation = await LoadForChangeAsync(reservationId, cancellationToken);
        if (reservation.Status.Code == ReservationStatusCode.Confirmed)
        {
            return null; // Idempotent: webhook and verification may both arrive.
        }

        var oldStatus = reservation.Status.Name;
        await _states.Get(reservation.Status.Code).ConfirmPaymentAsync(reservation, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return oldStatus;
    }

    public Task PublishStatusChangedAsync(int reservationId, string? oldStatus, CancellationToken cancellationToken = default)
        => PublishStatusChangedAsync(reservationId, oldStatus, null, null, cancellationToken);

    public async Task<int> ExpireOverdueAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var ids = await _dbContext.Reservations
            .Where(r => r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline <= now)
            .Where(r => !_dbContext.Payments.Any(p => p.ReservationId == r.Id && p.Status == PaymentStatus.Succeeded))
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);

        return await RunForEachAsync(ids, "expire", (state, r, ct) => state.ExpireAsync(r, ct), PendingReservationState.ExpiredReason, cancellationToken);
    }

    public async Task<int> CompleteFinishedAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var ids = await _dbContext.Reservations
            .Where(r => r.Status.Code == ReservationStatusCode.Confirmed && r.EndTime <= now)
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);

        return await RunForEachAsync(ids, "complete", (state, r, ct) => state.CompleteAsync(r, ct), null, cancellationToken);
    }

    public async Task<int> NotifyEndingSoonAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var limit = now.AddMinutes(_options.EndingSoonMinutes);
        var due = await _dbContext.Reservations
            .Where(r => r.Status.Code == ReservationStatusCode.Confirmed && r.StartTime <= now && r.EndTime > now && r.EndTime <= limit)
            .Where(r => !_dbContext.Notifications.Any(n => n.ReservationId == r.Id && n.Type == NotificationType.ReservationEndingSoon))
            .Select(r => new { r.Id, r.UserId, r.Code, r.EndTime, Parking = r.ParkingSpot.Parking.Name, Spot = r.ParkingSpot.Label, r.User.Email, r.User.FirstName })
            .ToListAsync(cancellationToken);

        foreach (var r in due)
        {
            var minutes = Math.Max(1, (int)Math.Round((r.EndTime - now).TotalMinutes));
            _dbContext.Notifications.Add(new Notification
            {
                UserId = r.UserId,
                ReservationId = r.Id,
                Type = NotificationType.ReservationEndingSoon,
                Title = "Rezervacija uskoro ističe",
                Body = $"Rezervacija {r.Code} ({r.Parking}, mjesto {r.Spot}) ističe za {minutes} min."
            });
        }

        if (due.Count > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            await _realtime.FlushNotificationsAsync(cancellationToken);
            foreach (var r in due)
            {
                await PublishSafeAsync(new ReservationEndingSoon
                {
                    ReservationId = r.Id,
                    ReservationCode = r.Code,
                    Email = r.Email,
                    FirstName = r.FirstName,
                    ParkingName = r.Parking,
                    SpotLabel = r.Spot,
                    EndTime = r.EndTime
                }, cancellationToken);
            }
        }

        return due.Count;
    }

    private async Task<int> RunForEachAsync(
        List<int> ids, string action, Func<BaseReservationState, Reservation, CancellationToken, Task> transition, string? reason, CancellationToken cancellationToken)
    {
        var done = 0;
        foreach (var id in ids)
        {
            try
            {
                string oldStatus;
                await using (var transaction = await BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken))
                {
                    var reservation = await LoadForChangeAsync(id, cancellationToken);
                    oldStatus = reservation.Status.Name;
                    await transition(_states.Get(reservation.Status.Code), reservation, cancellationToken);
                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                }

                done++;
                await PublishStatusChangedAsync(id, oldStatus, reason, null, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // One bad record must not stop the others; it is retried on the next run.
                _logger.LogError(ex, "Lifecycle {Action} failed for reservation {Id}", action, id);
                _dbContext.DiscardSavedNotifications();
            }
            finally
            {
                _dbContext.ChangeTracker.Clear();
            }
        }

        return done;
    }

    private async Task<Reservation> LoadForChangeAsync(int id, CancellationToken cancellationToken)
        => await _dbContext.Reservations
            .Include(r => r.Status)
            .Include(r => r.ParkingSpot).ThenInclude(s => s.Parking)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new NotFoundException("Rezervacija nije pronađena.");

    private async Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction> BeginTransactionAsync(IsolationLevel level, CancellationToken cancellationToken)
        => _dbContext.Database.IsRelational()
            ? await _dbContext.Database.BeginTransactionAsync(level, cancellationToken)
            : await _dbContext.Database.BeginTransactionAsync(cancellationToken);

    private static bool IsConcurrencyConflict(Exception ex)
    {
        for (var e = ex; e != null; e = e.InnerException)
        {
            // 1205: deadlock victim (two serializable inserts), 2601/2627: unique index violation.
            if (e is SqlException { Number: 1205 or 2601 or 2627 })
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>After the commit: live events for the apps and a message for the Worker (e-mail). Failures are logged and never undo the change.</summary>
    private async Task PublishStatusChangedAsync(int reservationId, string? oldStatus, string? reason, decimal? refundAmount, CancellationToken cancellationToken)
    {
        await _realtime.ReservationChangedAsync(reservationId, cancellationToken);
        try
        {
            var message = await _dbContext.Reservations.AsNoTracking()
                .Where(r => r.Id == reservationId)
                .Select(r => new ReservationStatusChanged
                {
                    ReservationId = r.Id,
                    ReservationCode = r.Code,
                    UserId = r.UserId,
                    Email = r.User.Email,
                    FirstName = r.User.FirstName,
                    ParkingName = r.ParkingSpot.Parking.Name,
                    SpotLabel = r.ParkingSpot.Label,
                    LicensePlate = r.Vehicle.LicensePlate,
                    StartTime = r.StartTime,
                    EndTime = r.EndTime,
                    NewStatus = r.Status.Name,
                    NewStatusCode = r.Status.Code,
                    TotalPrice = r.TotalPrice,
                    PaymentDeadline = r.PaymentDeadline,
                    Reason = _dbContext.ReservationAuditLogs.Where(a => a.ReservationId == r.Id).OrderByDescending(a => a.Id).Select(a => a.Reason).FirstOrDefault()
                })
                .FirstAsync(cancellationToken);
            message.OldStatus = oldStatus;
            message.Reason = reason ?? message.Reason;
            message.RefundAmount = refundAmount;
            message.Expired = message.NewStatusCode == ReservationStatusCode.Cancelled && message.Reason == PendingReservationState.ExpiredReason;
            message.OccurredAt = DateTime.UtcNow;
            await _publisher.PublishAsync(message, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "ReservationStatusChanged for {Id} was not published", reservationId);
        }
    }

    private async Task PublishRefundIssuedAsync(int reservationId, CancellationToken cancellationToken)
    {
        try
        {
            var message = await _dbContext.Refunds.AsNoTracking()
                .Where(r => r.ReservationId == reservationId)
                .OrderByDescending(r => r.Id)
                .Select(r => new RefundIssued
                {
                    RefundId = r.Id,
                    UserId = r.Reservation.UserId,
                    Email = r.Reservation.User.Email,
                    FirstName = r.Reservation.User.FirstName,
                    ReservationCode = r.Reservation.Code,
                    Amount = r.Amount,
                    Percent = r.Percent,
                    Reason = r.Reason,
                    IssuedAt = r.CreatedAt
                })
                .FirstAsync(cancellationToken);
            await _publisher.PublishAsync(message, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "RefundIssued for reservation {Id} was not published", reservationId);
        }
    }

    private async Task PublishSafeAsync<T>(T message, CancellationToken cancellationToken) where T : class
    {
        try
        {
            await _publisher.PublishAsync(message, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "{MessageType} was not published", typeof(T).Name);
        }
    }
}
