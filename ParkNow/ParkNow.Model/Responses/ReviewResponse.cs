namespace ParkNow.Model.Responses;

public class ReviewResponse
{
    public int Id { get; set; }

    public int UserId { get; set; }

    /// <summary>First name and the initial of the last name, e.g. "Amina H.".</summary>
    public string UserDisplayName { get; set; } = string.Empty;

    public int ParkingId { get; set; }

    public string ParkingName { get; set; } = string.Empty;

    public int ReservationId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    /// <summary>The author can change the review for 48 hours after writing it.</summary>
    public bool CanEdit { get; set; }

    /// <summary>The author (within 48 hours) or an admin can remove it.</summary>
    public bool CanDelete { get; set; }
}
