using ParkNow.Model.Enums;

namespace ParkNow.Model.SearchObjects;

public class PaymentSearch : BaseSearchObject
{
    /// <summary>Reservation code or Stripe reference.</summary>
    public string? FTS { get; set; }

    /// <summary>Admin only; a regular user always gets their own payments.</summary>
    public int? UserId { get; set; }

    public PaymentStatus? Status { get; set; }

    public PaymentPurpose? Purpose { get; set; }

    public int? ReservationId { get; set; }

    public DateTime? DateFrom { get; set; }

    public DateTime? DateTo { get; set; }
}
