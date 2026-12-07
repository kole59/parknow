namespace ParkNow.Model.Responses;

/// <summary>Everything the mobile Payment Sheet needs. The publishable key comes from the server, not from app code.</summary>
public class PaymentIntentResponse
{
    public int PaymentId { get; set; }

    public string ClientSecret { get; set; } = string.Empty;

    public string PublishableKey { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    /// <summary>Reservation payment deadline, for the countdown on the payment screen.</summary>
    public DateTime? PaymentDeadline { get; set; }
}
