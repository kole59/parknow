namespace ParkNow.Model.SearchObjects;

public class AnnouncementSearch : BaseSearchObject
{
    public string? Title { get; set; }

    public int? CityId { get; set; }

    /// <summary>Announcements for this city plus those for all cities (mobile: the user's city).</summary>
    public int? ForCityId { get; set; }

    public DateTime? DateFrom { get; set; }

    public DateTime? DateTo { get; set; }
}
