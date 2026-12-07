namespace ParkNow.Model.Requests;

public class ParkingSpotUpdateRequest
{
    public string Label { get; set; } = string.Empty;

    public int VehicleTypeId { get; set; }

    public bool IsActive { get; set; } = true;
}
