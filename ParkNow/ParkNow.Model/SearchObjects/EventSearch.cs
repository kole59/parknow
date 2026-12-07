namespace ParkNow.Model.SearchObjects;

public class EventSearch : BaseSearchObject
{
    public string? Name { get; set; }

    public int? ParkingId { get; set; }

    public int? CityId { get; set; }

    /// <summary>Events that end after this time (UTC).</summary>
    public DateTime? DateFrom { get; set; }

    /// <summary>Events that start before this time (UTC).</summary>
    public DateTime? DateTo { get; set; }

    /// <summary>Only events that have not ended yet.</summary>
    public bool? OnlyUpcoming { get; set; }
}
