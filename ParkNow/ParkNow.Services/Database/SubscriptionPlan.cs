using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class SubscriptionPlan
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public int DurationDays { get; set; }

    public decimal Price { get; set; }

    public int DiscountPercent { get; set; }

    public bool IsActive { get; set; } = true;
}
