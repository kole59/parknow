using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Availability;
using ParkNow.Services.Database;
using ParkNow.Services.Pricing;

namespace ParkNow.Services;

public class ParkingService : BaseCRUDService<Parking, ParkingResponse, ParkingSearch, ParkingUpsertRequest, ParkingUpsertRequest>, IParkingService
{
    private readonly IAuthenticatedUserAccessor _currentUser;
    private readonly IAvailabilityService _availability;
    private readonly IPricingService _pricing;
    private ParkingSearch? _search;

    public ParkingService(
        ParkNowDbContext dbContext,
        IMapper mapper,
        IValidator<ParkingUpsertRequest> validator,
        IAuthenticatedUserAccessor currentUser,
        IAvailabilityService availability,
        IPricingService pricing)
        : base(dbContext, mapper, validator, validator)
    {
        _currentUser = currentUser;
        _availability = availability;
        _pricing = pricing;
    }

    protected override string EntityDisplayName => "Parking";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "Name", "BaseHourlyRate", "CreatedAt", "CityId" };

    protected override string DefaultSort => "Name asc";

    protected override IQueryable<Parking> IncludeRelatedEntities(IQueryable<Parking> query, ParkingSearch search) =>
        query.Include(p => p.City).Include(p => p.Zone);

    protected override IQueryable<Parking> IncludeDetails(IQueryable<Parking> query)
    {
        query = query.Include(p => p.City).Include(p => p.Zone);
        return _currentUser.IsInRole(Roles.Admin) ? query : query.Where(p => p.IsActive);
    }

    public override Task<PageResult<ParkingResponse>> GetAllAsync(ParkingSearch? search = null, CancellationToken cancellationToken = default)
    {
        search ??= new ParkingSearch();
        if (search.From.HasValue != search.To.HasValue)
        {
            throw new ClientException("Za provjeru slobodnih mjesta unesite i početak i kraj termina.");
        }

        if (search.From.HasValue)
        {
            search.From = DateTime.SpecifyKind(search.From.Value, DateTimeKind.Utc);
            search.To = DateTime.SpecifyKind(search.To!.Value, DateTimeKind.Utc);
            _availability.ValidatePeriod(search.From.Value, search.To.Value);
        }

        _search = search;
        return base.GetAllAsync(search, cancellationToken);
    }

    protected override IQueryable<Parking> ApplyFilters(IQueryable<Parking> query, ParkingSearch search)
    {
        if (!_currentUser.IsInRole(Roles.Admin))
        {
            query = query.Where(p => p.IsActive);
        }
        else if (search.IsActive.HasValue)
        {
            query = query.Where(p => p.IsActive == search.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(search.FTS))
        {
            var term = search.FTS.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Address.Contains(term));
        }

        if (search.CityId.HasValue)
        {
            query = query.Where(p => p.CityId == search.CityId);
        }

        if (search.ZoneId.HasValue)
        {
            query = query.Where(p => p.ZoneId == search.ZoneId);
        }

        if (search.MinLatitude.HasValue) query = query.Where(p => p.Latitude >= search.MinLatitude);
        if (search.MaxLatitude.HasValue) query = query.Where(p => p.Latitude <= search.MaxLatitude);
        if (search.MinLongitude.HasValue) query = query.Where(p => p.Longitude >= search.MinLongitude);
        if (search.MaxLongitude.HasValue) query = query.Where(p => p.Longitude <= search.MaxLongitude);

        if (search.OnlyFavorites == true)
        {
            var userId = _currentUser.GetRequiredUserId();
            query = query.Where(p => _dbContext.Favorites.Any(f => f.ParkingId == p.Id && f.UserId == userId));
        }

        if (search.OnlyAvailable == true && search.From.HasValue && search.To.HasValue)
        {
            var from = search.From.Value;
            var to = search.To.Value;
            var now = DateTime.UtcNow;
            var vehicleTypeId = search.VehicleTypeId;
            query = query.Where(p => p.Spots.Any(s =>
                s.IsActive &&
                (vehicleTypeId == null || s.VehicleTypeId == vehicleTypeId) &&
                !s.Reservations.Any(r =>
                    r.StartTime < to && r.EndTime > from &&
                    (r.Status.Code == ReservationStatusCode.Confirmed ||
                     (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now)))));
        }

        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<ParkingResponse> items, CancellationToken cancellationToken)
    {
        if (items.Count == 0)
        {
            return;
        }

        var ids = items.Select(i => i.Id).ToList();

        var spots = await _dbContext.ParkingSpots.Where(s => ids.Contains(s.ParkingId) && s.IsActive)
            .CountByAsync(s => s.ParkingId, cancellationToken);

        var ratings = await _dbContext.Reviews.Where(r => ids.Contains(r.ParkingId))
            .GroupBy(r => r.ParkingId)
            .Select(g => new { ParkingId = g.Key, Average = g.Average(r => (double)r.Rating), Count = g.Count() })
            .ToDictionaryAsync(x => x.ParkingId, cancellationToken);

        var images = await _dbContext.ParkingImages.Where(i => ids.Contains(i.ParkingId))
            .OrderByDescending(i => i.IsCover).ThenBy(i => i.Id)
            .Select(i => new { i.Id, i.ParkingId, i.IsCover })
            .ToListAsync(cancellationToken);

        var userId = _currentUser.GetUserId();
        var favorites = userId == null
            ? new List<int>()
            : await _dbContext.Favorites.Where(f => f.UserId == userId && ids.Contains(f.ParkingId))
                .Select(f => f.ParkingId).ToListAsync(cancellationToken);

        Dictionary<int, int>? available = null;
        if (_search?.From != null && _search.To != null)
        {
            available = await _availability.CountFreeSpotsAsync(ids, _search.From.Value, _search.To.Value, _search.VehicleTypeId, cancellationToken);
        }

        var reservations = await _dbContext.Reservations.Where(r => ids.Contains(r.ParkingSpot.ParkingId))
            .CountByAsync(r => r.ParkingSpot.ParkingId, cancellationToken);
        var events = await _dbContext.Events.Where(e => ids.Contains(e.ParkingId))
            .CountByAsync(e => e.ParkingId, cancellationToken);
        var subscriptions = await _dbContext.Subscriptions.Where(s => s.ParkingId != null && ids.Contains(s.ParkingId.Value))
            .CountByAsync(s => s.ParkingId!.Value, cancellationToken);

        foreach (var item in items)
        {
            item.TotalSpots = spots.Count(item.Id);
            if (ratings.TryGetValue(item.Id, out var rating))
            {
                item.AverageRating = Math.Round(rating.Average, 2);
                item.ReviewCount = rating.Count;
            }

            var own = images.Where(i => i.ParkingId == item.Id).ToList();
            item.ImageIds = own.Select(i => i.Id).ToList();
            item.CoverImageId = own.FirstOrDefault()?.Id;
            item.IsFavorite = favorites.Contains(item.Id);
            item.AvailableSpots = available?.GetValueOrDefault(item.Id);
        }

        DeleteGuard.Apply(items, p =>
            reservations.Count(p.Id) > 0
                ? $"Parking se ne može obrisati jer je vezan za {DeleteGuard.Plural(reservations.Count(p.Id), "rezervaciju", "rezervacije", "rezervacija")}. Umjesto toga ga deaktivirajte."
            : events.Count(p.Id) > 0 ? "Parking se ne može obrisati jer ima događaje."
            : subscriptions.Count(p.Id) > 0 ? "Parking se ne može obrisati jer postoje pretplate za njega."
            : null);
    }

    protected override Task BeforeInsertAsync(ParkingUpsertRequest request, Parking entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    protected override async Task BeforeUpdateAsync(ParkingUpsertRequest request, Parking entity, CancellationToken cancellationToken)
    {
        await NormalizeAndCheckAsync(entity, cancellationToken);

        var wasActive = _dbContext.Entry(entity).Property(p => p.IsActive).OriginalValue;
        if (wasActive && !entity.IsActive)
        {
            var upcoming = await CountUpcomingReservationsAsync(entity.Id, cancellationToken);
            if (upcoming > 0)
            {
                throw new ClientException(
                    $"Parking se ne može deaktivirati jer ima {DeleteGuard.Plural(upcoming, "aktivnu rezervaciju", "aktivne rezervacije", "aktivnih rezervacija")} u budućnosti.");
            }
        }
    }

    protected override async Task BeforeDeleteAsync(Parking entity, CancellationToken cancellationToken)
    {
        var response = new ParkingResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }

        // Spots and parking tariffs belong to the parking; images and favourites are removed by cascade.
        await _dbContext.ParkingSpots.Where(s => s.ParkingId == entity.Id).ExecuteDeleteAsync(cancellationToken);
        await _dbContext.Tariffs.Where(t => t.ParkingId == entity.Id).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<AvailableSpotsResponse> GetAvailableSpotsAsync(
        int parkingId, DateTime fromUtc, DateTime toUtc, int? vehicleTypeId, CancellationToken cancellationToken = default)
    {
        fromUtc = DateTime.SpecifyKind(fromUtc, DateTimeKind.Utc);
        toUtc = DateTime.SpecifyKind(toUtc, DateTimeKind.Utc);
        _availability.ValidatePeriod(fromUtc, toUtc);

        var parking = await _dbContext.Parkings.AsNoTracking().FirstOrDefaultAsync(p => p.Id == parkingId && p.IsActive, cancellationToken)
            ?? throw new NotFoundException("Parking nije pronađen.");

        var hoursProblem = _availability.CheckOpeningHours(parking, fromUtc, toUtc);
        if (hoursProblem != null)
        {
            throw new ClientException(hoursProblem);
        }

        var spots = await _availability.GetFreeSpotsAsync(parkingId, fromUtc, toUtc, vehicleTypeId, cancellationToken);
        var total = await _dbContext.ParkingSpots.CountAsync(
            s => s.ParkingId == parkingId && s.IsActive && (vehicleTypeId == null || s.VehicleTypeId == vehicleTypeId), cancellationToken);

        return new AvailableSpotsResponse
        {
            ParkingId = parkingId,
            From = fromUtc,
            To = toUtc,
            TotalSpots = total,
            Spots = _mapper.Map<List<ParkingSpotResponse>>(spots)
        };
    }

    public async Task<PriceEstimateResponse> EstimatePriceAsync(int parkingId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        fromUtc = DateTime.SpecifyKind(fromUtc, DateTimeKind.Utc);
        toUtc = DateTime.SpecifyKind(toUtc, DateTimeKind.Utc);
        _availability.ValidatePeriod(fromUtc, toUtc);

        if (!await _dbContext.Parkings.AnyAsync(p => p.Id == parkingId && p.IsActive, cancellationToken))
        {
            throw new NotFoundException("Parking nije pronađen.");
        }

        var breakdown = await _pricing.CalculateAsync(parkingId, fromUtc, toUtc, cancellationToken: cancellationToken);
        var response = _mapper.Map<PriceEstimateResponse>(breakdown);
        response.ParkingId = parkingId;
        response.From = fromUtc;
        response.To = toUtc;
        return response;
    }

    private Task<int> CountUpcomingReservationsAsync(int parkingId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return _dbContext.Reservations.CountAsync(r =>
            r.ParkingSpot.ParkingId == parkingId && r.EndTime > now &&
            (r.Status.Code == ReservationStatusCode.Confirmed ||
             (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now)), cancellationToken);
    }

    private async Task NormalizeAndCheckAsync(Parking entity, CancellationToken cancellationToken)
    {
        entity.Name = entity.Name.Trim();
        entity.Address = entity.Address.Trim();
        entity.Description = string.IsNullOrWhiteSpace(entity.Description) ? null : entity.Description.Trim();

        var zone = await _dbContext.Zones.AsNoTracking().FirstOrDefaultAsync(z => z.Id == entity.ZoneId, cancellationToken)
            ?? throw new ClientException("Odabrana zona ne postoji.");
        if (zone.CityId != entity.CityId)
        {
            throw new ClientException("Odabrana zona ne pripada odabranom gradu.");
        }

        if (await _dbContext.Parkings.AnyAsync(p => p.CityId == entity.CityId && p.Name == entity.Name && p.Id != entity.Id, cancellationToken))
        {
            throw new ClientException($"Parking '{entity.Name}' već postoji u ovom gradu.");
        }
    }
}
