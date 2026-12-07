namespace ParkNow.Model.Requests;

public class ParkingSpotInsertRequest
{
    public int ParkingId { get; set; }

    public string Label { get; set; } = string.Empty;

    public int VehicleTypeId { get; set; }

    public bool IsActive { get; set; } = true;
}
