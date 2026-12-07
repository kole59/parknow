namespace ParkNow.Model.Requests;

/// <summary>Buys a plan for exactly one parking or one zone. Price and discount come from the plan.</summary>
public class SubscriptionInsertRequest
{
    public int SubscriptionPlanId { get; set; }

    public int? ParkingId { get; set; }

    public int? ZoneId { get; set; }
}
