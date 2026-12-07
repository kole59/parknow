using Microsoft.AspNetCore.SignalR;
using ParkNow.Model.Constants;
using ParkNow.Model.Responses;
using ParkNow.Services.Realtime;
using ParkNow.WebAPI.Hubs;

namespace ParkNow.WebAPI.Services;

public class SignalRRealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<NotificationHub> _hub;

    public SignalRRealtimeNotifier(IHubContext<NotificationHub> hub)
    {
        _hub = hub;
    }

    public Task NotificationAsync(int userId, NotificationResponse notification, CancellationToken cancellationToken = default)
        => _hub.Clients.User(userId.ToString()).SendAsync(HubEvents.NotificationReceived, notification, cancellationToken);

    /// <summary>Owner, everyone watching the reservation and admins. A client may get it twice; it only refreshes.</summary>
    public async Task ReservationStatusChangedAsync(ReservationStatusChangedEvent change, CancellationToken cancellationToken = default)
    {
        await _hub.Clients.User(change.UserId.ToString()).SendAsync(HubEvents.ReservationStatusChanged, change, cancellationToken);
        await _hub.Clients.Groups(HubEvents.AdminsGroup, HubEvents.ReservationGroup(change.ReservationId))
            .SendAsync(HubEvents.ReservationStatusChanged, change, cancellationToken);
    }

    public Task ParkingAvailabilityChangedAsync(ParkingAvailabilityChangedEvent change, CancellationToken cancellationToken = default)
        => _hub.Clients.All.SendAsync(HubEvents.ParkingAvailabilityChanged, change, cancellationToken);

    public Task AdminDashboardChangedAsync(AdminDashboardChangedEvent change, CancellationToken cancellationToken = default)
        => _hub.Clients.Group(HubEvents.AdminsGroup).SendAsync(HubEvents.AdminDashboardChanged, change, cancellationToken);
}
