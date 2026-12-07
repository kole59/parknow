using ParkNow.Services.Pricing;

namespace ParkNow.Services.Reservations;

public class ReservationQuote
{
    public PriceBreakdown Breakdown { get; set; } = new();

    public int? SubscriptionId { get; set; }

    public string? SubscriptionName { get; set; }

    public decimal SubscriptionDiscount { get; set; }

    public int? PromoCodeId { get; set; }

    public string? PromoCode { get; set; }

    public decimal PromoDiscount { get; set; }

    public decimal TotalPrice { get; set; }

    public int? EventId { get; set; }

    public string? EventName { get; set; }
}

/// <summary>
/// Full reservation price: tariffs (PriceCalculator), the user's subscription discount and a promo code.
/// Used by POST /Reservations/Quote and when a reservation is created, so both always agree.
/// </summary>
public interface IReservationPricingService
{
    Task<ReservationQuote> QuoteAsync(int userId, int parkingId, DateTime startUtc, DateTime endUtc, int? eventId, string? promoCode, CancellationToken cancellationToken = default);
}
