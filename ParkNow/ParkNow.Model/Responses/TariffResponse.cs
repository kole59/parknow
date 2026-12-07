using ParkNow.Model.Enums;

namespace ParkNow.Model.Responses;

public class TariffResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int? ZoneId { get; set; }

    public string? ZoneName { get; set; }

    public int? ParkingId { get; set; }

    public string? ParkingName { get; set; }

    public int CityId { get; set; }

    public string CityName { get; set; } = string.Empty;

    public DayType DayType { get; set; }

    public TimeOnly TimeFrom { get; set; }

    public TimeOnly TimeTo { get; set; }

    public decimal HourlyRate { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public bool IsActive { get; set; }
}
