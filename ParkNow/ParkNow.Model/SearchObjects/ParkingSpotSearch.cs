namespace ParkNow.Model.SearchObjects;

public class ParkingSpotSearch : BaseSearchObject
{
    public int? ParkingId { get; set; }

    public int? VehicleTypeId { get; set; }

    public string? Label { get; set; }

    public bool? IsActive { get; set; }
}
