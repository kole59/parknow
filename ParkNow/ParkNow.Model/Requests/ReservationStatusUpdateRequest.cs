namespace ParkNow.Model.Requests;

/// <summary>
/// Display name and colour can change; the system code cannot.
/// </summary>
public class ReservationStatusUpdateRequest
{
    public string Name { get; set; } = string.Empty;

    public string ColorHex { get; set; } = "#9E9E9E";
}
