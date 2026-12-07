using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class Reservation : IHasCreatedAt, IHasUpdatedAt
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Code shown to the user and used at the parking entrance (QR).
    /// </summary>
    [Required]
    [MaxLength(12)]
    public string Code { get; set; } = string.Empty;

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int ParkingSpotId { get; set; }

    public ParkingSpot ParkingSpot { get; set; } = null!;

    public int VehicleId { get; set; }

    public Vehicle Vehicle { get; set; } = null!;

    public int StatusId { get; set; }

    public ReservationStatus Status { get; set; } = null!;

    public int? EventId { get; set; }

    public Event? Event { get; set; }

    public int? PromoCodeId { get; set; }

    public PromoCode? PromoCode { get; set; }

    public int? SubscriptionId { get; set; }

    public Subscription? Subscription { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    /// <summary>
    /// A pending reservation is cancelled automatically when it is not paid by this time.
    /// </summary>
    public DateTime? PaymentDeadline { get; set; }

    public decimal BasePrice { get; set; }

    public decimal SubscriptionDiscount { get; set; }

    public decimal PromoDiscount { get; set; }

    public decimal TotalPrice { get; set; }

    [MaxLength(500)]
    public string? AppliedTariffSummary { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<ReservationAuditLog> AuditLogs { get; set; } = new List<ReservationAuditLog>();

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public ICollection<Refund> Refunds { get; set; } = new List<Refund>();
}
