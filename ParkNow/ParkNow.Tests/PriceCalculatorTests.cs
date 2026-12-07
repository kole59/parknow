using ParkNow.Model.Enums;
using ParkNow.Services.Pricing;

namespace ParkNow.Tests;

/// <summary>
/// Tariffs mirror seeded Sarajevo zone A: base 2,00 KM, daily maximum 20,00 KM.
/// All times in the tests are Bosnian local time.
/// </summary>
public class PriceCalculatorTests
{
    private static readonly List<PricingTariff> ZoneA = new()
    {
        new("Jutarnja", DayType.Weekday, new(new TimeOnly(6, 0), new TimeOnly(10, 0)), 1.60m, false),
        new("Dnevna", DayType.Weekday, new(new TimeOnly(10, 0), new TimeOnly(20, 0)), 2.00m, false),
        new("Noćna", DayType.Weekday, new(new TimeOnly(20, 0), new TimeOnly(6, 0)), 1.00m, false),
        new("Vikend", DayType.Weekend, new(new TimeOnly(0, 0), new TimeOnly(0, 0)), 1.40m, false),
        new("Praznik", DayType.Holiday, new(new TimeOnly(0, 0), new TimeOnly(0, 0)), 1.00m, false),
    };

    private static PriceBreakdown Price(DateTime localStart, DateTime localEnd, PricingContext? context = null) =>
        PriceCalculator.Calculate(
            context ?? new PricingContext(2.00m, 20.00m, ZoneA),
            LocalTime.ToUtc(localStart),
            LocalTime.ToUtc(localEnd));

    [Fact]
    public void SingleTariff_TwoHours()
    {
        var result = Price(new DateTime(2027, 1, 12, 11, 0, 0), new DateTime(2027, 1, 12, 13, 0, 0));

        Assert.Equal(4.00m, result.BasePrice);
        Assert.Equal("Dnevna 2 h × 2,00 KM", result.Summary);
    }

    [Fact]
    public void HalfHour_IsChargedPerMinute()
    {
        var result = Price(new DateTime(2027, 1, 12, 11, 0, 0), new DateTime(2027, 1, 12, 11, 30, 0));

        Assert.Equal(1.00m, result.BasePrice);
        Assert.Equal("Dnevna 30 min × 2,00 KM", result.Summary);
    }

    [Fact]
    public void CrossesTariffBoundary()
    {
        var result = Price(new DateTime(2027, 1, 12, 19, 0, 0), new DateTime(2027, 1, 12, 21, 0, 0));

        Assert.Equal(3.00m, result.BasePrice);
        Assert.Equal(2, result.Segments.Count);
    }

    [Fact]
    public void CrossesMidnight_FromWeekdayIntoWeekend()
    {
        // Friday 23:00 -> Saturday 01:00: one hour night tariff, one hour weekend tariff.
        var result = Price(new DateTime(2027, 1, 15, 23, 0, 0), new DateTime(2027, 1, 16, 1, 0, 0));

        Assert.Equal(2.40m, result.BasePrice);
        Assert.Equal(new[] { "Noćna", "Vikend" }, result.Segments.Select(s => s.TariffName));
    }

    [Fact]
    public void TwentyFiveHours_IsOneDailyMaximumPlusOneHour()
    {
        var result = Price(new DateTime(2027, 1, 12, 8, 0, 0), new DateTime(2027, 1, 13, 9, 0, 0));

        Assert.Equal(21.60m, result.BasePrice);
        Assert.Equal(1, result.DailyCapsApplied);
    }

    [Fact]
    public void FortyEightHours_IsTwoDailyMaximums()
    {
        var result = Price(new DateTime(2027, 1, 12, 8, 0, 0), new DateTime(2027, 1, 14, 8, 0, 0));

        Assert.Equal(40.00m, result.BasePrice);
        Assert.Equal(2, result.DailyCapsApplied);
    }

    [Fact]
    public void Holiday_UsesHolidayTariff()
    {
        // 1 January 2027 is a Friday, but a holiday.
        var result = Price(new DateTime(2027, 1, 1, 10, 0, 0), new DateTime(2027, 1, 1, 12, 0, 0));

        Assert.Equal(2.00m, result.BasePrice);
        Assert.Equal("Praznik", result.Segments.Single().TariffName);
    }

