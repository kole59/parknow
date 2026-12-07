namespace ParkNow.Model.Requests;

/// <summary>News for users. The image is uploaded separately (PUT /Announcements/{id}/Image).</summary>
public class AnnouncementUpsertRequest
{
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    /// <summary>Optional: only users from this city are notified. Empty means everyone.</summary>
    public int? CityId { get; set; }
}
