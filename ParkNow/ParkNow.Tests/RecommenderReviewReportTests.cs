using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;
using ParkNow.Services.Recommender;
using ParkNow.Services.Reports;
using Xunit;

namespace ParkNow.Tests;

public class RecommenderReviewReportTests : IDisposable
{
    private const int Admin = 1;
    private const int Mobile = 2;
    private const int Amina = 3;
    private readonly ReservationTestHost _host = new();

    public void Dispose() => _host.Dispose();

    private ParkingRecommendationSearch SearchAt(int parkingId, int take = 10)
    {
        var parking = _host.Db.Parkings.AsNoTracking().First(p => p.Id == parkingId);
        var from = DateTime.UtcNow.Date.AddDays(2).AddHours(9);
        return new ParkingRecommendationSearch { Latitude = parking.Latitude, Longitude = parking.Longitude, From = from, To = from.AddHours(2), Take = take };
    }

    // ------------------------------------------------------------ recommender

    [Fact]
    public void Haversine_And_BayesianRating_MatchTheDocumentation()
    {
        // Sarajevo (Baščaršija) to Mostar (Stari most) is about 77 km in a straight line.
        Assert.InRange(Haversine.DistanceKm(43.8598, 18.4313, 43.3373, 17.8150), 74, 80);
        Assert.Equal(3.5, ParkingRecommendationService.BayesianRating(0, 0));
        Assert.Equal(4.25, ParkingRecommendationService.BayesianRating(25, 5), 3);
        Assert.Equal(1.0, RecommenderWeights.Proximity + RecommenderWeights.History + RecommenderWeights.Rating
            + RecommenderWeights.Popularity + RecommenderWeights.Availability, 6);
    }

    [Fact]
    public async Task Recommendations_AreScoredAndExplained()
    {
        _host.User.SignIn(Amina);
        var result = await _host.Recommender.RecommendAsync(SearchAt(2));

        Assert.NotEmpty(result);
        Assert.True(result.SequenceEqual(result.OrderByDescending(r => r.Score)));
        foreach (var item in result)
        {
            Assert.InRange(item.Score, 0, 1);
            Assert.True(item.FreeSpots > 0);
            Assert.True(item.EstimatedPrice > 0);
            Assert.Contains(item.Reasons, r => r.Signal == RecommenderSignals.Proximity);
            Assert.True(item.Reasons.SequenceEqual(item.Reasons.OrderByDescending(r => r.Contribution)));
            Assert.InRange(Math.Abs(item.Score - item.Reasons.Sum(r => r.Contribution)), 0, 0.001);
        }

        // The requested point is the parking itself, so it is the closest one.
        Assert.Equal(2, result.OrderBy(r => r.DistanceKm).First().ParkingId);
    }

    [Fact]
    public async Task Recommendations_SkipExcludedAndFullParkings()
    {
        _host.User.SignIn(Amina);
        var search = SearchAt(2);
        search.ExcludeParkingId = 2;
        Assert.DoesNotContain(await _host.Recommender.RecommendAsync(search), r => r.ParkingId == 2);

        var other = (await _host.Recommender.RecommendAsync(SearchAt(2))).First(r => r.ParkingId != 2).ParkingId;
        foreach (var spot in _host.Db.ParkingSpots.Where(s => s.ParkingId == other))
        {
            spot.IsActive = false;
        }

        _host.Db.SaveChanges();
        Assert.DoesNotContain(await _host.Recommender.RecommendAsync(SearchAt(2)), r => r.ParkingId == other);
    }

    [Fact]
    public async Task NewUser_GetsNoHistoryReason_AndLocationIsRequired()
    {
        _host.Db.Users.Add(new User { Id = 900, FirstName = "Novi", LastName = "Korisnik", Email = "novi@test.ba", Username = "novi", PasswordHash = "x", PasswordSalt = "x" });
        _host.Db.SaveChanges();
        _host.User.SignIn(900);

        var result = await _host.Recommender.RecommendAsync(SearchAt(2));
        Assert.NotEmpty(result);
        Assert.All(result, r => Assert.DoesNotContain(r.Reasons, x => x.Signal == RecommenderSignals.History));

        await Assert.ThrowsAsync<ClientException>(() => _host.Recommender.RecommendAsync(new ParkingRecommendationSearch()));
    }

