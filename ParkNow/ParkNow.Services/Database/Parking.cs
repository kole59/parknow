using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class Parking : IHasCreatedAt, IHasUpdatedAt
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public int CityId { get; set; }

    public City City { get; set; } = null!;

    public int ZoneId { get; set; }

    public Zone Zone { get; set; } = null!;

    /// <summary>
    /// Fallback hourly rate when no tariff covers a period.
    /// </summary>
    public decimal BaseHourlyRate { get; set; }

    /// <summary>
    /// Optional cap for every full 24 hours of parking.
    /// </summary>
    public decimal? DailyMaxPrice { get; set; }

    /// <summary>
    /// Opening hours; both null means open 24 hours.
    /// </summary>
    public TimeOnly? OpenFrom { get; set; }

    public TimeOnly? OpenTo { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<ParkingImage> Images { get; set; } = new List<ParkingImage>();

    public ICollection<ParkingSpot> Spots { get; set; } = new List<ParkingSpot>();

    public ICollection<Tariff> Tariffs { get; set; } = new List<Tariff>();

    public ICollection<Review> Reviews { get; set; } = new List<Review>();

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
