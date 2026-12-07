namespace ParkNow.Model.Constants;

/// <summary>
/// SignalR event names on /hubs/notifications. The Flutter apps use the same strings.
/// </summary>
public static class HubEvents
{
    public const string HubPath = "/hubs/notifications";
    public const string AdminsGroup = "Admins";

    /// <summary>New notification for the owner (NotificationResponse).</summary>
    public const string NotificationReceived = "NotificationReceived";

    /// <summary>Reservation status changed (ReservationStatusChangedEvent) for the owner, watchers and admins.</summary>
    public const string ReservationStatusChanged = "ReservationStatusChanged";

    /// <summary>Free spots on a parking may have changed (ParkingAvailabilityChangedEvent), for everyone.</summary>
    public const string ParkingAvailabilityChanged = "ParkingAvailabilityChanged";

    /// <summary>Dashboard numbers changed (AdminDashboardChangedEvent), for admins.</summary>
    public const string AdminDashboardChanged = "AdminDashboardChanged";

    public static string ReservationGroup(int reservationId) => $"reservation-{reservationId}";
}
