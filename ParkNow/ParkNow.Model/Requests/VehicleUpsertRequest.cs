namespace ParkNow.Model.Requests;

public class VehicleUpsertRequest
{
    public int VehicleTypeId { get; set; }

    /// <summary>BiH format, e.g. A12-K-345.</summary>
    public string LicensePlate { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public string? Nickname { get; set; }

    public bool IsDefault { get; set; }
}
