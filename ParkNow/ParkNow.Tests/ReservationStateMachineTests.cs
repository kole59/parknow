using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Messages;
using ParkNow.Model.Requests;
using ParkNow.Services.Database;
using Xunit;

namespace ParkNow.Tests;

/// <summary>
/// Every transition of the reservation state machine, valid and invalid, with audit and notifications.
/// </summary>
public class ReservationStateMachineTests : IDisposable
{
    private const int Amina = 3;      // seed user with vehicle 3 (car)
    private const int Emir = 4;       // seed user with vehicles 4 and 5 (cars)
    private const int Admin = 1;
    private const int MarijinDvor = 3; // parking open 24/7, no events

    private readonly ReservationTestHost _host = new();
    private readonly DateTime _start = DateTime.UtcNow.Date.AddDays(3).AddHours(9);

    public void Dispose() => _host.Dispose();

    private int SpotId(int index = 0) => _host.Db.ParkingSpots
        .Where(s => s.ParkingId == MarijinDvor && s.VehicleTypeId == 1 && s.IsActive)
        .OrderBy(s => s.Id).Skip(index).Select(s => s.Id).First();

    private ReservationInsertRequest Request(int vehicleId, int spotId, DateTime? start = null, double hours = 2, string? promo = null, int? eventId = null)
    {
        var from = start ?? _start;
        return new ReservationInsertRequest
        {
            ParkingSpotId = spotId,
            VehicleId = vehicleId,
            StartTime = from,
            EndTime = from.AddHours(hours),
            PromoCode = promo,
            EventId = eventId
        };
    }

    private async Task<int> CreatePendingAsync(int userId = Amina, int vehicleId = 3, int spotIndex = 0, DateTime? start = null)
    {
        _host.User.SignIn(userId);
        var reservation = await _host.Reservations.InsertAsync(Request(vehicleId, SpotId(spotIndex), start));
        return reservation.Id;
    }

    private Task<List<ReservationAuditLog>> AuditAsync(int id) => _host.Db.ReservationAuditLogs.AsNoTracking()
        .Include(a => a.ToStatus).Where(a => a.ReservationId == id).OrderBy(a => a.Id).ToListAsync();

    private void AddSucceededPayment(int reservationId, decimal amount)
    {
        var reservation = _host.Db.Reservations.AsNoTracking().First(r => r.Id == reservationId);
        _host.Db.Payments.Add(new Payment
        {
            UserId = reservation.UserId,
            ReservationId = reservationId,
            Purpose = PaymentPurpose.Reservation,
            Amount = amount,
            AmountReceived = amount,
            Currency = "bam",
            StripePaymentIntentId = "pi_test_" + reservationId,
            Status = PaymentStatus.Succeeded,
            PaidAt = DateTime.UtcNow
        });
        _host.Db.SaveChanges();
    }

    [Fact]
    public async Task Insert_CreatesPendingReservation_WithServerPrice_AuditAndNotification()
    {
        var id = await CreatePendingAsync();
        var response = await _host.Reservations.GetByIdAsync(id);

        Assert.Equal(ReservationStatusCode.Pending, response.StatusCode);
        Assert.StartsWith("PN-", response.Code);
        Assert.True(response.TotalPrice > 0);
        Assert.Equal(response.BasePrice, response.TotalPrice);
        Assert.NotNull(response.PaymentDeadline);
        Assert.InRange(response.PaymentDeadline!.Value, DateTime.UtcNow.AddMinutes(14), DateTime.UtcNow.AddMinutes(16));
        Assert.Equal(new[] { ReservationActions.Pay, ReservationActions.Cancel }, response.AllowedActions);

        var audit = Assert.Single(response.AuditLog!);
        Assert.Null(audit.FromStatusName);
        Assert.Equal("Na čekanju", audit.ToStatusName);
        Assert.True(await _host.Db.Notifications.AnyAsync(n => n.ReservationId == id && n.Type == NotificationType.ReservationCreated));
        Assert.Contains(_host.Publisher.Messages.OfType<ReservationStatusChanged>(), m => m.ReservationId == id && m.OldStatus == null);
    }

    [Fact]
    public async Task Insert_SameSpotOverlappingPeriod_IsRejected()
    {
        await CreatePendingAsync();

        _host.User.SignIn(Emir);
        var ex = await Assert.ThrowsAsync<ClientException>(() =>
            _host.Reservations.InsertAsync(Request(4, SpotId(), _start.AddHours(1))));
        Assert.Contains("zauzeto", ex.Message);
    }

