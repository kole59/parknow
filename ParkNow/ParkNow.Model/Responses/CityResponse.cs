namespace ParkNow.Model.Responses;

public class CityResponse : IDeletableResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? PostalCode { get; set; }

    public bool IsActive { get; set; }

    public int ZoneCount { get; set; }

    public int ParkingCount { get; set; }

    public bool CanDelete { get; set; }

    public string? DeleteBlockedReason { get; set; }
}
