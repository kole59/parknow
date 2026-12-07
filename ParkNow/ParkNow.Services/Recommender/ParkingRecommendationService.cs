using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Availability;
using ParkNow.Services.Database;
using ParkNow.Services.Formatting;
using ParkNow.Services.Options;
using ParkNow.Services.Pricing;

namespace ParkNow.Services.Recommender;

/// <summary>
/// Weighted hybrid recommender: proximity and rating (content-based), the user's own history,
/// popularity and current availability. Every signal is normalized to 0–1, multiplied by its weight
/// from <see cref="RecommenderWeights"/>, and explained in Reasons. Each signal is one grouped query
/// over the candidates, never a query per parking. Documented in recommender-dokumentacija.md.
/// </summary>
public class ParkingRecommendationService : IParkingRecommendationService
{
    private static readonly ReservationStatusCode[] HistoryStatuses = { ReservationStatusCode.Confirmed, ReservationStatusCode.Completed };

    private readonly ParkNowDbContext _dbContext;
    private readonly IAvailabilityService _availability;
    private readonly IPricingService _pricing;
    private readonly IAuthenticatedUserAccessor _currentUser;
    private readonly RecommenderOptions _options;

    public ParkingRecommendationService(
        ParkNowDbContext dbContext,
        IAvailabilityService availability,
        IPricingService pricing,
        IAuthenticatedUserAccessor currentUser,
        IOptions<RecommenderOptions> options)
    {
        _dbContext = dbContext;
        _availability = availability;
        _pricing = pricing;
        _currentUser = currentUser;
        _options = options.Value;
    }

