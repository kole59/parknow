namespace ParkNow.Model.Responses;

public class SubscriptionPlanResponse : IDeletableResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int DurationDays { get; set; }

    public decimal Price { get; set; }

    public int DiscountPercent { get; set; }

    public bool IsActive { get; set; }

    public int ActiveSubscriptionCount { get; set; }

    public bool CanDelete { get; set; }

    public string? DeleteBlockedReason { get; set; }
}
