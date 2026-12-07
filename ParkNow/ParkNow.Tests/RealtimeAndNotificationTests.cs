using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Services.Database;
using Xunit;

namespace ParkNow.Tests;

public class RealtimeAndNotificationTests : IDisposable
{
    private const int Amina = 3;
    private const int Admin = 1;
    private readonly ReservationTestHost _host = new();
    private readonly DateTime _start = DateTime.UtcNow.Date.AddDays(3).AddHours(9);

    public void Dispose() => _host.Dispose();

    private async Task<int> CreateReservationAsync()
    {
        _host.User.SignIn(Amina);
        var spot = _host.Db.ParkingSpots.Where(s => s.ParkingId == 3 && s.VehicleTypeId == 1).OrderBy(s => s.Id).First().Id;
        return (await _host.Reservations.InsertAsync(new ReservationInsertRequest
        {
            ParkingSpotId = spot, VehicleId = 3, StartTime = _start, EndTime = _start.AddHours(2)
        })).Id;
    }

    [Fact]
    public async Task NewReservation_PushesNotificationStatusAvailabilityAndDashboard()
    {
        var id = await CreateReservationAsync();

        var (userId, notification) = Assert.Single(_host.Realtime.Notifications);
        Assert.Equal(Amina, userId);
        Assert.Equal(NotificationType.ReservationCreated, notification.Type);
        Assert.True(notification.Id > 0);
        var change = Assert.Single(_host.Realtime.StatusChanges);
        Assert.Equal((id, ReservationStatusCode.Pending, 3), (change.ReservationId, change.StatusCode, change.ParkingId));
        Assert.Equal(3, Assert.Single(_host.Realtime.Availability).ParkingId);
        Assert.NotEmpty(_host.Realtime.Dashboard);
    }

    [Fact]
    public async Task FailedRefund_RollsBack_AndPushesNothing()
    {
        var id = await CreateReservationAsync();
        await _host.Reservations.ConfirmPaymentAsync(id);
        _host.Db.Payments.Add(new Payment
        {
            UserId = Amina, ReservationId = id, Purpose = PaymentPurpose.Reservation, Amount = 4, AmountReceived = 4,
            Currency = "bam", StripePaymentIntentId = "pi_rb", Status = PaymentStatus.Succeeded
        });
        _host.Db.SaveChanges();
        _host.Db.TakeSavedNotifications();
        _host.Realtime.Notifications.Clear();
        _host.Realtime.StatusChanges.Clear();
        _host.Gateway.Fail = true;

        await _host.InNewScopeAsync(async sp =>
        {
            var reservations = sp.GetRequiredServiceReservations();
            await Assert.ThrowsAsync<ClientException>(() => reservations.CancelAsync(id, new ReservationCancelRequest()));
            return 0;
        });

        Assert.Empty(_host.Realtime.Notifications);
        Assert.Empty(_host.Realtime.StatusChanges);
    }

    [Fact]
    public async Task Notifications_AreOwnOnly_AndCanBeMarkedRead()
    {
        await CreateReservationAsync();
        var before = await _host.Notifications.GetUnreadCountAsync();
        var page = await _host.Notifications.GetAllAsync(new() { IsRead = false, PageSize = 100 });
        Assert.Equal(before, page.Items.Count);
        Assert.All(page.Items, n => Assert.False(n.IsRead));

        var first = page.Items.First();
        var read = await _host.Notifications.MarkAsReadAsync(first.Id);
        Assert.True(read.IsRead);
        Assert.Equal(before - 1, await _host.Notifications.GetUnreadCountAsync());

        _host.User.SignIn(4);
        await Assert.ThrowsAsync<NotFoundException>(() => _host.Notifications.MarkAsReadAsync(first.Id));

        _host.User.SignIn(Amina);
        await _host.Notifications.MarkAllAsReadAsync();
        Assert.Equal(0, await _host.Notifications.GetUnreadCountAsync());
    }

    [Fact]
    public async Task Announcement_ForCity_NotifiesOnlyThatCitysUsers()
    {
        _host.User.SignIn(Admin, admin: true);
        var cityId = 2;
        var expected = await _host.Db.Users.CountAsync(u => u.IsActive && !u.IsBlocked && u.CityId == cityId && u.UserRoles.Any(r => r.Role.Name == "User"));

        var announcement = await _host.Announcements.InsertAsync(new AnnouncementUpsertRequest { Title = "Radovi u Mostaru", Content = "Zatvorena ulica.", CityId = cityId });

        Assert.Equal("Admin Desktop", announcement.CreatedByName);
        Assert.Equal(expected, _host.Realtime.Notifications.Count(n => n.Notification.Type == NotificationType.Announcement));
        Assert.True(expected > 0);
        var cityOfRecipients = _host.Realtime.Notifications.Select(n => n.UserId).Distinct()
            .Select(id => _host.Db.Users.AsNoTracking().First(u => u.Id == id).CityId);
        Assert.All(cityOfRecipients, c => Assert.Equal(cityId, c));
    }

    [Fact]
    public async Task FailedPayment_NotifiesAdminsInbox()
    {
        var id = await CreateReservationAsync();
        var intent = await _host.Payments.CreateIntentAsync(new PaymentCreateIntentRequest { ReservationId = id });
        var intentId = _host.Db.Payments.AsNoTracking().First(p => p.Id == intent.PaymentId).StripePaymentIntentId;
        _host.Gateway.Intents[intentId] = _host.Gateway.Intents[intentId] with { FailureMessage = "Odbijeno" };

        await _host.Payments.HandleWebhookAsync($"payment_intent.payment_failed|{intentId}", "valid");

        Assert.Contains(_host.Realtime.Notifications, n => n.UserId == Admin && n.Notification.Type == NotificationType.PaymentFailed);
        Assert.Contains(_host.Realtime.Dashboard, d => d.Reason == "paymentFailed");
    }
}
