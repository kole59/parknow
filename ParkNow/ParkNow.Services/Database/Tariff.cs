using System.ComponentModel.DataAnnotations;
using ParkNow.Model.Enums;

namespace ParkNow.Services.Database;

/// <summary>
/// Hourly rate for a zone or a single parking, for a time-of-day window on given days.
/// A window where TimeTo is not after TimeFrom crosses midnight; equal times mean the whole day.
/// </summary>
public class Tariff
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public int? ZoneId { get; set; }

    public Zone? Zone { get; set; }

    public int? ParkingId { get; set; }

    public Parking? Parking { get; set; }

    public DayType DayType { get; set; }

    public TimeOnly TimeFrom { get; set; }

    public TimeOnly TimeTo { get; set; }

    public decimal HourlyRate { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public bool IsActive { get; set; } = true;
}
