namespace ParkNow.Model.SearchObjects;

public class ParkingSearch : BaseSearchObject
{
    /// <summary>Matches name or address.</summary>
    public string? FTS { get; set; }

    public int? CityId { get; set; }

    public int? ZoneId { get; set; }

    /// <summary>Admin only; other users always get active parkings.</summary>
    public bool? IsActive { get; set; }

    /// <summary>Period (UTC) for AvailableSpots. Both must be set.</summary>
    public DateTime? From { get; set; }

    public DateTime? To { get; set; }

    public int? VehicleTypeId { get; set; }

    /// <summary>With From/To: only parkings that have a free spot.</summary>
    public bool? OnlyAvailable { get; set; }

    public bool? OnlyFavorites { get; set; }

    /// <summary>Map viewport.</summary>
    public double? MinLatitude { get; set; }

    public double? MaxLatitude { get; set; }

    public double? MinLongitude { get; set; }

    public double? MaxLongitude { get; set; }
}
