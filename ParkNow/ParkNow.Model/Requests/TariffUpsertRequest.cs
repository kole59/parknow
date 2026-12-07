using ParkNow.Model.Enums;

namespace ParkNow.Model.Requests;

/// <summary>
/// Exactly one of ZoneId and ParkingId. TimeFrom == TimeTo means the whole day; TimeFrom &gt; TimeTo crosses midnight.
/// </summary>
public class TariffUpsertRequest
{
    public string Name { get; set; } = string.Empty;

    public int? ZoneId { get; set; }

    public int? ParkingId { get; set; }

    public DayType DayType { get; set; }

    public TimeOnly TimeFrom { get; set; }

    public TimeOnly TimeTo { get; set; }

    public decimal HourlyRate { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public bool IsActive { get; set; } = true;
}
