namespace ParkNow.Model.Requests;

public class ReviewUpdateRequest
{
    /// <summary>1 to 5 stars.</summary>
    public int Rating { get; set; }

    public string? Comment { get; set; }
}
