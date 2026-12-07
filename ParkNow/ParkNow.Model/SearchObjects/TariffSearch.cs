using ParkNow.Model.Enums;

namespace ParkNow.Model.SearchObjects;

public class TariffSearch : BaseSearchObject
{
    public int? ZoneId { get; set; }

    public int? ParkingId { get; set; }

    /// <summary>Zone tariffs of the parking's zone together with the parking's own tariffs.</summary>
    public int? ApplicableToParkingId { get; set; }

    public int? CityId { get; set; }

    public DayType? DayType { get; set; }

    public bool? IsActive { get; set; }
}
