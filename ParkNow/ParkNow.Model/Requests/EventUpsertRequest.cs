namespace ParkNow.Model.Requests;

/// <summary>
/// Event at a parking. The image is uploaded separately (PUT /Events/{id}/Image).
/// </summary>
public class EventUpsertRequest
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int ParkingId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    /// <summary>Spots held back for event reservations; at most the number of active spots.</summary>
    public int ReservedSpotsCount { get; set; }

    public decimal? SpecialHourlyRate { get; set; }

    /// <summary>Closed: the parking is closed to the public during the event and takes no reservations.</summary>
    public bool IsClosed { get; set; }
}
