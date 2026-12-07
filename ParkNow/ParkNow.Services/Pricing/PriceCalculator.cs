using System.Globalization;
using ParkNow.Model.Enums;

namespace ParkNow.Services.Pricing;

/// <summary>
/// Prices a stay by cutting it into segments at tariff boundaries (time of day, weekday/weekend/holiday)
/// and charging each segment per minute at the hourly rate of the applicable tariff.
/// Rules:
/// - an event rate (reservation made for an event) overrides tariffs;
/// - a parking tariff overrides a zone tariff;
/// - without a matching tariff a holiday falls back to the weekend tariff, then to the parking's base rate;
/// - with a daily maximum each 24-hour block (and the remainder) costs at most that amount,
///   so 25 h = 1 daily maximum + 1 h by tariff and 48 h = 2 daily maximums.
/// The total is rounded to 2 decimals at the end. Discounts are applied later by the reservation quote.
/// </summary>
public static class PriceCalculator
{
    public const string BaseRateName = "Osnovna satnica";
    private static readonly CultureInfo Bosnian = CultureInfo.GetCultureInfo("bs-Latn-BA");

    public static PriceBreakdown Calculate(PricingContext context, DateTime startUtc, DateTime endUtc)
    {
        if (endUtc <= startUtc)
        {
            throw new ArgumentException("End must be after start.");
        }

        var result = new PriceBreakdown { TotalMinutes = (int)Math.Round((endUtc - startUtc).TotalMinutes) };
        var boundaries = context.Tariffs.SelectMany(t => t.Window.Boundaries()).Append(0).Distinct().Order().ToArray();

        decimal total = 0;
        var blockStart = startUtc;
        while (blockStart < endUtc)
        {
            var blockEnd = context.DailyMaxPrice.HasValue ? Min(blockStart.AddHours(24), endUtc) : endUtc;
            var blockSegments = Segment(context, boundaries, blockStart, blockEnd);
            var blockAmount = blockSegments.Sum(s => s.Amount);

            if (context.DailyMaxPrice.HasValue && blockAmount > context.DailyMaxPrice.Value)
            {
                blockAmount = context.DailyMaxPrice.Value;
                result.DailyCapsApplied++;
                result.Segments.Add(new PriceSegment
                {
                    TariffName = "Dnevni maksimum",
                    From = LocalTime.ToLocal(blockStart),
                    To = LocalTime.ToLocal(blockEnd),
                    Minutes = (int)Math.Round((blockEnd - blockStart).TotalMinutes),
                    HourlyRate = 0,
                    Amount = context.DailyMaxPrice.Value
                });
            }
            else
            {
                result.Segments.AddRange(blockSegments);
            }

            total += blockAmount;
            blockStart = blockEnd;
        }

        foreach (var segment in result.Segments)
        {
            segment.Amount = Round(segment.Amount);
        }

        result.BasePrice = Round(total);
        result.Summary = BuildSummary(result);
        return result;
    }

    private static List<PriceSegment> Segment(PricingContext context, int[] boundaries, DateTime startUtc, DateTime endUtc)
    {
        var segments = new List<PriceSegment>();
        var current = startUtc;

        while (current < endUtc)
        {
            var local = LocalTime.ToLocal(current);
            var next = Min(NextBoundaryUtc(local, boundaries), endUtc);
            if (next <= current)
            {
                next = Min(current.AddMinutes(1), endUtc);
            }

            var (name, rate) = ResolveRate(context, local);
            var minutes = (decimal)(next - current).TotalMinutes;
            var amount = minutes * rate / 60m;

            var last = segments.LastOrDefault();
            if (last != null && last.TariffName == name && last.HourlyRate == rate)
            {
                last.To = LocalTime.ToLocal(next);
                last.Minutes += (int)Math.Round(minutes);
                last.Amount += amount;
            }
            else
            {
                segments.Add(new PriceSegment
                {
                    TariffName = name,
                    From = local,
                    To = LocalTime.ToLocal(next),
                    Minutes = (int)Math.Round(minutes),
                    HourlyRate = rate,
                    Amount = amount
                });
            }

            current = next;
        }

        return segments;
    }

    private static (string Name, decimal Rate) ResolveRate(PricingContext context, DateTime local)
    {
        if (context.EventHourlyRate.HasValue)
        {
            return (context.EventName ?? "Događaj", context.EventHourlyRate.Value);
        }

        var dayType = Holidays.GetDayType(DateOnly.FromDateTime(local));
        var time = TimeOnly.FromDateTime(local);

        var tariff = Find(context, dayType, time)
            ?? (dayType == DayType.Holiday ? Find(context, DayType.Weekend, time) : null);

        return tariff == null ? (BaseRateName, context.BaseHourlyRate) : (tariff.Name, tariff.HourlyRate);
    }

    private static PricingTariff? Find(PricingContext context, DayType dayType, TimeOnly time) =>
        context.Tariffs
            .Where(t => t.DayType == dayType && t.Window.Contains(time))
            .OrderByDescending(t => t.IsParkingSpecific)
            .FirstOrDefault();

    private static DateTime NextBoundaryUtc(DateTime local, int[] boundaries)
    {
        // Boundaries are minutes from local midnight; the first one after the current minute wins.
        var minuteOfDay = local.Hour * 60 + local.Minute;
        var next = Array.Find(boundaries, b => b > minuteOfDay);
        var nextLocal = next > minuteOfDay ? local.Date.AddMinutes(next) : local.Date.AddDays(1);
        return LocalTime.ToUtc(nextLocal);
    }

    private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static string BuildSummary(PriceBreakdown breakdown)
    {
        var parts = breakdown.Segments
            .GroupBy(s => (s.TariffName, s.HourlyRate))
            .Select(g => g.Key.TariffName == "Dnevni maksimum"
                ? $"Dnevni maksimum × {g.Count()} ({g.First().Amount.ToString("N2", Bosnian)} KM)"
                : $"{g.Key.TariffName} {FormatDuration(g.Sum(s => s.Minutes))} × {g.Key.HourlyRate.ToString("N2", Bosnian)} KM");

        var summary = string.Join(", ", parts);
        return summary.Length <= 500 ? summary : summary[..497] + "...";
    }

    public static string FormatDuration(int minutes)
    {
        var hours = minutes / 60;
        var rest = minutes % 60;
        return hours == 0 ? $"{rest} min" : rest == 0 ? $"{hours} h" : $"{hours} h {rest} min";
    }
}