    public async Task<List<ParkingRecommendationResponse>> RecommendAsync(ParkingRecommendationSearch search, CancellationToken cancellationToken = default)
    {
        var (lat, lon) = ValidateLocation(search);
        var from = search.From ?? DateTime.UtcNow;
        var to = search.To ?? from.AddHours(2);
        _availability.ValidatePeriod(from, to);
        var take = Math.Clamp(search.Take ?? ParkingRecommendationSearch.DefaultTake, 1, ParkingRecommendationSearch.MaxTake);
        var radius = _options.RadiusKm;

        // 1. Candidates: rough bounding box in SQL, exact distance in memory over the small set.
        var box = Haversine.BoundingBox(lat, lon, radius);
        var inBox = await _dbContext.Parkings.AsNoTracking()
            .Where(p => p.IsActive && p.Id != search.ExcludeParkingId)
            .Where(p => p.Latitude >= box.MinLat && p.Latitude <= box.MaxLat && p.Longitude >= box.MinLon && p.Longitude <= box.MaxLon)
            .Select(p => new
            {
                p.Id, p.Name, p.Address, p.Latitude, p.Longitude,
                CityName = p.City.Name,
                ZoneName = p.Zone.Name,
                CoverImageId = p.Images.OrderByDescending(i => i.IsCover).ThenBy(i => i.Id).Select(i => (int?)i.Id).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        var nearby = inBox
            .Select(p => new { Parking = p, Distance = Haversine.DistanceKm(lat, lon, p.Latitude, p.Longitude) })
            .Where(x => x.Distance <= radius)
            .ToList();
        if (nearby.Count == 0)
        {
            return new List<ParkingRecommendationResponse>();
        }

        // 2. Only parkings with at least one free spot in the period.
        var free = await _availability.CountFreeSpotsAsync(nearby.Select(x => x.Parking.Id).ToList(), from, to, search.VehicleTypeId, cancellationToken);
        nearby = nearby.Where(x => free.GetValueOrDefault(x.Parking.Id) > 0).ToList();
        if (nearby.Count == 0)
        {
            return new List<ParkingRecommendationResponse>();
        }

        var ids = nearby.Select(x => x.Parking.Id).ToList();

        // 3. One grouped query per signal.
        var totalSpots = await _dbContext.ParkingSpots.AsNoTracking()
            .Where(s => ids.Contains(s.ParkingId) && s.IsActive)
            .CountByAsync(s => s.ParkingId, cancellationToken);

        var userId = _currentUser.GetUserId();
        var history = userId == null
            ? new Dictionary<int, int>()
            : await _dbContext.Reservations.AsNoTracking()
                .Where(r => r.UserId == userId && ids.Contains(r.ParkingSpot.ParkingId) && HistoryStatuses.Contains(r.Status.Code))
                .CountByAsync(r => r.ParkingSpot.ParkingId, cancellationToken);

        var ratings = await _dbContext.Reviews.AsNoTracking()
            .Where(r => ids.Contains(r.ParkingId))
            .GroupBy(r => r.ParkingId)
            .Select(g => new { ParkingId = g.Key, Sum = g.Sum(r => r.Rating), Count = g.Count() })
            .ToDictionaryAsync(x => x.ParkingId, cancellationToken);

        var since = DateTime.UtcNow.AddDays(-_options.PopularityDays);
        var popularity = await _dbContext.Reservations.AsNoTracking()
            .Where(r => ids.Contains(r.ParkingSpot.ParkingId) && r.CreatedAt >= since && HistoryStatuses.Contains(r.Status.Code))
            .CountByAsync(r => r.ParkingSpot.ParkingId, cancellationToken);

        var maxHistory = history.Values.DefaultIfEmpty(0).Max();
        var maxPopularity = popularity.Values.DefaultIfEmpty(0).Max();

        // 4. Score and explain.
        var scored = nearby.Select(x =>
        {
            var p = x.Parking;
            var visits = history.GetValueOrDefault(p.Id);
            var recent = popularity.GetValueOrDefault(p.Id);
            var freeSpots = free.GetValueOrDefault(p.Id);
            var spots = Math.Max(totalSpots.GetValueOrDefault(p.Id), freeSpots);
            ratings.TryGetValue(p.Id, out var rating);
            var reviewCount = rating?.Count ?? 0;

            var signals = new Signals(
                Proximity: Math.Clamp(1 - x.Distance / radius, 0, 1),
                History: maxHistory == 0 ? 0 : (double)visits / maxHistory,
                Rating: BayesianRating(rating?.Sum ?? 0, reviewCount) / 5.0,
                Popularity: maxPopularity == 0 ? 0 : (double)recent / maxPopularity,
                Availability: spots == 0 ? 0 : (double)freeSpots / spots);

            var reasons = Explain(signals, x.Distance, visits, rating?.Sum ?? 0, reviewCount, recent, freeSpots, spots);

            return new ParkingRecommendationResponse
            {
                ParkingId = p.Id,
                Name = p.Name,
                Address = p.Address,
                CityName = p.CityName,
                ZoneName = p.ZoneName,
                CoverImageId = p.CoverImageId,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                DistanceKm = Math.Round(x.Distance, 2),
                FreeSpots = freeSpots,
                TotalSpots = spots,
                AverageRating = reviewCount == 0 ? null : Math.Round((double)rating!.Sum / reviewCount, 2),
                ReviewCount = reviewCount,
                Score = Math.Round(reasons.Sum(r => r.Contribution), 4),
                Reasons = reasons.Where(r => r.Text.Length > 0).ToList()
            };
        })
        .OrderByDescending(r => r.Score)
        .ThenBy(r => r.DistanceKm)
        .Take(take)
        .ToList();

        var prices = await _pricing.CalculateManyAsync(scored.Select(r => r.ParkingId).ToList(), from, to, cancellationToken);
        foreach (var item in scored)
        {
            item.EstimatedPrice = prices.GetValueOrDefault(item.ParkingId);
        }

        return scored;
    }

    /// <summary>(C · m + Σ ratings) / (C + n): pulls parkings with few reviews towards the prior 3.5.</summary>
    public static double BayesianRating(int sum, int count)
        => (RecommenderWeights.PriorWeight * RecommenderWeights.PriorRating + sum) / (RecommenderWeights.PriorWeight + count);

    private static List<RecommendationReason> Explain(Signals s, double distanceKm, int visits, int ratingSum, int reviewCount, int recent, int freeSpots, int totalSpots)
    {
        var reasons = new List<RecommendationReason>
        {
            Reason(RecommenderSignals.Proximity, RecommenderWeights.Proximity * s.Proximity,
                distanceKm < 1 ? $"Udaljen {Math.Round(distanceKm * 1000 / 10) * 10:0} m od tražene lokacije" : $"Udaljen {BsFormat.Number(distanceKm, 1)} km od tražene lokacije"),
            // A zero signal gets no positive text, e.g. a new user has no "you parked here" reason.
            Reason(RecommenderSignals.History, RecommenderWeights.History * s.History,
                visits == 0 ? string.Empty : visits == 1 ? "Ovdje ste već parkirali jednom" : $"Ovdje ste parkirali {visits} puta"),
            Reason(RecommenderSignals.Rating, RecommenderWeights.Rating * s.Rating,
                reviewCount == 0
                    ? $"Još nema recenzija (računa se početna ocjena {BsFormat.Number(RecommenderWeights.PriorRating, 1)})"
                    : $"Prosječna ocjena {BsFormat.Number((double)ratingSum / reviewCount, 1)} ({BsFormat.Plural(reviewCount, "recenzija", "recenzije", "recenzija")})"),
            Reason(RecommenderSignals.Popularity, RecommenderWeights.Popularity * s.Popularity,
                recent == 0 ? string.Empty : $"Popularan: {BsFormat.Plural(recent, "rezervacija", "rezervacije", "rezervacija")} u zadnjih 30 dana"),
            Reason(RecommenderSignals.Availability, RecommenderWeights.Availability * s.Availability,
                $"Slobodno {freeSpots} od {totalSpots} mjesta")
        };

        return reasons.OrderByDescending(r => r.Contribution).ToList();
    }

    private static RecommendationReason Reason(string signal, double contribution, string text)
        => new() { Signal = signal, Contribution = Math.Round(contribution, 4), Text = text };

    private static (double Lat, double Lon) ValidateLocation(ParkingRecommendationSearch search)
    {
        if (search.Latitude == null || search.Longitude == null)
        {
            throw new ClientException("Lokacija je obavezna za preporuke.");
        }

        if (search.Latitude is < -90 or > 90 || search.Longitude is < -180 or > 180)
        {
            throw new ClientException("Lokacija nije ispravna.");
        }

        return (search.Latitude.Value, search.Longitude.Value);
    }

    private sealed record Signals(double Proximity, double History, double Rating, double Popularity, double Availability);
}
