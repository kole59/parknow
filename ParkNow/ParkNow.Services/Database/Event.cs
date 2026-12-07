using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

/// <summary>
/// Concert, match or festival with a number of spots reserved at one parking.
/// During the event those spots can be booked only through the event.
/// </summary>
public class Event : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public byte[]? Image { get; set; }

    [MaxLength(50)]
    public string? ImageMimeType { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int ParkingId { get; set; }

    public Parking Parking { get; set; } = null!;

    public int ReservedSpotsCount { get; set; }

    public decimal? SpecialHourlyRate { get; set; }

    public bool IsClosed { get; set; }

    public DateTime CreatedAt { get; set; }
}
