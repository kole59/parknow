using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Messages;
using ParkNow.Model.Requests;
using Xunit;

namespace ParkNow.Tests;

/// <summary>
/// Payment flow with a fake Stripe: intents, server-side verification, webhooks, idempotency, refunds, subscriptions.
/// </summary>
public class PaymentTests : IDisposable
{
    private const int Amina = 3;
    private const int Emir = 4;
    private const int MarijinDvor = 3;

    private readonly ReservationTestHost _host = new();
    private readonly DateTime _start = DateTime.UtcNow.Date.AddDays(3).AddHours(9);

    public void Dispose() => _host.Dispose();

    private async Task<int> CreateReservationAsync(string? promo = null)
    {
        _host.User.SignIn(Amina);
        var spot = _host.Db.ParkingSpots.Where(s => s.ParkingId == MarijinDvor && s.VehicleTypeId == 1).OrderBy(s => s.Id).First().Id;
        var reservation = await _host.Reservations.InsertAsync(new ReservationInsertRequest
        {
            ParkingSpotId = spot,
            VehicleId = 3,
            StartTime = _start,
            EndTime = _start.AddHours(2),
            PromoCode = promo
        });
        return reservation.Id;
    }

    private string IntentId(int paymentId) => _host.Db.Payments.AsNoTracking().First(p => p.Id == paymentId).StripePaymentIntentId;

    private Task<T> Fresh<T>(Func<ParkNow.Services.IPaymentService, Task<T>> action)
        => _host.InNewScopeAsync(sp => action((ParkNow.Services.IPaymentService)sp.GetService(typeof(ParkNow.Services.IPaymentService))!));

