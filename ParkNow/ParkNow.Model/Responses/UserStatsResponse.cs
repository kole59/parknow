namespace ParkNow.Model.Responses;

/// <summary>
/// Statistics on the mobile profile screen.
/// </summary>
public class UserStatsResponse
{
    public int ReservationCount { get; set; }

    public int CompletedCount { get; set; }

    /// <summary>Paid for reservations minus refunds, in KM.</summary>
    public decimal TotalSpent { get; set; }

    public int? FavoriteParkingId { get; set; }

    /// <summary>Parking with the most reservations, or null before the first one.</summary>
    public string? FavoriteParkingName { get; set; }
}
