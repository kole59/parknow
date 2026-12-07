using ParkNow.Services.Formatting;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Services.Database;
using ParkNow.Services.Pricing;

namespace ParkNow.Services.Reservations;

public class ReservationPricingService : IReservationPricingService
{
    private readonly ParkNowDbContext _dbContext;
    private readonly IPricingService _pricingService;

    public ReservationPricingService(ParkNowDbContext dbContext, IPricingService pricingService)
    {
        _dbContext = dbContext;
        _pricingService = pricingService;
    }

    public async Task<ReservationQuote> QuoteAsync(int userId, int parkingId, DateTime startUtc, DateTime endUtc, int? eventId, string? promoCode, CancellationToken cancellationToken = default)
    {
        var parking = await _dbContext.Parkings.AsNoTracking()
            .Where(p => p.Id == parkingId)
            .Select(p => new { p.Id, p.ZoneId })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Parking nije pronađen.");

        var quote = new ReservationQuote();
        if (eventId.HasValue)
        {
            var ev = await _dbContext.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken)
                ?? throw new NotFoundException("Događaj nije pronađen.");
            if (ev.ParkingId != parking.Id)
            {
                throw new ClientException("Događaj ne pripada odabranom parkingu.");
            }

            if (ev.IsClosed)
            {
                throw new ClientException($"Parking je zatvoren za javnost tokom događaja \"{ev.Name}\".");
            }

            if (!(startUtc < ev.EndTime && endUtc > ev.StartTime))
            {
                throw new ClientException($"Termin se ne poklapa s događajem \"{ev.Name}\".");
            }

            quote.EventId = ev.Id;
            quote.EventName = ev.Name;
        }

        quote.Breakdown = await _pricingService.CalculateAsync(parking.Id, startUtc, endUtc, eventId, cancellationToken);
        var basePrice = quote.Breakdown.BasePrice;

        // Best active subscription that covers the start of the stay, for this parking or its zone.
        var subscription = await _dbContext.Subscriptions.AsNoTracking()
            .Where(s => s.UserId == userId && s.Status == SubscriptionStatus.Active
                && s.StartDate <= startUtc && s.EndDate > startUtc
                && (s.ParkingId == parking.Id || s.ZoneId == parking.ZoneId))
            .OrderByDescending(s => s.DiscountPercent)
            .Select(s => new { s.Id, s.DiscountPercent, PlanName = s.SubscriptionPlan.Name })
            .FirstOrDefaultAsync(cancellationToken);

        var subscriptionPercent = subscription?.DiscountPercent ?? 0;
        DiscountType? promoType = null;
        var promoValue = 0m;

        if (!string.IsNullOrWhiteSpace(promoCode))
        {
            var code = promoCode.Trim().ToUpperInvariant();
            var promo = await _dbContext.PromoCodes.AsNoTracking().FirstOrDefaultAsync(p => p.Code == code, cancellationToken);
            var now = DateTime.UtcNow;
            if (promo == null || !promo.IsActive)
            {
                throw new ClientException($"Promo kod \"{code}\" ne postoji ili nije aktivan.");
            }

            if (now < promo.ValidFrom || now > promo.ValidTo)
            {
                throw new ClientException($"Promo kod \"{code}\" trenutno nije važeći.");
            }

            if (promo.MaxUses.HasValue && promo.UsedCount >= promo.MaxUses)
            {
                throw new ClientException($"Promo kod \"{code}\" je iskorišten.");
            }

            var afterSubscription = basePrice - DiscountCalculator.Apply(basePrice, subscriptionPercent, null, 0).SubscriptionDiscount;
            if (promo.MinReservationAmount.HasValue && afterSubscription < promo.MinReservationAmount)
            {
                throw new ClientException($"Promo kod \"{code}\" važi za rezervacije od najmanje {BsFormat.Money(promo.MinReservationAmount ?? 0)}.");
            }

            promoType = promo.DiscountType;
            promoValue = promo.DiscountValue;
            quote.PromoCodeId = promo.Id;
            quote.PromoCode = promo.Code;
        }

        var result = DiscountCalculator.Apply(basePrice, subscriptionPercent, promoType, promoValue);
        if (subscription != null && result.SubscriptionDiscount > 0)
        {
            quote.SubscriptionId = subscription.Id;
            quote.SubscriptionName = $"{subscription.PlanName} ({subscription.DiscountPercent}%)";
        }

        quote.SubscriptionDiscount = result.SubscriptionDiscount;
        quote.PromoDiscount = result.PromoDiscount;
        quote.TotalPrice = result.Total;
        return quote;
    }
}
