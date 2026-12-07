using System.ComponentModel.DataAnnotations;
using ParkNow.Model.Enums;

namespace ParkNow.Services.Database;

/// <summary>
/// Stripe payment for a reservation or a subscription. Success is recorded only by the server.
/// </summary>
public class Payment : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public PaymentPurpose Purpose { get; set; }

    public int? ReservationId { get; set; }

    public Reservation? Reservation { get; set; }

    public int? SubscriptionId { get; set; }

    public Subscription? Subscription { get; set; }

    public decimal Amount { get; set; }

    /// <summary>
    /// Amount actually charged according to Stripe. Refunds are calculated from this value.
    /// </summary>
    public decimal? AmountReceived { get; set; }

    [Required]
    [MaxLength(3)]
    public string Currency { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string StripePaymentIntentId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? StripeChargeId { get; set; }

    public PaymentStatus Status { get; set; }

    [MaxLength(500)]
    public string? FailureMessage { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? PaidAt { get; set; }

    public ICollection<Refund> Refunds { get; set; } = new List<Refund>();
}
