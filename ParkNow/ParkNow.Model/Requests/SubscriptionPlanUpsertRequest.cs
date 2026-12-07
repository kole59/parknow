namespace ParkNow.Model.Requests;

public class SubscriptionPlanUpsertRequest
{
    public string Name { get; set; } = string.Empty;

    public int DurationDays { get; set; }

    public decimal Price { get; set; }

    public int DiscountPercent { get; set; }

    public bool IsActive { get; set; } = true;
}
