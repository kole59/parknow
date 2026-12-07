namespace ParkNow.Model.Responses;

public class ZoneResponse : IDeletableResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int CityId { get; set; }

    public string CityName { get; set; } = string.Empty;

    public string ColorHex { get; set; } = string.Empty;

    public int ParkingCount { get; set; }

    public bool CanDelete { get; set; }

    public string? DeleteBlockedReason { get; set; }
}
