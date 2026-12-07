using ParkNow.Services.Formatting;
using System.Data;
using MapsterMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Messages;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;
using ParkNow.Services.Messaging;
using ParkNow.Services.Payments;
using ParkNow.Services.Realtime;

namespace ParkNow.Services;

/// <summary>
/// Stripe payments. Success is recorded only by the server: the webhook or a server-side check of the PaymentIntent.
/// Both paths call the same idempotent ConfirmAsync, so effects never happen twice.
/// </summary>
public class PaymentService : BaseReadService<Payment, PaymentResponse, PaymentSearch>, IPaymentService
{
    private readonly IAuthenticatedUserAccessor _currentUser;
    private readonly IPaymentGateway _gateway;
    private readonly IReservationService _reservations;
    private readonly ISubscriptionService _subscriptions;
    private readonly IMessagePublisher _publisher;
    private readonly ILogger<PaymentService> _logger;
    private readonly RealtimeDispatcher _realtime;

    public PaymentService(
        ParkNowDbContext dbContext,
        IMapper mapper,
        IAuthenticatedUserAccessor currentUser,
        IPaymentGateway gateway,
        IReservationService reservations,
        ISubscriptionService subscriptions,
        IMessagePublisher publisher,
        ILogger<PaymentService> logger,
        RealtimeDispatcher realtime)
        : base(dbContext, mapper)
    {
        _realtime = realtime;
        _currentUser = currentUser;
        _gateway = gateway;
        _reservations = reservations;
        _subscriptions = subscriptions;
        _publisher = publisher;
        _logger = logger;
    }

