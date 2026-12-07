namespace ParkNow.Model.Responses;

/// <summary>
/// Price breakdown shown before booking: tariffs, subscription discount, promo discount, total.
/// </summary>
public class ReservationQuoteResponse
{
    public int ParkingId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int TotalMinutes { get; set; }

    public decimal BasePrice { get; set; }

    public int DailyCapsApplied { get; set; }

    public string Summary { get; set; } = string.Empty;

    public List<PriceSegmentResponse> Segments { get; set; } = new();

    public decimal SubscriptionDiscount { get; set; }

    /// <summary>E.g. "Mjesečna pretplata (20%)" when a subscription applies.</summary>
    public string? SubscriptionName { get; set; }

    public decimal PromoDiscount { get; set; }

    public string? PromoCode { get; set; }

    public decimal TotalPrice { get; set; }

    public int? EventId { get; set; }

    public string? EventName { get; set; }
}
