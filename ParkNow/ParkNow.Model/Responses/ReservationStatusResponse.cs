using ParkNow.Model.Enums;

namespace ParkNow.Model.Responses;

public class ReservationStatusResponse : IDeletableResponse
{
    public int Id { get; set; }

    /// <summary>System code used by the state machine; cannot be changed.</summary>
    public ReservationStatusCode Code { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ColorHex { get; set; } = string.Empty;

    public bool CanDelete { get; set; }

    public string? DeleteBlockedReason { get; set; }
}
