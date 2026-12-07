using ParkNow.Model.Enums;

namespace ParkNow.Model.Requests;

/// <summary>
/// Only a status whose system code is missing can be added (e.g. after it was deleted by mistake).
/// </summary>
public class ReservationStatusInsertRequest
{
    public ReservationStatusCode Code { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ColorHex { get; set; } = "#9E9E9E";
}
