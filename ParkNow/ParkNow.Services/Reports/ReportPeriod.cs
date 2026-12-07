using ParkNow.Model.Exceptions;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Pricing;

namespace ParkNow.Services.Reports;

/// <summary>Local report dates turned into the UTC range used in queries: [FromUtc, ToUtc).</summary>
public sealed record ReportPeriod(DateOnly From, DateOnly To, DateTime FromUtc, DateTime ToUtc)
{
    public const int MaxDays = 366;

    public double Hours => (ToUtc - FromUtc).TotalHours;

    public string Label => $"{From:dd.MM.yyyy.} – {To:dd.MM.yyyy.}";

    public string FileSuffix => $"{From:yyyy-MM-dd}_{To:yyyy-MM-dd}";

    public static ReportPeriod Create(ReportPeriodFilter filter)
    {
        var today = DateOnly.FromDateTime(LocalTime.ToLocal(DateTime.UtcNow));
        var from = filter.From ?? new DateOnly(today.Year, today.Month, 1);
        var to = filter.To ?? from.AddMonths(1).AddDays(-1);

        if (to < from)
        {
            throw new ClientException("Datum do mora biti nakon datuma od.");
        }

        if (to.DayNumber - from.DayNumber + 1 > MaxDays)
        {
            throw new ClientException("Period izvještaja može biti najviše godinu dana.");
        }

        return new ReportPeriod(from, to,
            LocalTime.ToUtc(from.ToDateTime(TimeOnly.MinValue)),
            LocalTime.ToUtc(to.AddDays(1).ToDateTime(TimeOnly.MinValue)));
    }
}
