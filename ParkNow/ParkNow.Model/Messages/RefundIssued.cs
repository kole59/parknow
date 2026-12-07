namespace ParkNow.Model.Messages;

/// <summary>Published after a refund is sent to Stripe. The Worker e-mails the amount and the expected time.</summary>
public class RefundIssued
{
    public int RefundId { get; set; }

    public int UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string ReservationCode { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public int Percent { get; set; }

    public string Reason { get; set; } = string.Empty;

    public DateTime IssuedAt { get; set; }
}
