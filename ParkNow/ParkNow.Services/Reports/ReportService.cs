using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;
using ParkNow.Services.Formatting;
using ParkNow.Services.Pricing;
using QuestPDF.Fluent;

namespace ParkNow.Services.Reports;

/// <summary>
/// Builds the admin PDF reports. Filtering is always done in SQL (Where); the period is in local dates.
/// Grouping by local month and clipping stays to the period need local time, so those two reports
/// group a small projected result in memory instead of in SQL.
/// </summary>
public class ReportService : IReportService
{
    private static readonly PaymentStatus[] PaidStatuses = { PaymentStatus.Succeeded, PaymentStatus.Refunded, PaymentStatus.PartiallyRefunded };
    private static readonly ReservationStatusCode[] UsedStatuses = { ReservationStatusCode.Confirmed, ReservationStatusCode.Completed };

    private readonly ParkNowDbContext _dbContext;

    public ReportService(ParkNowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // ---------------------------------------------------------------- 1. Reservations by parking

    public async Task<ReportFile> ReservationsByParkingAsync(ReservationsByParkingReportFilter filter, CancellationToken cancellationToken = default)
    {
        var period = ReportPeriod.Create(filter);
        var query = _dbContext.Reservations.AsNoTracking()
            .Where(r => r.StartTime >= period.FromUtc && r.StartTime < period.ToUtc);
        if (filter.CityId.HasValue) query = query.Where(r => r.ParkingSpot.Parking.CityId == filter.CityId);
        if (filter.ZoneId.HasValue) query = query.Where(r => r.ParkingSpot.Parking.ZoneId == filter.ZoneId);
        if (filter.StatusId.HasValue) query = query.Where(r => r.StatusId == filter.StatusId);

        var groups = await query
            .GroupBy(r => new
            {
                r.ParkingSpot.ParkingId,
                Parking = r.ParkingSpot.Parking.Name,
                City = r.ParkingSpot.Parking.City.Name,
                Zone = r.ParkingSpot.Parking.Zone.Name,
                r.Status.Code
            })
            .Select(g => new { g.Key.ParkingId, g.Key.Parking, g.Key.City, g.Key.Zone, g.Key.Code, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var rows = groups
            .GroupBy(g => new { g.ParkingId, g.Parking, g.City, g.Zone })
            .Select(g => new ReservationsByParkingRow(g.Key.Parking, g.Key.City, g.Key.Zone,
                g.Where(x => x.Code == ReservationStatusCode.Pending).Sum(x => x.Count),
                g.Where(x => x.Code == ReservationStatusCode.Confirmed).Sum(x => x.Count),
                g.Where(x => x.Code == ReservationStatusCode.Completed).Sum(x => x.Count),
                g.Where(x => x.Code == ReservationStatusCode.Cancelled).Sum(x => x.Count)))
            .OrderByDescending(r => r.Total).ThenBy(r => r.Parking)
            .ToList();

        var filters = new List<string>();
        if (filter.CityId.HasValue) filters.Add("Grad: " + await NameAsync(_dbContext.Cities.Where(c => c.Id == filter.CityId).Select(c => c.Name), "grad", cancellationToken));
        if (filter.ZoneId.HasValue) filters.Add("Zona: " + await NameAsync(_dbContext.Zones.Where(z => z.Id == filter.ZoneId).Select(z => z.City.Name + " – " + z.Name), "zona", cancellationToken));
        if (filter.StatusId.HasValue) filters.Add("Status: " + await NameAsync(_dbContext.ReservationStatuses.Where(s => s.Id == filter.StatusId).Select(s => s.Name), "status", cancellationToken));

        var header = new ReportHeader("Broj rezervacija po parkingu", period, filters);
        var pdf = ReportLayout.Render(header, col =>
        {
            if (rows.Count == 0)
            {
                ReportLayout.Empty(col);
                return;
            }

            ReportLayout.Summary(col,
                ("Ukupno rezervacija", rows.Sum(r => r.Total).ToString()),
                ("Završene", rows.Sum(r => r.Completed).ToString()),
                ("Otkazane", rows.Sum(r => r.Cancelled).ToString()),
                ("Parkinga", rows.Count.ToString()));

            ReportLayout.SectionTitle(col, "Top 10 parkinga po broju rezervacija");
            ReportLayout.HorizontalBars(col, rows.Take(10).Select(r => (r.Parking, (double)r.Total, r.Total.ToString())).ToList(), ReportLayout.Primary);

            ReportLayout.SectionTitle(col, "Rezervacije po statusu");
            ReportLayout.Table(col,
                new[] { ("Parking", 3f, false), ("Grad", 1.6f, false), ("Zona", 1.4f, false), ("Na čekanju", 1.1f, true), ("Potvrđene", 1.1f, true), ("Završene", 1.1f, true), ("Otkazane", 1.1f, true), ("Ukupno", 1f, true) },
                rows.Select(r => new[] { r.Parking, r.City, r.Zone, r.Pending.ToString(), r.Confirmed.ToString(), r.Completed.ToString(), r.Cancelled.ToString(), r.Total.ToString() }),
                new[] { "Ukupno", "", "", rows.Sum(r => r.Pending).ToString(), rows.Sum(r => r.Confirmed).ToString(), rows.Sum(r => r.Completed).ToString(), rows.Sum(r => r.Cancelled).ToString(), rows.Sum(r => r.Total).ToString() });
        });

        return new ReportFile(pdf, $"rezervacije-po-parkingu-{period.FileSuffix}.pdf");
    }

    // ---------------------------------------------------------------- 2. Revenue

    public async Task<ReportFile> RevenueAsync(RevenueReportFilter filter, CancellationToken cancellationToken = default)
    {
        var period = ReportPeriod.Create(filter);
        var byZone = filter.GroupBy == RevenueGrouping.Zone;

        var payments = await _dbContext.Payments.AsNoTracking()
            .Where(p => PaidStatuses.Contains(p.Status) && p.PaidAt >= period.FromUtc && p.PaidAt < period.ToUtc)
            .Select(p => new
            {
                p.PaidAt,
                Amount = p.AmountReceived ?? p.Amount,
                IsSubscription = p.Purpose == PaymentPurpose.Subscription,
                Name = p.Reservation == null ? null
                    : byZone ? p.Reservation.ParkingSpot.Parking.City.Name + " – " + p.Reservation.ParkingSpot.Parking.Zone.Name
                    : p.Reservation.ParkingSpot.Parking.Name
            })
            .ToListAsync(cancellationToken);

        var refunds = await _dbContext.Refunds.AsNoTracking()
            .Where(r => r.Status == RefundStatus.Succeeded && r.CreatedAt >= period.FromUtc && r.CreatedAt < period.ToUtc)
            .Select(r => new
            {
                r.Amount,
                IsSubscription = r.Payment.Purpose == PaymentPurpose.Subscription,
                Name = byZone ? r.Reservation.ParkingSpot.Parking.City.Name + " – " + r.Reservation.ParkingSpot.Parking.Zone.Name
                    : r.Reservation.ParkingSpot.Parking.Name
            })
            .ToListAsync(cancellationToken);

        var names = payments.Where(p => !p.IsSubscription && p.Name != null).Select(p => p.Name!)
            .Concat(refunds.Where(r => !r.IsSubscription).Select(r => r.Name))
            .Distinct();
        var rows = names
            .Select(name => new RevenueRow(name,
                payments.Where(p => !p.IsSubscription && p.Name == name).Sum(p => p.Amount),
                refunds.Where(r => !r.IsSubscription && r.Name == name).Sum(r => r.Amount)))
            .OrderByDescending(r => r.Net).ThenBy(r => r.Name)
            .ToList();
        var subscriptions = new RevenueRow("Pretplate",
            payments.Where(p => p.IsSubscription).Sum(p => p.Amount),
            refunds.Where(r => r.IsSubscription).Sum(r => r.Amount));

        var months = new List<MonthValue>();
        for (var month = new DateOnly(period.From.Year, period.From.Month, 1); month <= period.To; month = month.AddMonths(1))
        {
            var m = month;
            months.Add(new MonthValue($"{m:MM}/{m:yy}", payments
                .Where(p => p.PaidAt.HasValue && LocalTime.ToLocal(p.PaidAt.Value) is var local && local.Year == m.Year && local.Month == m.Month)
                .Sum(p => p.Amount)));
        }

        var data = new RevenueReportData(rows, subscriptions, months);
        var header = new ReportHeader("Prihodi", period, new[] { "Grupisanje: " + (byZone ? "po zoni" : "po parkingu") });
        var received = rows.Sum(r => r.Received) + subscriptions.Received;
        var refunded = rows.Sum(r => r.Refunded) + subscriptions.Refunded;

        var pdf = ReportLayout.Render(header, col =>
        {
            if (received == 0 && refunded == 0)
            {
                ReportLayout.Empty(col);
                return;
            }

            ReportLayout.Summary(col,
                ("Naplaćeno", ReportLayout.Money(received)),
                ("Vraćeno (refund)", ReportLayout.Money(refunded)),
                ("Neto prihod", ReportLayout.Money(received - refunded)));

            ReportLayout.SectionTitle(col, "Naplaćeno po mjesecima");
            ReportLayout.Columns(col, data.ByMonth.Select(m => (m.Label, (double)m.Value, BsFormat.Number(m.Value, 2))).ToList(), ReportLayout.Accent);

            ReportLayout.SectionTitle(col, byZone ? "Prihod po zoni" : "Prihod po parkingu");
            var tableRows = data.Rows.ToList();
            if (subscriptions.Received != 0 || subscriptions.Refunded != 0)
            {
                tableRows.Add(subscriptions);
            }

            ReportLayout.Table(col,
                new[] { (byZone ? "Zona" : "Parking", 4f, false), ("Naplaćeno", 1.5f, true), ("Vraćeno", 1.5f, true), ("Neto", 1.5f, true) },
                tableRows.Select(r => new[] { r.Name, ReportLayout.Money(r.Received), ReportLayout.Money(r.Refunded), ReportLayout.Money(r.Net) }),
                new[] { "Ukupno", ReportLayout.Money(received), ReportLayout.Money(refunded), ReportLayout.Money(received - refunded) });
        });

        return new ReportFile(pdf, $"prihodi-{period.FileSuffix}.pdf");
    }

    // ---------------------------------------------------------------- 3. Occupancy

    public async Task<ReportFile> OccupancyAsync(OccupancyReportFilter filter, CancellationToken cancellationToken = default)
    {
        var period = ReportPeriod.Create(filter);

        var parkingQuery = _dbContext.Parkings.AsNoTracking().Where(p => p.IsActive);
        if (filter.CityId.HasValue) parkingQuery = parkingQuery.Where(p => p.CityId == filter.CityId);
        if (filter.ParkingId.HasValue) parkingQuery = parkingQuery.Where(p => p.Id == filter.ParkingId);
        var parkings = await parkingQuery
            .Select(p => new { p.Id, p.Name, City = p.City.Name, p.OpenFrom, p.OpenTo, Spots = p.Spots.Count(s => s.IsActive) })
            .ToListAsync(cancellationToken);
        var ids = parkings.Select(p => p.Id).ToList();

        var stays = await _dbContext.Reservations.AsNoTracking()
            .Where(r => ids.Contains(r.ParkingSpot.ParkingId) && UsedStatuses.Contains(r.Status.Code))
            .Where(r => r.StartTime < period.ToUtc && r.EndTime > period.FromUtc)
            .Select(r => new { r.ParkingSpot.ParkingId, r.StartTime, r.EndTime })
            .ToListAsync(cancellationToken);

        // Reserved hours inside the period; available hours = active spots × opening hours of every day in the period.
        var reserved = stays
            .GroupBy(s => s.ParkingId)
            .ToDictionary(g => g.Key, g => g.Sum(s =>
                ((s.EndTime < period.ToUtc ? s.EndTime : period.ToUtc) - (s.StartTime > period.FromUtc ? s.StartTime : period.FromUtc)).TotalHours));
        var days = period.To.DayNumber - period.From.DayNumber + 1;

        var rows = parkings
            .Select(p => new OccupancyRow(p.Name, p.City, p.Spots,
                p.Spots * days * DailyOpenHours(p.OpenFrom, p.OpenTo),
                reserved.GetValueOrDefault(p.Id)))
            .OrderByDescending(r => r.Percent).ThenBy(r => r.Parking)
            .ToList();

        var filters = new List<string>();
        if (filter.CityId.HasValue) filters.Add("Grad: " + await NameAsync(_dbContext.Cities.Where(c => c.Id == filter.CityId).Select(c => c.Name), "grad", cancellationToken));
        if (filter.ParkingId.HasValue) filters.Add("Parking: " + await NameAsync(_dbContext.Parkings.Where(p => p.Id == filter.ParkingId).Select(p => p.Name), "parking", cancellationToken));

        var header = new ReportHeader("Iskorištenost kapaciteta", period, filters);
        var totalAvailable = rows.Sum(r => r.AvailableHours);
        var totalReserved = rows.Sum(r => r.ReservedHours);
        var pdf = ReportLayout.Render(header, col =>
        {
            if (rows.Count == 0)
            {
                ReportLayout.Empty(col);
                return;
            }

            ReportLayout.Summary(col,
                ("Prosječna iskorištenost", BsFormat.Percent(totalAvailable <= 0 ? 0 : totalReserved / totalAvailable * 100, 2)),
                ("Rezervisani sati", ReportLayout.Hours(totalReserved)),
                ("Dostupni sati", ReportLayout.Hours(totalAvailable)));

            ReportLayout.SectionTitle(col, "Iskorištenost po parkingu (%)");
            ReportLayout.HorizontalBars(col, rows.Take(15).Select(r => (r.Parking, r.Percent, BsFormat.Percent(r.Percent, 2))).ToList(), ReportLayout.Primary);

            ReportLayout.Table(col,
                new[] { ("Parking", 3f, false), ("Grad", 1.6f, false), ("Mjesta", 0.9f, true), ("Dostupno", 1.4f, true), ("Rezervisano", 1.4f, true), ("Iskorištenost", 1.3f, true) },
                rows.Select(r => new[] { r.Parking, r.City, r.Spots.ToString(), ReportLayout.Hours(r.AvailableHours), ReportLayout.Hours(r.ReservedHours), BsFormat.Percent(r.Percent, 2) }),
                new[] { "Ukupno", "", rows.Sum(r => r.Spots).ToString(), ReportLayout.Hours(totalAvailable), ReportLayout.Hours(totalReserved),
                    BsFormat.Percent(totalAvailable <= 0 ? 0 : totalReserved / totalAvailable * 100, 2) });
        });

        return new ReportFile(pdf, $"iskoristenost-{period.FileSuffix}.pdf");
    }

    /// <summary>Hours a parking is open per day; no hours set means open all day. OpenTo before OpenFrom runs past midnight.</summary>
    public static double DailyOpenHours(TimeOnly? openFrom, TimeOnly? openTo)
    {
        if (openFrom == null || openTo == null || openFrom == openTo)
        {
            return 24;
        }

        var hours = (openTo.Value - openFrom.Value).TotalHours;
        return hours > 0 ? hours : hours + 24;
    }

    // ---------------------------------------------------------------- 4. Refunds

    public async Task<ReportFile> RefundsAsync(RefundsReportFilter filter, CancellationToken cancellationToken = default)
    {
        var period = ReportPeriod.Create(filter);
        var query = _dbContext.Refunds.AsNoTracking()
            .Where(r => r.CreatedAt >= period.FromUtc && r.CreatedAt < period.ToUtc);
        if (filter.CancelledBy == CancelledBy.User) query = query.Where(r => r.RequestedByUserId == r.Reservation.UserId);
        if (filter.CancelledBy == CancelledBy.Admin) query = query.Where(r => r.RequestedByUserId != r.Reservation.UserId);

        var refunds = await query
            .OrderBy(r => r.CreatedAt)
            .Select(r => new
            {
                r.CreatedAt,
                r.Reservation.Code,
                User = r.Reservation.User.FirstName + " " + r.Reservation.User.LastName,
                Parking = r.Reservation.ParkingSpot.Parking.Name,
                r.Amount,
                r.Percent,
                ByOwner = r.RequestedByUserId == r.Reservation.UserId,
                r.Status,
                r.Reason
            })
            .ToListAsync(cancellationToken);

        var rows = refunds.Select(r => new RefundRow(LocalTime.ToLocal(r.CreatedAt), r.Code, r.User, r.Parking, r.Amount, r.Percent,
                r.ByOwner ? "Korisnik" : "Administrator", StatusName(r.Status), r.Reason, r.Status == RefundStatus.Succeeded))
            .ToList();

        var filters = filter.CancelledBy == null ? Array.Empty<string>()
            : new[] { "Otkazao: " + (filter.CancelledBy == CancelledBy.User ? "korisnik" : "administrator") };
        var header = new ReportHeader("Refundacije", period, filters);
        var succeeded = rows.Where(r => r.Succeeded).ToList();

        var pdf = ReportLayout.Render(header, col =>
        {
            if (rows.Count == 0)
            {
                ReportLayout.Empty(col);
                return;
            }

            ReportLayout.Summary(col,
                ("Ukupno vraćeno", ReportLayout.Money(succeeded.Sum(r => r.Amount))),
                ("Broj povrata", succeeded.Count.ToString()),
                ("Otkazao korisnik", rows.Count(r => r.CancelledBy == "Korisnik").ToString()),
                ("Otkazao administrator", rows.Count(r => r.CancelledBy == "Administrator").ToString()));

            ReportLayout.Table(col,
                new[] { ("Datum", 1.5f, false), ("Rezervacija", 1.4f, false), ("Korisnik", 1.8f, false), ("Parking", 2f, false), ("Iznos", 1.2f, true), ("%", 0.6f, true), ("Otkazao", 1.4f, false), ("Status", 1.1f, false), ("Razlog", 2.6f, false) },
                rows.Select(r => new[] { r.CreatedAt.ToString("dd.MM.yyyy. HH:mm"), r.ReservationCode, r.User, r.Parking, ReportLayout.Money(r.Amount), r.Percent.ToString(), r.CancelledBy, r.Status, r.Reason }),
                new[] { "Ukupno (uspješni)", "", "", "", ReportLayout.Money(succeeded.Sum(r => r.Amount)), "", "", "", "" });
        }, landscape: true);

        return new ReportFile(pdf, $"refundacije-{period.FileSuffix}.pdf");
    }

    private static string StatusName(RefundStatus status) => status switch
    {
        RefundStatus.Succeeded => "Uspješan",
        RefundStatus.Pending => "U obradi",
        _ => "Neuspješan"
    };

    private static async Task<string> NameAsync(IQueryable<string> query, string what, CancellationToken cancellationToken)
        => await query.FirstOrDefaultAsync(cancellationToken) ?? throw new ClientException($"Odabrani {what} ne postoji.");
}
