using ParkNow.Model.Enums;

namespace ParkNow.Model.Responses;

public class PromoCodeResponse : IDeletableResponse
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DiscountType DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public int? MaxUses { get; set; }

    /// <summary>Paid reservations that used the code.</summary>
    public int UsedCount { get; set; }

    public decimal? MinReservationAmount { get; set; }

    public bool IsActive { get; set; }

    /// <summary>Active, inside its period and not used up.</summary>
    public bool IsValidNow { get; set; }

    /// <summary>Sum of promo discounts on paid reservations (Confirmed or Completed).</summary>
    public decimal TotalDiscount { get; set; }

    public bool CanDelete { get; set; } = true;

    public string? DeleteBlockedReason { get; set; }
}
