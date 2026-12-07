namespace ParkNow.Model.SearchObjects;

public class ReviewSearch : BaseSearchObject
{
    public int? ParkingId { get; set; }

    public int? UserId { get; set; }

    /// <summary>Only the signed-in user's own reviews.</summary>
    public bool? Mine { get; set; }

    public int? Rating { get; set; }

    /// <summary>Text in the comment, the author's name or the parking name.</summary>
    public string? Text { get; set; }
}
