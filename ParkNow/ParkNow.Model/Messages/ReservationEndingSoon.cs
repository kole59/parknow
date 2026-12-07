namespace ParkNow.Model.Messages;

/// <summary>Published by the lifecycle job shortly before a paid reservation ends. The Worker sends a reminder e-mail.</summary>
public class ReservationEndingSoon
{
    public int ReservationId { get; set; }

    public string ReservationCode { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string ParkingName { get; set; } = string.Empty;

    public string SpotLabel { get; set; } = string.Empty;

    public DateTime EndTime { get; set; }
}
