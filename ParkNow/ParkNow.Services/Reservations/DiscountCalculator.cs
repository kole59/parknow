using ParkNow.Model.Enums;

namespace ParkNow.Services.Reservations;

public record DiscountResult(decimal SubscriptionDiscount, decimal PromoDiscount, decimal Total);

/// <summary>
/// Subscription discount first (percent of the base price), then the promo code on what remains.
/// The total never goes below zero and every amount is rounded to 2 decimals.
/// </summary>
public static class DiscountCalculator
{
    public static DiscountResult Apply(decimal basePrice, int subscriptionPercent, DiscountType? promoType, decimal promoValue)
    {
        var subscription = Round(basePrice * subscriptionPercent / 100m);
        var afterSubscription = basePrice - subscription;

        var promo = promoType switch
        {
            DiscountType.Percentage => Round(afterSubscription * promoValue / 100m),
            DiscountType.FixedAmount => Math.Min(promoValue, afterSubscription),
            _ => 0m
        };

        var total = Math.Max(0m, afterSubscription - promo);
        return new DiscountResult(subscription, promo, Round(total));
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
