namespace ParkNow.Model.Responses;

public class ParkingRecommendationResponse
{
    public int ParkingId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string CityName { get; set; } = string.Empty;

    public string ZoneName { get; set; } = string.Empty;

    /// <summary>Id for GET /ParkingImages/{id}; null when the parking has no image.</summary>
    public int? CoverImageId { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public double DistanceKm { get; set; }

    public int FreeSpots { get; set; }

    public int TotalSpots { get; set; }

    public double? AverageRating { get; set; }

    public int ReviewCount { get; set; }

    /// <summary>Base price for the requested period, before subscription and promo discounts.</summary>
    public decimal EstimatedPrice { get; set; }

    /// <summary>Weighted score between 0 and 1.</summary>
    public double Score { get; set; }

    /// <summary>Why the parking is suggested, the strongest reason first.</summary>
    public List<RecommendationReason> Reasons { get; set; } = new();
}

public class RecommendationReason
{
    /// <summary>Proximity, History, Rating, Popularity or Availability.</summary>
    public string Signal { get; set; } = string.Empty;

    /// <summary>Weight times the normalized signal; the contributions add up to Score.</summary>
    public double Contribution { get; set; }

    public string Text { get; set; } = string.Empty;
}
