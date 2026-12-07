namespace ParkNow.Model.Responses;

public class ParkingSpotResponse : IDeletableResponse
{
    public int Id { get; set; }

    public int ParkingId { get; set; }

    public string ParkingName { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public int VehicleTypeId { get; set; }

    public string VehicleTypeName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool CanDelete { get; set; }

    public string? DeleteBlockedReason { get; set; }
}
