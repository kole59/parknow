using System.ComponentModel.DataAnnotations;
using ParkNow.Model.Enums;

namespace ParkNow.Services.Database;

public class PromoCode
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public DiscountType DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public int? MaxUses { get; set; }

    public int UsedCount { get; set; }

    public decimal? MinReservationAmount { get; set; }

    public bool IsActive { get; set; } = true;
}
