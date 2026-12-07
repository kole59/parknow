namespace ParkNow.Model.Responses;

public class VehicleResponse : IDeletableResponse
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int VehicleTypeId { get; set; }

    public string VehicleTypeName { get; set; } = string.Empty;

    public string LicensePlate { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public string? Nickname { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool CanDelete { get; set; }

    public string? DeleteBlockedReason { get; set; }
}
