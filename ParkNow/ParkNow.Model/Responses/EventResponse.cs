namespace ParkNow.Model.Responses;

public class EventResponse : IDeletableResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool HasImage { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int ParkingId { get; set; }

    public string ParkingName { get; set; } = string.Empty;

    public string CityName { get; set; } = string.Empty;

    public int ReservedSpotsCount { get; set; }

    public decimal? SpecialHourlyRate { get; set; }

    public bool IsClosed { get; set; }

    public DateTime CreatedAt { get; set; }

    /// <summary>Active event reservations (Confirmed or Pending within the payment deadline).</summary>
    public int ReservationsCount { get; set; }

    /// <summary>Event spots still free; 0 for a closed event.</summary>
    public int FreeSpots { get; set; }

    public bool CanDelete { get; set; } = true;

    public string? DeleteBlockedReason { get; set; }
}
