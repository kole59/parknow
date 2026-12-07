namespace ParkNow.Model.Requests;

public class ZoneUpsertRequest
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int CityId { get; set; }

    /// <summary>Map colour in #RRGGBB format.</summary>
    public string ColorHex { get; set; } = "#1565C0";
}
