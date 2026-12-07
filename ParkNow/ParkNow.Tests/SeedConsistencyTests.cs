using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using ParkNow.Model.Enums;
using ParkNow.Services.Database;
using ParkNow.Services.Pricing;

namespace ParkNow.Tests;

/// <summary>
/// Seeded reservation prices come from a Python generator. These tests recompute them with the real
/// PriceCalculator over the seeded tariffs, so the seed and the API never disagree.
/// No database is needed: seed rows are read from the EF design-time model.
/// </summary>
public class SeedConsistencyTests
{
    private static readonly IModel Model = CreateModel();

    private static IModel CreateModel()
    {
        var options = new DbContextOptionsBuilder<ParkNowDbContext>()
            .UseSqlServer("Server=localhost;Database=unused;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ParkNowDbContext(options);
        return context.GetService<IDesignTimeModel>().Model;
    }

    private static List<IDictionary<string, object?>> Seed<T>() =>
        Model.FindEntityType(typeof(T))!.GetSeedData().Select(d => (IDictionary<string, object?>)d.ToDictionary(kv => kv.Key, kv => (object?)kv.Value)).ToList();

    [Fact]
    public void SeededReservationPrices_MatchPriceCalculator()
    {
        var parkings = Seed<Parking>().ToDictionary(p => (int)p["Id"]!);
        var spots = Seed<ParkingSpot>().ToDictionary(s => (int)s["Id"]!, s => (int)s["ParkingId"]!);
        var tariffs = Seed<Tariff>();
        var reservations = Seed<Reservation>();

        Assert.NotEmpty(reservations);
        var mismatches = new List<string>();

        foreach (var r in reservations)
        {
            var parkingId = spots[(int)r["ParkingSpotId"]!];
            var parking = parkings[parkingId];
            var zoneId = (int)parking["ZoneId"]!;
            var start = (DateTime)r["StartTime"]!;

            var applicable = tariffs
                .Where(t => (bool)t["IsActive"]!
                    && ((int?)t["ParkingId"] == parkingId || (int?)t["ZoneId"] == zoneId)
                    && (DateTime)t["ValidFrom"]! <= start)
                .Select(t => new PricingTariff(
                    (string)t["Name"]!,
                    (DayType)t["DayType"]!,
                    new TimeRange((TimeOnly)t["TimeFrom"]!, (TimeOnly)t["TimeTo"]!),
                    (decimal)t["HourlyRate"]!,
                    t["ParkingId"] != null))
                .ToList();

            var context = new PricingContext((decimal)parking["BaseHourlyRate"]!, (decimal?)parking["DailyMaxPrice"], applicable);
            var expected = PriceCalculator.Calculate(context, start, (DateTime)r["EndTime"]!).BasePrice;
            var seeded = (decimal)r["BasePrice"]!;

            if (expected != seeded)
            {
                mismatches.Add($"#{r["Id"]}: seed {seeded}, calculator {expected}");
            }
        }

        Assert.True(mismatches.Count == 0, string.Join(Environment.NewLine, mismatches));
    }

    [Fact]
    public void SeededReservationTotals_AreBaseMinusDiscounts()
    {
        foreach (var r in Seed<Reservation>())
        {
            var total = (decimal)r["BasePrice"]! - (decimal)r["SubscriptionDiscount"]! - (decimal)r["PromoDiscount"]!;
            Assert.Equal(total > 0 ? total : 1m, (decimal)r["TotalPrice"]!);
        }
    }
}
