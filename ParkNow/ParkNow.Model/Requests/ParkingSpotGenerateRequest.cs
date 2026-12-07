namespace ParkNow.Model.Requests;

/// <summary>
/// Creates Count spots labelled Prefix + number, e.g. prefix "C", start 1, count 10 → C01..C10.
/// </summary>
public class ParkingSpotGenerateRequest
{
    public int ParkingId { get; set; }

    public string Prefix { get; set; } = string.Empty;

    public int StartNumber { get; set; } = 1;

    public int Count { get; set; }

    public int VehicleTypeId { get; set; }
}
