namespace ParkNow.Model.Requests;

/// <summary>Review written from a completed reservation. The parking and the author come from the reservation and the JWT.</summary>
public class ReviewInsertRequest
{
    public int ReservationId { get; set; }

    /// <summary>1 to 5 stars.</summary>
    public int Rating { get; set; }

    public string? Comment { get; set; }
}