    // ------------------------------------------------------------ reviews

    private int AddReservation(int userId, ReservationStatusCode status, DateTime end, out int parkingId)
    {
        var reviewed = _host.Db.Reviews.Where(r => r.UserId == userId).Select(r => r.ParkingId).ToList();
        var spot = _host.Db.ParkingSpots.First(s => !reviewed.Contains(s.ParkingId) && s.VehicleTypeId == 1);
        parkingId = spot.ParkingId;
        var reservation = new Reservation
        {
            Code = "PN-T" + Guid.NewGuid().ToString("N")[..5].ToUpperInvariant(),
            UserId = userId,
            ParkingSpotId = spot.Id,
            VehicleId = _host.Db.Vehicles.First(v => v.UserId == userId).Id,
            StatusId = _host.Db.ReservationStatuses.First(s => s.Code == status).Id,
            StartTime = end.AddHours(-2),
            EndTime = end,
            BasePrice = 4,
            TotalPrice = 4
        };
        _host.Db.Reservations.Add(reservation);
        _host.Db.SaveChanges();
        return reservation.Id;
    }

    [Fact]
    public async Task Review_OnePerParking_EditableFor48Hours()
    {
        var reservationId = AddReservation(Amina, ReservationStatusCode.Completed, DateTime.UtcNow.AddDays(-1), out var parkingId);
        _host.User.SignIn(Amina);

        var review = await _host.Reviews.InsertAsync(new ReviewInsertRequest { ReservationId = reservationId, Rating = 4, Comment = "  Dobro  " });
        Assert.Equal((parkingId, "Dobro", true), (review.ParkingId, review.Comment, review.CanEdit));
        await Assert.ThrowsAsync<ClientException>(() => _host.Reviews.InsertAsync(new ReviewInsertRequest { ReservationId = reservationId, Rating = 5 }));

        var updated = await _host.Reviews.UpdateAsync(review.Id, new ReviewUpdateRequest { Rating = 5 });
        Assert.Equal(5, updated.Rating);
        Assert.Null(updated.Comment);

        _host.User.SignIn(Mobile);
        await Assert.ThrowsAsync<NotFoundException>(() => _host.Reviews.UpdateAsync(review.Id, new ReviewUpdateRequest { Rating = 1 }));

        _host.Db.Reviews.Single(r => r.Id == review.Id).CreatedAt = DateTime.UtcNow.AddHours(-49);
        _host.Db.SaveChanges();
        _host.User.SignIn(Amina);
        await Assert.ThrowsAsync<ClientException>(() => _host.Reviews.UpdateAsync(review.Id, new ReviewUpdateRequest { Rating = 1 }));
        await Assert.ThrowsAsync<ClientException>(() => _host.Reviews.DeleteAsync(review.Id));

        _host.User.SignIn(Admin, admin: true);
        await _host.Reviews.DeleteAsync(review.Id);
        Assert.False(_host.Db.Reviews.Any(r => r.Id == review.Id));
    }

