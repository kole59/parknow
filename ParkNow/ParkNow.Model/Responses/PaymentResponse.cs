using ParkNow.Model.Enums;

namespace ParkNow.Model.Responses;

public class PaymentResponse
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string UserFullName { get; set; } = string.Empty;

    public PaymentPurpose Purpose { get; set; }

    public int? ReservationId { get; set; }

    public string? ReservationCode { get; set; }

    public ReservationStatusCode? ReservationStatus { get; set; }

    public int? SubscriptionId { get; set; }

    public SubscriptionStatus? SubscriptionStatus { get; set; }

    public decimal Amount { get; set; }

    public decimal? AmountReceived { get; set; }

    public decimal AmountRefunded { get; set; }

    public string Currency { get; set; } = string.Empty;

    public PaymentStatus Status { get; set; }

    public string? FailureMessage { get; set; }

    /// <summary>Stripe reference shown in the admin details and the receipt e-mail.</summary>
    public string StripePaymentIntentId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? PaidAt { get; set; }
}
