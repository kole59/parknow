using System.ComponentModel.DataAnnotations;
using ParkNow.Model.Enums;

namespace ParkNow.Services.Database;

/// <summary>
/// Paid monthly or yearly discount for one parking or one zone.
/// </summary>
public class Subscription : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int SubscriptionPlanId { get; set; }

    public SubscriptionPlan SubscriptionPlan { get; set; } = null!;

    public int? ParkingId { get; set; }

    public Parking? Parking { get; set; }

    public int? ZoneId { get; set; }

    public Zone? Zone { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public SubscriptionStatus Status { get; set; }

    public decimal PricePaid { get; set; }

    public int DiscountPercent { get; set; }

    public DateTime CreatedAt { get; set; }
}
