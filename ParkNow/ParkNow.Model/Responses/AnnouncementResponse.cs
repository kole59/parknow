namespace ParkNow.Model.Responses;

public class AnnouncementResponse
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public bool HasImage { get; set; }

    public int? CityId { get; set; }

    /// <summary>Null when the announcement is for all cities.</summary>
    public string? CityName { get; set; }

    public DateTime PublishedAt { get; set; }

    public string CreatedByName { get; set; } = string.Empty;
}
