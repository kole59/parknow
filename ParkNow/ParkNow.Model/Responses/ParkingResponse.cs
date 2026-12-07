namespace ParkNow.Model.Responses;

public class ParkingResponse : IDeletableResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? Description { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public int CityId { get; set; }

    public string CityName { get; set; } = string.Empty;

    public int ZoneId { get; set; }

    public string ZoneName { get; set; } = string.Empty;

    public string ZoneColorHex { get; set; } = string.Empty;

    public decimal BaseHourlyRate { get; set; }

    public decimal? DailyMaxPrice { get; set; }

    /// <summary>Opening hours in local time; null means open 0-24.</summary>
    public TimeOnly? OpenFrom { get; set; }

    public TimeOnly? OpenTo { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int TotalSpots { get; set; }

    /// <summary>Free spots for the period in the search (From/To); null when no period was given.</summary>
    public int? AvailableSpots { get; set; }

    public double? AverageRating { get; set; }

    public int ReviewCount { get; set; }

    public int? CoverImageId { get; set; }

    public List<int> ImageIds { get; set; } = new();

    public bool IsFavorite { get; set; }

    public bool CanDelete { get; set; }

    public string? DeleteBlockedReason { get; set; }
}
