using ParkNow.Model.Enums;

namespace ParkNow.Services.Pricing;

/// <summary>
/// State public holidays of Bosnia and Herzegovina with fixed dates. On these days the Holiday tariff applies.
/// </summary>
public static class Holidays
{
    private static readonly HashSet<(int Month, int Day)> FixedDates = new()
    {
        (1, 1), (1, 2),   // Nova godina
        (3, 1),           // Dan nezavisnosti
        (5, 1), (5, 2),   // Praznik rada
        (11, 25)          // Dan državnosti
    };

    public static bool IsHoliday(DateOnly date) => FixedDates.Contains((date.Month, date.Day));

    public static DayType GetDayType(DateOnly date) =>
        IsHoliday(date) ? DayType.Holiday
        : date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? DayType.Weekend
        : DayType.Weekday;
}
