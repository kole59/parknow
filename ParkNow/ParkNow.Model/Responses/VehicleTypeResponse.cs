namespace ParkNow.Model.Responses;

public class VehicleTypeResponse : IDeletableResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool CanDelete { get; set; }

    public string? DeleteBlockedReason { get; set; }
}
