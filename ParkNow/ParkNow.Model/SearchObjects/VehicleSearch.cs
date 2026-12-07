namespace ParkNow.Model.SearchObjects;

public class VehicleSearch : BaseSearchObject
{
    /// <summary>Admin only; a regular user always gets their own vehicles.</summary>
    public int? UserId { get; set; }

    public string? LicensePlate { get; set; }

    public int? VehicleTypeId { get; set; }

    public bool? IsActive { get; set; }
}