    [Fact]
    public async Task Review_NeedsCompletedReservationWithinWindow()
    {
        _host.User.SignIn(Amina);
        var pending = AddReservation(Amina, ReservationStatusCode.Pending, DateTime.UtcNow.AddDays(1), out _);
        await Assert.ThrowsAsync<ClientException>(() => _host.Reviews.InsertAsync(new ReviewInsertRequest { ReservationId = pending, Rating = 4 }));

        var old = AddReservation(Amina, ReservationStatusCode.Completed, DateTime.UtcNow.AddDays(-30), out _);
        await Assert.ThrowsAsync<ClientException>(() => _host.Reviews.InsertAsync(new ReviewInsertRequest { ReservationId = old, Rating = 4 }));

        var others = AddReservation(Mobile, ReservationStatusCode.Completed, DateTime.UtcNow.AddDays(-1), out _);
        await Assert.ThrowsAsync<NotFoundException>(() => _host.Reviews.InsertAsync(new ReviewInsertRequest { ReservationId = others, Rating = 4 }));

        var fresh = AddReservation(Amina, ReservationStatusCode.Completed, DateTime.UtcNow.AddDays(-1), out _);
        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => _host.Reviews.InsertAsync(new ReviewInsertRequest { ReservationId = fresh, Rating = 6 }));
        Assert.True((await _host.Reservations.GetByIdAsync(fresh)).CanReview);
    }

    // ------------------------------------------------------------ reports and dashboard

    [Fact]
    public async Task Reports_RenderPdfs_ForSeedPeriod()
    {
        var from = new DateOnly(2026, 6, 1);
        var to = new DateOnly(2026, 12, 31);
        var files = new[]
        {
            await _host.Reports.ReservationsByParkingAsync(new ReservationsByParkingReportFilter { From = from, To = to }),
            await _host.Reports.RevenueAsync(new RevenueReportFilter { From = from, To = to, GroupBy = RevenueGrouping.Zone }),
            await _host.Reports.OccupancyAsync(new OccupancyReportFilter { From = from, To = to, CityId = 1 }),
            await _host.Reports.RefundsAsync(new RefundsReportFilter { From = from, To = to, CancelledBy = CancelledBy.User })
        };

        foreach (var file in files)
        {
            Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(file.Content, 0, 4));
            Assert.EndsWith("2026-06-01_2026-12-31.pdf", file.FileName);
        }
    }

    [Fact]
    public async Task Reports_ValidatePeriod_AndFilters()
    {
        await Assert.ThrowsAsync<ClientException>(() => _host.Reports.RevenueAsync(new RevenueReportFilter { From = new DateOnly(2026, 6, 2), To = new DateOnly(2026, 6, 1) }));
        await Assert.ThrowsAsync<ClientException>(() => _host.Reports.RevenueAsync(new RevenueReportFilter { From = new DateOnly(2025, 1, 1), To = new DateOnly(2026, 6, 1) }));
        await Assert.ThrowsAsync<ClientException>(() => _host.Reports.OccupancyAsync(new OccupancyReportFilter { CityId = 9999 }));
        Assert.Equal(24, ReportService.DailyOpenHours(null, null));
        Assert.Equal(16, ReportService.DailyOpenHours(new TimeOnly(6, 0), new TimeOnly(22, 0)));
        Assert.Equal(8, ReportService.DailyOpenHours(new TimeOnly(22, 0), new TimeOnly(6, 0)));
    }

    [Fact]
    public async Task Dashboard_HasCardsLatestAndTrend()
    {
        var dashboard = await _host.Dashboard.GetAsync();
        Assert.Equal(DashboardService.LatestCount, dashboard.LatestReservations.Count);
        Assert.True(dashboard.LatestReservations.SequenceEqual(dashboard.LatestReservations.OrderByDescending(r => r.CreatedAt)));
        Assert.Equal(DashboardService.TrendDays, dashboard.ReservationsByDay.Count);
        Assert.True(dashboard.ActiveSpots > 0);
        Assert.True(dashboard.TopParkings.Count <= DashboardService.TopCount);
    }
}

public class UserStatsTests : IDisposable
{
    private readonly ReservationTestHost _host = new();

    public void Dispose() => _host.Dispose();

    [Fact]
    public async Task Stats_count_reservations_and_spending_of_the_signed_in_user_only()
    {
        const int mobile = 2;
        _host.User.SignIn(mobile);

        var stats = await _host.Users.GetMyStatsAsync();

        var db = _host.Db;
        var expectedCount = await db.Reservations.CountAsync(r => r.UserId == mobile);
        var paid = await db.Payments.Where(p => p.UserId == mobile && p.ReservationId != null && p.AmountReceived != null).SumAsync(p => p.AmountReceived!.Value);
        var refunded = await db.Refunds.Where(r => r.Reservation.UserId == mobile && r.Status == RefundStatus.Succeeded).SumAsync(r => r.Amount);

        Assert.Equal(expectedCount, stats.ReservationCount);
        Assert.True(stats.ReservationCount > 0);
        Assert.Equal(paid - refunded, stats.TotalSpent);
        Assert.NotNull(stats.FavoriteParkingName);
    }
}
