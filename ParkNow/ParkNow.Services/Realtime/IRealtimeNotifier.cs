using ParkNow.Model.Responses;

namespace ParkNow.Services.Realtime;

/// <summary>
/// Pushes events to connected apps. Implemented in the WebAPI with SignalR (NotificationHub); tests use a fake.
/// </summary>
public interface IRealtimeNotifier
{
    Task NotificationAsync(int userId, NotificationResponse notification, CancellationToken cancellationToken = default);

    Task ReservationStatusChangedAsync(ReservationStatusChangedEvent change, CancellationToken cancellationToken = default);

    Task ParkingAvailabilityChangedAsync(ParkingAvailabilityChangedEvent change, CancellationToken cancellationToken = default);

    Task AdminDashboardChangedAsync(AdminDashboardChangedEvent change, CancellationToken cancellationToken = default);
}
