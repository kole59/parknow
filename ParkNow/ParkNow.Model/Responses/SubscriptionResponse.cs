using ParkNow.Model.Enums;

namespace ParkNow.Model.Responses;

public class SubscriptionResponse
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string UserFullName { get; set; } = string.Empty;

    public int SubscriptionPlanId { get; set; }

    public string PlanName { get; set; } = string.Empty;

    public int DurationDays { get; set; }

    public int? ParkingId { get; set; }

    public string? ParkingName { get; set; }

    public int? ZoneId { get; set; }

    public string? ZoneName { get; set; }

    public string CityName { get; set; } = string.Empty;

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public SubscriptionStatus Status { get; set; }

    public decimal PricePaid { get; set; }

    public int DiscountPercent { get; set; }

    public DateTime CreatedAt { get; set; }

    /// <summary>True for the owner of a subscription waiting for payment.</summary>
    public bool CanPay { get; set; }

    /// <summary>True for the owner of an active subscription (buys the next period, starting when this one ends).</summary>
    public bool CanRenew { get; set; }
}
