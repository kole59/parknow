using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Responses;
using ParkNow.Services.Database;
using ParkNow.Services.Pricing;

namespace ParkNow.Services.Reports;

/// <summary>
/// Numbers for the desktop dashboard. Each card is one aggregate query; the desktop refreshes it
/// when the AdminDashboardChanged SignalR event arrives.
/// </summary>
public class DashboardService : IDashboardService
{
    public const int TopCount = 5;
    public const int LatestCount = 10;
    public const int TrendDays = 14;

    private static readonly ReservationStatusCode[] UsedStatuses = { ReservationStatusCode.Confirmed, ReservationStatusCode.Completed };
    private static readonly PaymentStatus[] PaidStatuses = { PaymentStatus.Succeeded, PaymentStatus.Refunded, PaymentStatus.PartiallyRefunded };

    private readonly ParkNowDbContext _dbContext;

    public DashboardService(ParkNowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardResponse> GetAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(LocalTime.ToLocal(now));
        var todayStart = LocalTime.ToUtc(today.ToDateTime(TimeOnly.MinValue));
        var tomorrowStart = LocalTime.ToUtc(today.AddDays(1).ToDateTime(TimeOnly.MinValue));
        var monthStart = LocalTime.ToUtc(new DateOnly(today.Year, today.Month, 1).ToDateTime(TimeOnly.MinValue));
        var trendStartDate = today.AddDays(-(TrendDays - 1));
        var trendStart = LocalTime.ToUtc(trendStartDate.ToDateTime(TimeOnly.MinValue));
        var since30 = now.AddDays(-30);

        var reservations = _dbContext.Reservations.AsNoTracking();
        var response = new DashboardResponse
        {
            ReservationsToday = await reservations.CountAsync(r => r.StartTime >= todayStart && r.StartTime < tomorrowStart
                && r.Status.Code != ReservationStatusCode.Cancelled, cancellationToken),
            ActiveNow = await reservations.CountAsync(r => r.Status.Code == ReservationStatusCode.Confirmed
                && r.StartTime <= now && r.EndTime > now, cancellationToken),
            PendingPayment = await reservations.CountAsync(r => r.Status.Code == ReservationStatusCode.Pending, cancellationToken),
            ActiveSpots = await _dbContext.ParkingSpots.CountAsync(s => s.IsActive && s.Parking.IsActive, cancellationToken)
        };

        var paid = await _dbContext.Payments.AsNoTracking()
            .Where(p => PaidStatuses.Contains(p.Status) && p.PaidAt >= monthStart)
            .SumAsync(p => p.AmountReceived ?? p.Amount, cancellationToken);
        var refunded = await _dbContext.Refunds.AsNoTracking()
            .Where(r => r.Status == RefundStatus.Succeeded && r.CreatedAt >= monthStart)
            .SumAsync(r => r.Amount, cancellationToken);
        response.RevenueThisMonth = paid - refunded;
        response.OccupancyNowPercent = response.ActiveSpots == 0 ? 0 : Math.Round(100.0 * response.ActiveNow / response.ActiveSpots, 1);

        response.TopParkings = await reservations
            .Where(r => r.CreatedAt >= since30 && UsedStatuses.Contains(r.Status.Code))
            .GroupBy(r => new { r.ParkingSpot.ParkingId, r.ParkingSpot.Parking.Name, City = r.ParkingSpot.Parking.City.Name })
            .Select(g => new DashboardTopParking { ParkingId = g.Key.ParkingId, Name = g.Key.Name, CityName = g.Key.City, Reservations = g.Count() })
            .OrderByDescending(p => p.Reservations).ThenBy(p => p.Name)
            .Take(TopCount)
            .ToListAsync(cancellationToken);

        var topIds = response.TopParkings.Select(p => p.ParkingId).ToList();
        var ratings = await _dbContext.Reviews.AsNoTracking()
            .Where(r => topIds.Contains(r.ParkingId))
            .GroupBy(r => r.ParkingId)
            .Select(g => new { ParkingId = g.Key, Average = g.Average(r => (double)r.Rating) })
            .ToDictionaryAsync(x => x.ParkingId, x => x.Average, cancellationToken);
        foreach (var parking in response.TopParkings)
        {
            parking.AverageRating = ratings.TryGetValue(parking.ParkingId, out var avg) ? Math.Round(avg, 2) : null;
        }

        response.LatestReservations = await reservations
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
            .Take(LatestCount)
            .Select(r => new DashboardReservation
            {
                Id = r.Id,
                Code = r.Code,
                UserFullName = r.User.FirstName + " " + r.User.LastName,
                ParkingName = r.ParkingSpot.Parking.Name,
                StartTime = r.StartTime,
                EndTime = r.EndTime,
                StatusCode = r.Status.Code,
                StatusName = r.Status.Name,
                StatusColorHex = r.Status.ColorHex,
                TotalPrice = r.TotalPrice,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);

        // Created per local day: a small projection grouped in memory, because days are in local time.
        var created = await reservations
            .Where(r => r.CreatedAt >= trendStart)
            .Select(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
        var perDay = created.GroupBy(c => DateOnly.FromDateTime(LocalTime.ToLocal(c))).ToDictionary(g => g.Key, g => g.Count());
        response.ReservationsByDay = Enumerable.Range(0, TrendDays)
            .Select(i => trendStartDate.AddDays(i))
            .Select(d => new DashboardDayCount { Date = d, Count = perDay.GetValueOrDefault(d) })
            .ToList();

        return response;
    }
}