    [Fact]
    public async Task CreateIntent_UsesAmountFromDatabase_AndReusesOpenIntent()
    {
        var id = await CreateReservationAsync();
        var total = _host.Db.Reservations.AsNoTracking().First(r => r.Id == id).TotalPrice;

        var first = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        var second = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });

        Assert.Equal(total, first.Amount);
        Assert.Equal("pk_test_fake", first.PublishableKey);
        Assert.False(string.IsNullOrEmpty(first.ClientSecret));
        Assert.NotNull(first.PaymentDeadline);
        Assert.Equal(first.PaymentId, second.PaymentId);
        Assert.Single(_host.Gateway.Intents);
    }

    [Fact]
    public async Task CreateIntent_ForSomeoneElsesReservation_IsNotFound()
    {
        var id = await CreateReservationAsync();
        _host.User.SignIn(Emir);
        await Assert.ThrowsAsync<NotFoundException>(() => _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id }));
    }

    [Fact]
    public async Task Verify_BeforePaying_LeavesEverythingPending()
    {
        var id = await CreateReservationAsync();
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });

        var payment = await _host.Payments.VerifyAsync(intent.PaymentId);

        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(ReservationStatusCode.Pending, payment.ReservationStatus);
    }

    [Fact]
    public async Task Verify_AfterPaying_ConfirmsReservationOnServer()
    {
        var id = await CreateReservationAsync();
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        _host.Gateway.Pay(IntentId(intent.PaymentId));

        var payment = await _host.Payments.VerifyAsync(intent.PaymentId);

        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
        Assert.Equal(intent.Amount, payment.AmountReceived);
        Assert.Equal(ReservationStatusCode.Confirmed, payment.ReservationStatus);
        var reservation = await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().GetByIdAsync(id));
        Assert.True(reservation.IsPaid);
        Assert.DoesNotContain("Pay", reservation.AllowedActions);
        Assert.Contains(_host.Publisher.Messages.OfType<PaymentSucceeded>(), m => m.PaymentId == intent.PaymentId);
    }

    [Fact]
    public async Task WebhookAndVerify_ConfirmOnlyOnce()
    {
        var id = await CreateReservationAsync("PARKNOW10");
        var usedBefore = _host.Db.PromoCodes.AsNoTracking().First(p => p.Code == "PARKNOW10").UsedCount;
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        var intentId = IntentId(intent.PaymentId);
        _host.Gateway.Pay(intentId);

        await Fresh(async p => { await p.HandleWebhookAsync($"payment_intent.succeeded|{intentId}", "valid"); return 0; });
        await Fresh(p => p.VerifyAsync(intent.PaymentId));
        await Fresh(async p => { await p.HandleWebhookAsync($"payment_intent.succeeded|{intentId}", "valid"); return 0; });

        Assert.Equal(1, await _host.Db.ReservationAuditLogs.CountAsync(a => a.ReservationId == id && a.ToStatusId == 2));
        Assert.Equal(usedBefore + 1, _host.Db.PromoCodes.AsNoTracking().First(p => p.Code == "PARKNOW10").UsedCount);
        Assert.Single(_host.Publisher.Messages.OfType<PaymentSucceeded>());
    }

    [Fact]
    public async Task Webhook_WithInvalidSignature_IsRejected()
    {
        var id = await CreateReservationAsync();
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        _host.Gateway.Pay(IntentId(intent.PaymentId));

        await Assert.ThrowsAsync<ClientException>(() => _host.Payments.HandleWebhookAsync($"payment_intent.succeeded|{IntentId(intent.PaymentId)}", "forged"));
        Assert.Equal(PaymentStatus.Pending, _host.Db.Payments.AsNoTracking().First(p => p.Id == intent.PaymentId).Status);
    }

    [Fact]
    public async Task FailedPayment_KeepsReservationPending_AndAllowsNewAttempt()
    {
        var id = await CreateReservationAsync();
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        var intentId = IntentId(intent.PaymentId);
        _host.Gateway.Intents[intentId] = _host.Gateway.Intents[intentId] with { FailureMessage = "Kartica je odbijena." };

        await _host.Payments.HandleWebhookAsync($"payment_intent.payment_failed|{intentId}", "valid");

        var failed = _host.Db.Payments.AsNoTracking().First(p => p.Id == intent.PaymentId);
        Assert.Equal((PaymentStatus.Failed, "Kartica je odbijena."), (failed.Status, failed.FailureMessage));
        Assert.True(await _host.Db.Notifications.AnyAsync(n => n.ReservationId == id && n.Type == NotificationType.PaymentFailed));
        Assert.Equal(1, _host.Db.Reservations.AsNoTracking().First(r => r.Id == id).StatusId);

        var retry = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        Assert.NotEqual(intent.PaymentId, retry.PaymentId);
    }

    [Fact]
    public async Task AmountMismatch_DoesNotConfirm()
    {
        var id = await CreateReservationAsync();
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        _host.Gateway.Pay(IntentId(intent.PaymentId), amountReceived: 0.50m);

        var payment = await _host.Payments.VerifyAsync(intent.PaymentId);

        Assert.Equal(PaymentStatus.Failed, payment.Status);
        Assert.Equal(ReservationStatusCode.Pending, payment.ReservationStatus);
    }

    [Fact]
    public async Task PaymentAfterExpiry_IsRefundedAutomatically()
    {
        var id = await CreateReservationAsync();
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        var entity = _host.Db.Reservations.First(r => r.Id == id);
        entity.PaymentDeadline = DateTime.UtcNow.AddMinutes(-1);
        _host.Db.SaveChanges();
        await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().ExpireOverdueAsync());

        var intentId = IntentId(intent.PaymentId);
        _host.Gateway.Pay(intentId);
        await Fresh(async p => { await p.HandleWebhookAsync($"payment_intent.succeeded|{intentId}", "valid"); return 0; });

        var payment = _host.Db.Payments.AsNoTracking().First(p => p.Id == intent.PaymentId);
        Assert.Equal(PaymentStatus.Refunded, payment.Status);
        Assert.Equal(intent.Amount, Assert.Single(_host.Gateway.Refunds).Amount);
        Assert.Equal(4, _host.Db.Reservations.AsNoTracking().First(r => r.Id == id).StatusId);
    }

    [Fact]
    public async Task FullFlow_PayThenCancel_RefundsAndWebhookCompletesRefund()
    {
        var id = await CreateReservationAsync();
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        var intentId = IntentId(intent.PaymentId);
        _host.Gateway.Pay(intentId);
        await _host.Payments.VerifyAsync(intent.PaymentId);

        var cancelled = await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().CancelAsync(id, new ReservationCancelRequest()));
        Assert.Equal(ReservationStatusCode.Cancelled, cancelled.StatusCode);
        Assert.Equal((intentId, intent.Amount), (Assert.Single(_host.Gateway.Refunds).PaymentIntentId, _host.Gateway.Refunds[0].Amount));
        Assert.Contains(_host.Publisher.Messages.OfType<RefundIssued>(), m => m.Amount == intent.Amount);

        await Fresh(async p => { await p.HandleWebhookAsync($"charge.refunded|{intentId}", "valid"); return 0; });
        Assert.Equal(RefundStatus.Succeeded, _host.Db.Refunds.AsNoTracking().First(r => r.ReservationId == id).Status);
    }

    [Fact]
    public async Task CreateIntent_ForPaidReservation_IsRejected()
    {
        var id = await CreateReservationAsync();
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        _host.Gateway.Pay(IntentId(intent.PaymentId));
        await _host.Payments.VerifyAsync(intent.PaymentId);

        var ex = await Assert.ThrowsAsync<ClientException>(() => Fresh(p => p.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id })));
        Assert.Contains("se ne može platiti", ex.Message);
    }

    [Fact]
    public async Task Subscription_PaidThroughSameFlow_ActivatesAndRenewsAfterCurrentEnds()
    {
        _host.User.SignIn(Amina);
        var zoneId = _host.Db.Parkings.AsNoTracking().First(p => p.Id == MarijinDvor).ZoneId;
        var plan = _host.Db.SubscriptionPlans.AsNoTracking().First(p => p.IsActive);

        var subscription = await _host.Subscriptions.InsertAsync(new SubscriptionInsertRequest { SubscriptionPlanId = plan.Id, ZoneId = zoneId });
        var again = await _host.Subscriptions.InsertAsync(new SubscriptionInsertRequest { SubscriptionPlanId = plan.Id, ZoneId = zoneId });
        Assert.Equal(subscription.Id, again.Id);
        Assert.Equal(SubscriptionStatus.PendingPayment, subscription.Status);
        Assert.True(subscription.CanPay);

        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { SubscriptionId = subscription.Id });
        Assert.Equal(plan.Price, intent.Amount);
        _host.Gateway.Pay(IntentId(intent.PaymentId));
        var payment = await _host.Payments.VerifyAsync(intent.PaymentId);
        Assert.Equal(SubscriptionStatus.Active, payment.SubscriptionStatus);

        var active = await _host.InNewScopeAsync(sp => ((ParkNow.Services.ISubscriptionService)sp.GetService(typeof(ParkNow.Services.ISubscriptionService))!).GetByIdAsync(subscription.Id));
        Assert.Equal(plan.DurationDays, (active.EndDate!.Value - active.StartDate!.Value).TotalDays, 3);

        // The discount now applies to quotes in that zone.
        var quote = await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().QuoteAsync(new ReservationQuoteRequest
        {
            ParkingId = MarijinDvor, StartTime = _start, EndTime = _start.AddHours(2)
        }));
        Assert.True(quote.SubscriptionDiscount > 0);

        // Renewal starts when the current one ends.
        var renewal = await _host.InNewScopeAsync(sp => ((ParkNow.Services.ISubscriptionService)sp.GetService(typeof(ParkNow.Services.ISubscriptionService))!)
            .InsertAsync(new SubscriptionInsertRequest { SubscriptionPlanId = plan.Id, ZoneId = zoneId }));
        var renewIntent = await Fresh(p => p.CreateIntentAsync(new PaymentCreateIntentRequest { SubscriptionId = renewal.Id }));
        _host.Gateway.Pay(IntentId(renewIntent.PaymentId));
        await Fresh(p => p.VerifyAsync(renewIntent.PaymentId));
        var renewed = _host.Db.Subscriptions.AsNoTracking().First(s => s.Id == renewal.Id);
        Assert.Equal(active.EndDate, renewed.StartDate);
    }

    [Fact]
    public async Task Subscription_PastEndDate_Expires()
    {
        var sub = _host.Db.Subscriptions.First(s => s.Status == SubscriptionStatus.Active);
        sub.EndDate = DateTime.UtcNow.AddMinutes(-1);
        _host.Db.SaveChanges();

        var expired = await _host.Subscriptions.ExpireAsync();

        Assert.True(expired >= 1);
        Assert.Equal(SubscriptionStatus.Expired, _host.Db.Subscriptions.AsNoTracking().First(s => s.Id == sub.Id).Status);
    }
}