    [Fact]
    public async Task Insert_SameSpotAfterPreviousEnds_IsAllowed()
    {
        await CreatePendingAsync();

        _host.User.SignIn(Emir);
        var second = await _host.Reservations.InsertAsync(Request(4, SpotId(), _start.AddHours(2)));
        Assert.Equal(ReservationStatusCode.Pending, second.StatusCode);
    }

    [Fact]
    public async Task Insert_SameVehicleOverlapping_IsRejected()
    {
        await CreatePendingAsync();

        var ex = await Assert.ThrowsAsync<ClientException>(() =>
            _host.Reservations.InsertAsync(Request(3, SpotId(1), _start.AddMinutes(30))));
        Assert.Contains("već imate rezervaciju", ex.Message);
    }

    [Fact]
    public async Task Insert_ForeignVehicle_IsRejected()
    {
        _host.User.SignIn(Amina);
        await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.InsertAsync(Request(4, SpotId())));
    }

    [Theory]
    [InlineData(0.25)]   // shorter than 30 minutes
    [InlineData(24 * 8)] // longer than 7 days
    public async Task Insert_InvalidDuration_IsRejected(double hours)
    {
        _host.User.SignIn(Amina);
        await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.InsertAsync(Request(3, SpotId(), hours: hours)));
    }

    [Fact]
    public async Task Insert_StartingTooSoon_IsRejected()
    {
        _host.User.SignIn(Amina);
        var ex = await Assert.ThrowsAsync<ClientException>(() =>
            _host.Reservations.InsertAsync(Request(3, SpotId(), DateTime.UtcNow.AddMinutes(2))));
        Assert.Contains("najranije 5 minuta", ex.Message);
    }

    [Fact]
    public async Task Insert_WithPromoCode_AppliesDiscount_AndUsageCountsOnlyAfterPayment()
    {
        _host.User.SignIn(Amina);
        var response = await _host.Reservations.InsertAsync(Request(3, SpotId(), promo: "parknow10"));

        Assert.Equal("PARKNOW10", response.PromoCode);
        Assert.Equal(Math.Round(response.BasePrice * 0.10m, 2, MidpointRounding.AwayFromZero), response.PromoDiscount);
        Assert.Equal(response.BasePrice - response.PromoDiscount, response.TotalPrice);

        var usedBefore = _host.Db.PromoCodes.AsNoTracking().First(p => p.Code == "PARKNOW10").UsedCount;
        await _host.Reservations.ConfirmPaymentAsync(response.Id);
        Assert.Equal(usedBefore + 1, _host.Db.PromoCodes.AsNoTracking().First(p => p.Code == "PARKNOW10").UsedCount);
    }

    [Fact]
    public async Task Insert_WithExpiredPromoCode_IsRejected()
    {
        _host.User.SignIn(Amina);
        var ex = await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.InsertAsync(Request(3, SpotId(), promo: "LJETO20")));
        Assert.Contains("nije važeći", ex.Message);
    }

    [Fact]
    public async Task Pending_CancelByOwner_GoesToCancelled_WithoutRefund()
    {
        var id = await CreatePendingAsync();
        var response = await _host.Reservations.CancelAsync(id, new ReservationCancelRequest());

        Assert.Equal(ReservationStatusCode.Cancelled, response.StatusCode);
        Assert.Empty(response.AllowedActions);
        Assert.Empty(_host.Gateway.Refunds);
        var audit = await AuditAsync(id);
        Assert.Equal(2, audit.Count);
        Assert.Equal(Amina, audit[1].ChangedByUserId);
        Assert.Equal("Otkazao korisnik", audit[1].Reason);
    }

    [Fact]
    public async Task Pending_CancelByAnotherUser_LooksLikeMissingReservation()
    {
        var id = await CreatePendingAsync();
        _host.User.SignIn(Emir);
        await Assert.ThrowsAsync<NotFoundException>(() => _host.Reservations.CancelAsync(id, new ReservationCancelRequest()));
    }

    [Fact]
    public async Task Pending_CancelByAdmin_RequiresReason()
    {
        var id = await CreatePendingAsync();
        _host.User.SignIn(Admin, admin: true);

        var ex = await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.CancelAsync(id, new ReservationCancelRequest()));
        Assert.Contains("razlog", ex.Message);

        var response = await _host.Reservations.CancelAsync(id, new ReservationCancelRequest { Reason = "Radovi na parkingu" });
        Assert.Equal(ReservationStatusCode.Cancelled, response.StatusCode);
        Assert.Equal("Otkazao administrator: Radovi na parkingu", response.AuditLog!.Last().Reason);
    }

    [Fact]
    public async Task Pending_AllowedActions_DependOnWhoAsks()
    {
        var id = await CreatePendingAsync();
        _host.User.SignIn(Admin, admin: true);
        var asAdmin = await _host.Reservations.GetByIdAsync(id);
        Assert.Equal(new[] { ReservationActions.Cancel }, asAdmin.AllowedActions);
    }

    [Fact]
    public async Task Pending_ConfirmPayment_GoesToConfirmed_AndIsIdempotent()
    {
        var id = await CreatePendingAsync();
        await _host.Reservations.ConfirmPaymentAsync(id);
        await _host.Reservations.ConfirmPaymentAsync(id);

        var audit = await AuditAsync(id);
        Assert.Equal(2, audit.Count);
        Assert.Equal(ReservationStatusCode.Confirmed, audit[1].ToStatus.Code);
        Assert.Null(audit[1].ChangedByUserId);
        Assert.Equal(1, await _host.Db.Notifications.CountAsync(n => n.ReservationId == id && n.Type == NotificationType.ReservationConfirmed));
    }

    [Fact]
    public async Task Pending_PastDeadline_IsExpiredByLifecycle()
    {
        var id = await CreatePendingAsync();
        var entity = _host.Db.Reservations.First(r => r.Id == id);
        entity.PaymentDeadline = DateTime.UtcNow.AddMinutes(-1);
        _host.Db.SaveChanges();

        var expired = await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().ExpireOverdueAsync());

        Assert.True(expired >= 1);
        var audit = await AuditAsync(id);
        Assert.Equal(ReservationStatusCode.Cancelled, audit.Last().ToStatus.Code);
        Assert.Equal("Isteklo vrijeme za plaćanje", audit.Last().Reason);
        Assert.True(await _host.Db.Notifications.AnyAsync(n => n.ReservationId == id && n.Type == NotificationType.ReservationExpired));
    }

    [Fact]
    public async Task Pending_BeforeDeadline_IsNotExpired()
    {
        var id = await CreatePendingAsync();
        await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().ExpireOverdueAsync());
        Assert.Single(await AuditAsync(id));
    }

    [Fact]
    public async Task Confirmed_CancelEarly_RefundsFullAmountReceived()
    {
        var id = await CreatePendingAsync();
        await _host.Reservations.ConfirmPaymentAsync(id);
        AddSucceededPayment(id, 7.40m);

        var preview = (await _host.Reservations.GetByIdAsync(id)).CancelRefundPreview!;
        Assert.Equal(100, preview.Percent);
        Assert.Equal(7.40m, preview.Amount);

        var response = await _host.Reservations.CancelAsync(id, new ReservationCancelRequest());

        Assert.Equal(ReservationStatusCode.Cancelled, response.StatusCode);
        var call = Assert.Single(_host.Gateway.Refunds);
        Assert.Equal(("pi_test_" + id, 7.40m), (call.PaymentIntentId, call.Amount));
        Assert.StartsWith("refund-", call.Key);
        var payment = _host.Db.Payments.AsNoTracking().First(p => p.ReservationId == id);
        Assert.Equal(PaymentStatus.Refunded, payment.Status);
        var refund = _host.Db.Refunds.AsNoTracking().First(r => r.ReservationId == id);
        Assert.Equal((100, 7.40m), (refund.Percent, refund.Amount));
        Assert.Equal(7.40m, response.AmountRefunded);
    }

    [Fact]
    public async Task Confirmed_CancelLessThanTwoHoursBefore_RefundsHalf()
    {
        var id = await CreatePendingAsync(start: DateTime.UtcNow.AddMinutes(60));
        await _host.Reservations.ConfirmPaymentAsync(id);
        AddSucceededPayment(id, 5.00m);

        await _host.Reservations.CancelAsync(id, new ReservationCancelRequest());

        Assert.Equal(2.50m, Assert.Single(_host.Gateway.Refunds).Amount);
        Assert.Equal(PaymentStatus.PartiallyRefunded, _host.Db.Payments.AsNoTracking().First(p => p.ReservationId == id).Status);
    }

    [Fact]
    public async Task Confirmed_RefundRefused_KeepsReservationConfirmed()
    {
        var id = await CreatePendingAsync();
        await _host.Reservations.ConfirmPaymentAsync(id);
        AddSucceededPayment(id, 5.00m);
        _host.Gateway.Fail = true;

        await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.CancelAsync(id, new ReservationCancelRequest()));

        var status = await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().GetByIdAsync(id));
        Assert.Equal(ReservationStatusCode.Confirmed, status.StatusCode);
    }

    [Fact]
    public async Task Confirmed_AfterEnd_IsCompletedByLifecycle_AndOwnerCanReview()
    {
        var id = await CreatePendingAsync();
        await _host.Reservations.ConfirmPaymentAsync(id);
        var entity = _host.Db.Reservations.First(r => r.Id == id);
        entity.StartTime = DateTime.UtcNow.AddHours(-3);
        entity.EndTime = DateTime.UtcNow.AddMinutes(-1);
        _host.Db.SaveChanges();

        var completed = await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().CompleteFinishedAsync());

        Assert.True(completed >= 1);
        var response = await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().GetByIdAsync(id));
        Assert.Equal(ReservationStatusCode.Completed, response.StatusCode);
        Assert.True(response.CanReview);
        Assert.Equal(new[] { ReservationActions.Review }, response.AllowedActions);
    }

    [Fact]
    public async Task Confirmed_EndingSoon_NotifiesOnce()
    {
        var id = await CreatePendingAsync();
        await _host.Reservations.ConfirmPaymentAsync(id);
        var entity = _host.Db.Reservations.First(r => r.Id == id);
        entity.StartTime = DateTime.UtcNow.AddHours(-1);
        entity.EndTime = DateTime.UtcNow.AddMinutes(10);
        _host.Db.SaveChanges();

        await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().NotifyEndingSoonAsync());
        await _host.InNewScopeAsync(sp => sp.GetRequiredServiceReservations().NotifyEndingSoonAsync());

        Assert.Equal(1, await _host.Db.Notifications.CountAsync(n => n.ReservationId == id && n.Type == NotificationType.ReservationEndingSoon));
    }

    [Fact]
    public async Task Completed_Cancel_IsRejectedWithStatusName()
    {
        var completed = _host.Db.Reservations.AsNoTracking().First(r => r.StatusId == 3);
        _host.User.SignIn(completed.UserId);

        var ex = await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.CancelAsync(completed.Id, new ReservationCancelRequest()));
        Assert.Equal("Rezervacija u statusu Završeno se ne može otkazati.", ex.Message);
    }

    [Fact]
    public async Task Cancelled_Cancel_IsRejected()
    {
        var id = await CreatePendingAsync();
        await _host.Reservations.CancelAsync(id, new ReservationCancelRequest());

        var ex = await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.CancelAsync(id, new ReservationCancelRequest()));
        Assert.Equal("Rezervacija u statusu Otkazano se ne može otkazati.", ex.Message);
    }

    [Fact]
    public async Task Cancelled_ConfirmPayment_IsRejected()
    {
        var id = await CreatePendingAsync();
        await _host.Reservations.CancelAsync(id, new ReservationCancelRequest());

        await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.ConfirmPaymentAsync(id));
    }

    [Fact]
    public async Task UserSeesOnlyOwnReservations()
    {
        await CreatePendingAsync();
        _host.User.SignIn(Emir);
        var emirs = await _host.Reservations.GetAllAsync(new() { PageSize = 100 });
        Assert.All(emirs.Items, r => Assert.Equal(Emir, r.UserId));
    }

    [Fact]
    public async Task Event_SpotsAreHeldBack_AndEventReservationsStopWhenFull()
    {
        _host.User.SignIn(Admin, admin: true);
        var activeSpots = _host.Db.ParkingSpots.Count(s => s.ParkingId == MarijinDvor && s.IsActive);
        var ev = await _host.Events.InsertAsync(new EventUpsertRequest
        {
            Name = "Test događaj",
            ParkingId = MarijinDvor,
            StartTime = _start,
            EndTime = _start.AddHours(4),
            ReservedSpotsCount = 1,
            SpecialHourlyRate = 5m
        });
        Assert.Equal(1, ev.FreeSpots);

        // The last free spot is held for the event; a regular booking of it is refused.
        var lastSpot = _host.Db.ParkingSpots.Where(s => s.ParkingId == MarijinDvor && s.IsActive && s.VehicleTypeId == 1)
            .OrderBy(s => s.Label).Select(s => s.Id).ToList().Last();
        _host.User.SignIn(Amina);
        var held = await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.InsertAsync(Request(3, lastSpot)));
        Assert.Contains("događaj", held.Message);

        var eventReservation = await _host.Reservations.InsertAsync(Request(3, lastSpot, eventId: ev.Id));
        Assert.Equal(10.00m, eventReservation.BasePrice); // 2 h × 5 KM special rate
        Assert.Equal("Test događaj", eventReservation.EventName);

        _host.User.SignIn(Emir);
        var full = await Assert.ThrowsAsync<ClientException>(() => _host.Reservations.InsertAsync(Request(4, SpotId(), eventId: ev.Id)));
        Assert.Contains("Sva mjesta za događaj", full.Message);
        Assert.True(activeSpots > 1);
    }
}

internal static class ServiceProviderExtensions
{
    public static ParkNow.Services.IReservationService GetRequiredServiceReservations(this IServiceProvider sp)
        => (ParkNow.Services.IReservationService)sp.GetService(typeof(ParkNow.Services.IReservationService))!;
}
