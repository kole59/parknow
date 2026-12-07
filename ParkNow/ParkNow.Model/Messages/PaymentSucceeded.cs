namespace ParkNow.Model.Messages;

/// <summary>Published after a payment is confirmed on the server. The Worker sends the receipt e-mail.</summary>
public class PaymentSucceeded
{
    public int PaymentId { get; set; }

    public int UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    /// <summary>"Rezervacija PN-ABC123" or "Pretplata Mjesečna".</summary>
    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string StripeReference { get; set; } = string.Empty;

    public DateTime PaidAt { get; set; }
}
