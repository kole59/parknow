using ParkNow.Model.Enums;

namespace ParkNow.Model.Messages;

/// <summary>
/// Published after every reservation status change is committed (created, confirmed, cancelled, expired, completed).
/// The Worker turns it into an e-mail.
/// </summary>
public class ReservationStatusChanged
{
    public int ReservationId { get; set; }

    public string ReservationCode { get; set; } = string.Empty;

    public int UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string ParkingName { get; set; } = string.Empty;

    public string SpotLabel { get; set; } = string.Empty;

    public string LicensePlate { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    /// <summary>Null when the reservation was just created.</summary>
    public string? OldStatus { get; set; }

    public string NewStatus { get; set; } = string.Empty;

    /// <summary>Picks the e-mail template (names can be renamed by an admin, codes cannot).</summary>
    public ReservationStatusCode NewStatusCode { get; set; }

    /// <summary>Cancelled automatically because the payment deadline passed.</summary>
    public bool Expired { get; set; }

    /// <summary>Cancellation or expiry reason.</summary>
    public string? Reason { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime? PaymentDeadline { get; set; }

    public decimal? RefundAmount { get; set; }

    public DateTime OccurredAt { get; set; }
}
