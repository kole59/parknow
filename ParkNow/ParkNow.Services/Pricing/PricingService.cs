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
}
