namespace ParkNow.Model.SearchObjects;

/// <summary>Where and when the user wants to park. Not paged: take caps the result (max 10).</summary>
public class ParkingRecommendationSearch
{
    public const int DefaultTake = 5;
    public const int MaxTake = 10;

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    /// <summary>UTC start of the stay; default now.</summary>
    public DateTime? From { get; set; }

    /// <summary>UTC end of the stay; default From + 2 h.</summary>
    public DateTime? To { get; set; }

    /// <summary>The parking the user looked at and found full.</summary>
    public int? ExcludeParkingId { get; set; }

    public int? VehicleTypeId { get; set; }

    public int? Take { get; set; } = DefaultTake;
}