    [Fact]
    public void Holiday_WithoutHolidayTariff_FallsBackToWeekend()
    {
        var tariffs = ZoneA.Where(t => t.DayType != DayType.Holiday).ToList();
        var result = Price(new DateTime(2027, 1, 1, 10, 0, 0), new DateTime(2027, 1, 1, 12, 0, 0), new PricingContext(2.00m, null, tariffs));

        Assert.Equal(2.80m, result.BasePrice);
    }

    [Fact]
    public void ParkingTariff_OverridesZoneTariff()
    {
        var tariffs = ZoneA.Append(new PricingTariff("BBI večernja", DayType.Weekday, new(new TimeOnly(18, 0), new TimeOnly(23, 0)), 2.50m, true)).ToList();
        var result = Price(new DateTime(2027, 1, 12, 17, 0, 0), new DateTime(2027, 1, 12, 19, 0, 0), new PricingContext(3.00m, null, tariffs));

        Assert.Equal(4.50m, result.BasePrice);
        Assert.Equal(new[] { "Dnevna", "BBI večernja" }, result.Segments.Select(s => s.TariffName));
    }

    [Fact]
    public void EventRate_OverridesTariffs()
    {
        var context = new PricingContext(2.00m, 20.00m, ZoneA, 4.00m, "Koncert u Skenderiji");
        var result = Price(new DateTime(2027, 2, 13, 18, 0, 0), new DateTime(2027, 2, 13, 20, 0, 0), context);

        Assert.Equal(8.00m, result.BasePrice);
        Assert.Equal("Koncert u Skenderiji 2 h × 4,00 KM", result.Summary);
    }

    [Fact]
    public void NoTariffs_UsesBaseRate()
    {
        var result = Price(new DateTime(2027, 1, 12, 11, 0, 0), new DateTime(2027, 1, 12, 14, 0, 0), new PricingContext(1.50m, null, new List<PricingTariff>()));

        Assert.Equal(4.50m, result.BasePrice);
        Assert.Equal(PriceCalculator.BaseRateName, result.Segments.Single().TariffName);
    }

    [Fact]
    public void DaylightSavingStart_ChargesRealElapsedTime()
    {
        // 28 March 2027: clocks jump from 02:00 to 03:00, so 01:00-04:00 local is 2 real hours.
        var result = Price(new DateTime(2027, 3, 28, 1, 0, 0), new DateTime(2027, 3, 28, 4, 0, 0));

        Assert.Equal(120, result.TotalMinutes);
        Assert.Equal(2.80m, result.BasePrice);
    }

    [Fact]
    public void EndBeforeStart_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Price(new DateTime(2027, 1, 12, 12, 0, 0), new DateTime(2027, 1, 12, 11, 0, 0)));
    }

    [Theory]
    [InlineData("06:00", "10:00", "09:00", true)]
    [InlineData("06:00", "10:00", "10:00", false)]
    [InlineData("20:00", "06:00", "23:30", true)]
    [InlineData("20:00", "06:00", "05:59", true)]
    [InlineData("20:00", "06:00", "12:00", false)]
    [InlineData("00:00", "00:00", "13:00", true)]
    public void TimeRange_Contains(string from, string to, string time, bool expected)
    {
        var range = new TimeRange(TimeOnly.Parse(from), TimeOnly.Parse(to));
        Assert.Equal(expected, range.Contains(TimeOnly.Parse(time)));
    }

    [Theory]
    [InlineData("06:00", "10:00", "09:00", "12:00", true)]
    [InlineData("06:00", "10:00", "10:00", "12:00", false)]
    [InlineData("20:00", "06:00", "05:00", "07:00", true)]
    [InlineData("20:00", "06:00", "06:00", "20:00", false)]
    [InlineData("00:00", "00:00", "13:00", "14:00", true)]
    public void TimeRange_Overlaps(string aFrom, string aTo, string bFrom, string bTo, bool expected)
    {
        var a = new TimeRange(TimeOnly.Parse(aFrom), TimeOnly.Parse(aTo));
        var b = new TimeRange(TimeOnly.Parse(bFrom), TimeOnly.Parse(bTo));
        Assert.Equal(expected, a.Overlaps(b));
    }
}
