using ParkNow.Model.Enums;

namespace ParkNow.Model.SearchObjects;

public class SubscriptionSearch : BaseSearchObject
{
    /// <summary>Admin only; a regular user always gets their own subscriptions.</summary>
    public int? UserId { get; set; }

    /// <summary>User name (admin list).</summary>
    public string? FTS { get; set; }

    public int? SubscriptionPlanId { get; set; }

    public SubscriptionStatus? Status { get; set; }
}