    protected override string EntityDisplayName => "Plaćanje";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "CreatedAt", "PaidAt", "Amount" };

    protected override string DefaultSort => "CreatedAt desc";

    protected override IQueryable<Payment> IncludeRelatedEntities(IQueryable<Payment> query, PaymentSearch search) => WithIncludes(query);

    protected override IQueryable<Payment> IncludeDetails(IQueryable<Payment> query) => Scope(WithIncludes(query));

    private static IQueryable<Payment> WithIncludes(IQueryable<Payment> query) => query
        .Include(p => p.User)
        .Include(p => p.Reservation).ThenInclude(r => r!.Status)
        .Include(p => p.Subscription);

    private IQueryable<Payment> Scope(IQueryable<Payment> query)
        => _currentUser.IsInRole(Roles.Admin) ? query : query.Where(p => p.UserId == _currentUser.GetRequiredUserId());

    protected override IQueryable<Payment> ApplyFilters(IQueryable<Payment> query, PaymentSearch search)
    {
        query = Scope(query);
        if (_currentUser.IsInRole(Roles.Admin) && search.UserId.HasValue) query = query.Where(p => p.UserId == search.UserId);
        if (!string.IsNullOrWhiteSpace(search.FTS))
        {
            var text = search.FTS.Trim();
            query = query.Where(p => p.StripePaymentIntentId.Contains(text) || (p.Reservation != null && p.Reservation.Code.Contains(text)));
        }

        if (search.Status.HasValue) query = query.Where(p => p.Status == search.Status);
        if (search.Purpose.HasValue) query = query.Where(p => p.Purpose == search.Purpose);
        if (search.ReservationId.HasValue) query = query.Where(p => p.ReservationId == search.ReservationId);
        if (search.DateFrom.HasValue) query = query.Where(p => p.CreatedAt >= search.DateFrom);
        if (search.DateTo.HasValue) query = query.Where(p => p.CreatedAt < search.DateTo);
        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<PaymentResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var refunded = await _dbContext.Refunds.AsNoTracking()
            .Where(r => ids.Contains(r.PaymentId) && r.Status != RefundStatus.Failed)
            .GroupBy(r => r.PaymentId)
            .Select(g => new { PaymentId = g.Key, Amount = g.Sum(r => r.Amount) })
            .ToDictionaryAsync(x => x.PaymentId, x => x.Amount, cancellationToken);
        foreach (var item in items)
        {
            item.AmountRefunded = refunded.GetValueOrDefault(item.Id);
        }
    }

    public async Task<PaymentIntentResponse> CreateIntentAsync(PaymentCreateIntentRequest request, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        if (request.ReservationId.HasValue == request.SubscriptionId.HasValue)
        {
            throw new ClientException("Odaberite rezervaciju ili pretplatu za plaćanje.");
        }

        PaymentPurpose purpose;
        decimal amount;
        DateTime? deadline = null;
        int targetId;

        if (request.ReservationId.HasValue)
        {
            var reservation = await _dbContext.Reservations.AsNoTracking().Include(r => r.Status)
                .FirstOrDefaultAsync(r => r.Id == request.ReservationId && r.UserId == userId, cancellationToken)
                ?? throw new NotFoundException("Rezervacija nije pronađena.");
            if (reservation.Status.Code != ReservationStatusCode.Pending)
            {
                throw new ClientException($"Rezervacija u statusu {reservation.Status.Name} se ne može platiti.");
            }

            if (reservation.PaymentDeadline <= DateTime.UtcNow.AddSeconds(30))
            {
                throw new ClientException("Rok za plaćanje je istekao. Napravite novu rezervaciju.");
            }

            purpose = PaymentPurpose.Reservation;
            amount = reservation.TotalPrice;
            deadline = reservation.PaymentDeadline;
            targetId = reservation.Id;
        }
        else
        {
            var subscription = await _dbContext.Subscriptions.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.SubscriptionId && s.UserId == userId, cancellationToken)
                ?? throw new NotFoundException("Pretplata nije pronađena.");
            if (subscription.Status != SubscriptionStatus.PendingPayment)
            {
                throw new ClientException("Ova pretplata je već plaćena ili je istekla.");
            }

            purpose = PaymentPurpose.Subscription;
            amount = subscription.PricePaid;
            targetId = subscription.Id;
        }

        if (amount <= 0)
        {
            throw new ClientException("Iznos za plaćanje mora biti veći od 0.");
        }

        var payments = await PaymentsFor(purpose, targetId).OrderByDescending(p => p.Id).ToListAsync(cancellationToken);
        if (payments.Any(p => p.Status is PaymentStatus.Succeeded or PaymentStatus.Refunded or PaymentStatus.PartiallyRefunded))
        {
            throw new ClientException("Već je plaćeno.");
        }

        // Reuse an open PaymentIntent for the same amount: the user is never charged twice.
        var open = payments.FirstOrDefault(p => p.Status == PaymentStatus.Pending && p.Amount == amount);
        if (open != null)
        {
            var existing = await _gateway.GetPaymentIntentAsync(open.StripePaymentIntentId, cancellationToken);
            if (existing.Status == GatewayIntent.Succeeded)
            {
                await ConfirmAsync(open.Id, existing, cancellationToken);
                throw new ClientException("Plaćanje je već uspjelo.");
            }

            if (existing.IsOpen && existing.ClientSecret != null)
            {
                return IntentResponse(open.Id, existing.ClientSecret, amount, deadline);
            }

            open.Status = PaymentStatus.Failed;
            open.FailureMessage = existing.FailureMessage ?? $"PaymentIntent {existing.Status}";
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var metadata = new Dictionary<string, string>
        {
            ["purpose"] = purpose.ToString(),
            ["userId"] = userId.ToString(),
            [purpose == PaymentPurpose.Reservation ? "reservationId" : "subscriptionId"] = targetId.ToString()
        };
        var intent = await _gateway.CreatePaymentIntentAsync(amount, metadata, $"pi-{purpose}-{targetId}-{payments.Count + 1}", cancellationToken);

        var payment = new Payment
        {
            UserId = userId,
            Purpose = purpose,
            ReservationId = purpose == PaymentPurpose.Reservation ? targetId : null,
            SubscriptionId = purpose == PaymentPurpose.Subscription ? targetId : null,
            Amount = amount,
            Currency = _gateway.Currency,
            StripePaymentIntentId = intent.Id,
            Status = PaymentStatus.Pending
        };
        _dbContext.Payments.Add(payment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Payment {PaymentId} ({Purpose} {TargetId}) started, intent {IntentId}", payment.Id, purpose, targetId, intent.Id);

        return IntentResponse(payment.Id, intent.ClientSecret ?? string.Empty, amount, deadline);
    }

    public async Task<PaymentResponse> VerifyAsync(int paymentId, CancellationToken cancellationToken = default)
    {
        var payment = await Scope(_dbContext.Payments.AsNoTracking()).FirstOrDefaultAsync(p => p.Id == paymentId, cancellationToken)
            ?? throw new NotFoundException("Plaćanje nije pronađeno.");

        if (payment.Status == PaymentStatus.Pending)
        {
            var intent = await _gateway.GetPaymentIntentAsync(payment.StripePaymentIntentId, cancellationToken);
            if (intent.Status == GatewayIntent.Succeeded)
            {
                await ConfirmAsync(payment.Id, intent, cancellationToken);
            }
            else if (intent.Status == GatewayIntent.Canceled || (intent.Status == "requires_payment_method" && intent.FailureMessage != null))
            {
                await MarkFailedAsync(payment.Id, intent.FailureMessage ?? "Plaćanje je otkazano.", cancellationToken);
            }
        }

        _dbContext.ChangeTracker.Clear();
        return await GetByIdAsync(paymentId, cancellationToken);
    }

    public async Task HandleWebhookAsync(string json, string? signature, CancellationToken cancellationToken = default)
    {
        var stripeEvent = _gateway.ParseWebhook(json, signature);
        _logger.LogInformation("Stripe webhook {Type}", stripeEvent.Type);

        switch (stripeEvent.Type)
        {
            case GatewayWebhookEvent.PaymentSucceeded when stripeEvent.Intent != null:
            {
                var paymentId = await PaymentIdByIntentAsync(stripeEvent.Intent.Id, cancellationToken);
                if (paymentId.HasValue)
                {
                    await ConfirmAsync(paymentId.Value, stripeEvent.Intent, cancellationToken);
                }

                break;
            }

            case GatewayWebhookEvent.PaymentFailed when stripeEvent.Intent != null:
            {
                var paymentId = await PaymentIdByIntentAsync(stripeEvent.Intent.Id, cancellationToken);
                if (paymentId.HasValue)
                {
                    await MarkFailedAsync(paymentId.Value, stripeEvent.Intent.FailureMessage ?? "Plaćanje nije uspjelo.", cancellationToken);
                }

                break;
            }

            case GatewayWebhookEvent.ChargeRefunded or GatewayWebhookEvent.RefundUpdated when stripeEvent.RefundedPaymentIntentId != null:
                await UpdateRefundsAsync(stripeEvent, cancellationToken);
                break;
        }
    }

    /// <summary>
    /// The single place where a payment becomes Succeeded. Already succeeded → no effects.
    /// The amount must match what Stripe actually received. The reservation or subscription changes in the same commit.
    /// </summary>
    private async Task ConfirmAsync(int paymentId, GatewayIntent intent, CancellationToken cancellationToken)
    {
        string? reservationOldStatus = null;
        Payment payment;
        decimal? lateRefund = null;

        try
        {
            await using var transaction = await BeginTransactionAsync(cancellationToken);
            payment = await _dbContext.Payments.FirstAsync(p => p.Id == paymentId, cancellationToken);
            if (payment.Status != PaymentStatus.Pending && payment.Status != PaymentStatus.Failed)
            {
                return;
            }

            if (intent.AmountReceived < payment.Amount)
            {
                _logger.LogWarning("Payment {PaymentId}: received {Received}, expected {Expected}", paymentId, intent.AmountReceived, payment.Amount);
                payment.Status = PaymentStatus.Failed;
                payment.FailureMessage = $"Primljeni iznos ({BsFormat.Money(intent.AmountReceived)}) ne odgovara očekivanom ({BsFormat.Money(payment.Amount)}).";
                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return;
            }

            payment.Status = PaymentStatus.Succeeded;
            payment.AmountReceived = intent.AmountReceived;
            payment.StripeChargeId = intent.ChargeId;
            payment.PaidAt = DateTime.UtcNow;
            payment.FailureMessage = null;
            await _dbContext.SaveChangesAsync(cancellationToken);

            if (payment.Purpose == PaymentPurpose.Reservation)
            {
                var status = await _dbContext.Reservations.Where(r => r.Id == payment.ReservationId).Select(r => r.Status.Code).FirstAsync(cancellationToken);
                if (status is ReservationStatusCode.Pending or ReservationStatusCode.Confirmed)
                {
                    reservationOldStatus = await _reservations.ConfirmPaymentInCurrentTransactionAsync(payment.ReservationId!.Value, cancellationToken);
                }
                else
                {
                    // Paid after the reservation expired or was cancelled: give the money back right away.
                    lateRefund = await RefundLatePaymentAsync(payment, cancellationToken);
                }
            }
            else
            {
                await _subscriptions.ActivateInCurrentTransactionAsync(payment.SubscriptionId!.Value, cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception ex) when (IsConcurrencyConflict(ex))
        {
            // The webhook and Verify confirmed at the same moment; the other one wins and this call has nothing to do.
            _logger.LogInformation("Payment {PaymentId} is being confirmed by a parallel request", paymentId);
            _dbContext.ChangeTracker.Clear();
            _dbContext.DiscardSavedNotifications();
            return;
        }

        _logger.LogInformation("Payment {PaymentId} confirmed ({Amount} {Currency})", payment.Id, payment.AmountReceived, payment.Currency);
        await PublishPaymentSucceededAsync(payment.Id, cancellationToken);
        if (reservationOldStatus != null)
        {
            await _reservations.PublishStatusChangedAsync(payment.ReservationId!.Value, reservationOldStatus, cancellationToken);
        }

        await _realtime.FlushNotificationsAsync(cancellationToken);
        await _realtime.AdminDashboardAsync(lateRefund.HasValue ? "refund" : "payment", cancellationToken);

        if (lateRefund.HasValue)
        {
            _logger.LogWarning("Payment {PaymentId} arrived after the reservation ended; refunded {Amount}", payment.Id, lateRefund);
        }
    }

    private async Task<decimal> RefundLatePaymentAsync(Payment payment, CancellationToken cancellationToken)
    {
        var amount = payment.AmountReceived ?? payment.Amount;
        var reservation = await _dbContext.Reservations.FirstAsync(r => r.Id == payment.ReservationId, cancellationToken);
        var refund = new Refund
        {
            Payment = payment,
            ReservationId = reservation.Id,
            Amount = amount,
            Percent = 100,
            Reason = "Plaćanje je stiglo nakon isteka rezervacije",
            RequestedByUserId = payment.UserId,
            Status = RefundStatus.Pending
        };
        _dbContext.Refunds.Add(refund);

        var result = await _gateway.RefundAsync(payment.StripePaymentIntentId, amount, $"refund-{payment.Id}", cancellationToken);
        refund.StripeRefundId = result.RefundId;
        if (result.Status == GatewayIntent.Succeeded)
        {
            refund.Status = RefundStatus.Succeeded;
            refund.ProcessedAt = DateTime.UtcNow;
        }

        payment.Status = PaymentStatus.Refunded;
        _dbContext.Notifications.Add(new Notification
        {
            UserId = payment.UserId,
            ReservationId = reservation.Id,
            Type = NotificationType.RefundIssued,
            Title = "Povrat novca",
            Body = $"Plaćanje za rezervaciju {reservation.Code} je stiglo nakon isteka roka, pa je cijeli iznos ({BsFormat.Money(amount)}) vraćen."
        });
        await AdminNotifications.AddAsync(_dbContext, NotificationType.RefundIssued, "Automatski povrat novca",
            $"Plaćanje za rezervaciju {reservation.Code} stiglo je nakon isteka roka; vraćeno {BsFormat.Money(amount)}.", reservation.Id, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return amount;
    }

    private async Task MarkFailedAsync(int paymentId, string message, CancellationToken cancellationToken)
    {
        var payment = await _dbContext.Payments.Include(p => p.Reservation).FirstAsync(p => p.Id == paymentId, cancellationToken);
        if (payment.Status != PaymentStatus.Pending)
        {
            return;
        }

        payment.Status = PaymentStatus.Failed;
        payment.FailureMessage = message.Length > 500 ? message[..500] : message;
        _dbContext.Notifications.Add(new Notification
        {
            UserId = payment.UserId,
            ReservationId = payment.ReservationId,
            Type = NotificationType.PaymentFailed,
            Title = "Plaćanje nije uspjelo",
            Body = payment.Reservation != null
                ? $"Plaćanje za rezervaciju {payment.Reservation.Code} nije uspjelo ({message}). Možete pokušati ponovo do isteka roka."
                : $"Plaćanje pretplate nije uspjelo ({message}). Možete pokušati ponovo."
        });
        await AdminNotifications.AddAsync(_dbContext, NotificationType.PaymentFailed, "Neuspjelo plaćanje",
            $"{(payment.Reservation != null ? "Rezervacija " + payment.Reservation.Code : "Pretplata")}: {message}", payment.ReservationId, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Payment {PaymentId} failed: {Message}", paymentId, message);
        await _realtime.FlushNotificationsAsync(cancellationToken);
        await _realtime.AdminDashboardAsync("paymentFailed", cancellationToken);
    }

    private async Task UpdateRefundsAsync(GatewayWebhookEvent stripeEvent, CancellationToken cancellationToken)
    {
        var query = _dbContext.Refunds.Where(r => r.Payment.StripePaymentIntentId == stripeEvent.RefundedPaymentIntentId && r.Status == RefundStatus.Pending);
        if (stripeEvent.RefundId != null)
        {
            query = query.Where(r => r.StripeRefundId == stripeEvent.RefundId);
        }

        var refunds = await query.ToListAsync(cancellationToken);
        var newStatus = stripeEvent.Type == GatewayWebhookEvent.ChargeRefunded || stripeEvent.RefundStatus == GatewayIntent.Succeeded
            ? RefundStatus.Succeeded
            : stripeEvent.RefundStatus is "failed" or "canceled" ? RefundStatus.Failed : RefundStatus.Pending;
        foreach (var refund in refunds.Where(_ => newStatus != RefundStatus.Pending))
        {
            refund.Status = newStatus;
            refund.ProcessedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<Payment> PaymentsFor(PaymentPurpose purpose, int targetId) => purpose == PaymentPurpose.Reservation
        ? _dbContext.Payments.Where(p => p.ReservationId == targetId)
        : _dbContext.Payments.Where(p => p.SubscriptionId == targetId);

    private Task<int?> PaymentIdByIntentAsync(string intentId, CancellationToken cancellationToken)
        => _dbContext.Payments.Where(p => p.StripePaymentIntentId == intentId).Select(p => (int?)p.Id).FirstOrDefaultAsync(cancellationToken);

    private PaymentIntentResponse IntentResponse(int paymentId, string clientSecret, decimal amount, DateTime? deadline) => new()
    {
        PaymentId = paymentId,
        ClientSecret = clientSecret,
        PublishableKey = _gateway.PublishableKey,
        Amount = amount,
        Currency = _gateway.Currency,
        PaymentDeadline = deadline
    };

    private async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
        => _dbContext.Database.IsRelational()
            ? await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken)
            : await _dbContext.Database.BeginTransactionAsync(cancellationToken);

    private static bool IsConcurrencyConflict(Exception ex)
    {
        for (var e = ex; e != null; e = e.InnerException)
        {
            if (e is SqlException { Number: 1205 } || e is DbUpdateConcurrencyException)
            {
                return true;
            }
        }

        return false;
    }

    private async Task PublishPaymentSucceededAsync(int paymentId, CancellationToken cancellationToken)
    {
        try
        {
            var message = await _dbContext.Payments.AsNoTracking()
                .Where(p => p.Id == paymentId)
                .Select(p => new PaymentSucceeded
                {
                    PaymentId = p.Id,
                    UserId = p.UserId,
                    Email = p.User.Email,
                    FirstName = p.User.FirstName,
                    Description = p.Reservation != null ? "Rezervacija " + p.Reservation.Code : "Pretplata " + p.Subscription!.SubscriptionPlan.Name,
                    Amount = p.AmountReceived ?? p.Amount,
                    Currency = p.Currency,
                    StripeReference = p.StripePaymentIntentId,
                    PaidAt = p.PaidAt ?? DateTime.UtcNow
                })
                .FirstAsync(cancellationToken);
            await _publisher.PublishAsync(message, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "PaymentSucceeded for {PaymentId} was not published", paymentId);
        }
    }
}
