using ParkNow.Model.Enums;

namespace ParkNow.Model.Requests;

public class PromoCodeUpsertRequest
{
    public string Code { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DiscountType DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public int? MaxUses { get; set; }

    public decimal? MinReservationAmount { get; set; }

    public bool IsActive { get; set; } = true;
}
