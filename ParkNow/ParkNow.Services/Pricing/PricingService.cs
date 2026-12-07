using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Services.Database;

namespace ParkNow.Services.Pricing;

public class PricingService : IPricingService
{
    private readonly ParkNowDbContext _dbContext;

    public PricingService(ParkNowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PriceBreakdown> CalculateAsync(int parkingId, DateTime fromUtc, DateTime toUtc, int? eventId = null, CancellationToken cancellationToken = default)
    {
        var parking = await _dbContext.Parkings.AsNoTracking()
            .Where(p => p.Id == parkingId)
            .Select(p => new { p.Id, p.ZoneId, p.BaseHourlyRate, p.DailyMaxPrice })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Parking nije pronađen.");

        var tariffs = await _dbContext.Tariffs.AsNoTracking()
            .Where(t => t.IsActive
                && (t.ParkingId == parking.Id || t.ZoneId == parking.ZoneId)
                && t.ValidFrom <= fromUtc
                && (t.ValidTo == null || t.ValidTo > fromUtc))
            .Select(t => new PricingTariff(t.Name, t.DayType, new TimeRange(t.TimeFrom, t.TimeTo), t.HourlyRate, t.ParkingId != null))
            .ToListAsync(cancellationToken);

        decimal? eventRate = null;
        string? eventName = null;
        if (eventId.HasValue)
        {
            var ev = await _dbContext.Events.AsNoTracking()
                .Where(e => e.Id == eventId && e.ParkingId == parkingId)
                .Select(e => new { e.Name, e.SpecialHourlyRate })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new ClientException("Događaj ne pripada ovom parkingu.");
            eventRate = ev.SpecialHourlyRate;
            eventName = ev.Name;
        }

        var context = new PricingContext(parking.BaseHourlyRate, parking.DailyMaxPrice, tariffs, eventRate, eventRate.HasValue ? eventName : null);
        return PriceCalculator.Calculate(context, fromUtc, toUtc);
    }

    public async Task<Dictionary<int, decimal>> CalculateManyAsync(IReadOnlyCollection<int> parkingIds, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        var parkings = await _dbContext.Parkings.AsNoTracking()
            .Where(p => parkingIds.Contains(p.Id))
            .Select(p => new { p.Id, p.ZoneId, p.BaseHourlyRate, p.DailyMaxPrice })
            .ToListAsync(cancellationToken);
        var zoneIds = parkings.Select(p => p.ZoneId).Distinct().ToList();

        var tariffs = await _dbContext.Tariffs.AsNoTracking()
            .Where(t => t.IsActive
                && ((t.ParkingId != null && parkingIds.Contains(t.ParkingId.Value)) || (t.ZoneId != null && zoneIds.Contains(t.ZoneId.Value)))
                && t.ValidFrom <= fromUtc
                && (t.ValidTo == null || t.ValidTo > fromUtc))
            .Select(t => new { t.ParkingId, t.ZoneId, Tariff = new PricingTariff(t.Name, t.DayType, new TimeRange(t.TimeFrom, t.TimeTo), t.HourlyRate, t.ParkingId != null) })
            .ToListAsync(cancellationToken);

        var result = new Dictionary<int, decimal>();
        foreach (var parking in parkings)
        {
            var own = tariffs.Where(t => t.ParkingId == parking.Id || t.ZoneId == parking.ZoneId).Select(t => t.Tariff).ToList();
            var context = new PricingContext(parking.BaseHourlyRate, parking.DailyMaxPrice, own, null, null);
            result[parking.Id] = PriceCalculator.Calculate(context, fromUtc, toUtc).BasePrice;
        }

        return result;
    }
}
