using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;
using ParkNow.Services.Pricing;

namespace ParkNow.Services;

/// <summary>
/// Tariffs of a zone or a single parking. Two active tariffs of the same scope and day type may not overlap
/// in time of day and validity, so the price of every minute is unambiguous. Prices of existing reservations
/// are stored on the reservation, so tariffs can be changed or deleted at any time.
/// </summary>
public class TariffService : BaseCRUDService<Tariff, TariffResponse, TariffSearch, TariffUpsertRequest, TariffUpsertRequest>, ITariffService
{
    public TariffService(ParkNowDbContext dbContext, IMapper mapper, IValidator<TariffUpsertRequest> validator)
        : base(dbContext, mapper, validator, validator)
    {
    }

    protected override string EntityDisplayName => "Tarifa";

    protected override IReadOnlyCollection<string> AllowedSortColumns =>
        new[] { "Id", "Name", "DayType", "TimeFrom", "HourlyRate", "ValidFrom", "ZoneId", "ParkingId" };

    protected override string DefaultSort => "ZoneId asc, ParkingId asc, DayType asc, TimeFrom asc";

    protected override IQueryable<Tariff> IncludeRelatedEntities(IQueryable<Tariff> query, TariffSearch search) => WithScope(query);

    protected override IQueryable<Tariff> IncludeDetails(IQueryable<Tariff> query) => WithScope(query);

    protected override IQueryable<Tariff> ApplyFilters(IQueryable<Tariff> query, TariffSearch search)
    {
        if (search.ZoneId.HasValue) query = query.Where(t => t.ZoneId == search.ZoneId);
        if (search.ParkingId.HasValue) query = query.Where(t => t.ParkingId == search.ParkingId);
        if (search.DayType.HasValue) query = query.Where(t => t.DayType == search.DayType);
        if (search.IsActive.HasValue) query = query.Where(t => t.IsActive == search.IsActive);
        if (search.CityId.HasValue)
        {
            query = query.Where(t => (t.Zone != null && t.Zone.CityId == search.CityId) || (t.Parking != null && t.Parking.CityId == search.CityId));
        }

        if (search.ApplicableToParkingId.HasValue)
        {
            var parkingId = search.ApplicableToParkingId.Value;
            var zoneId = _dbContext.Parkings.Where(p => p.Id == parkingId).Select(p => p.ZoneId);
            query = query.Where(t => t.ParkingId == parkingId || zoneId.Contains(t.ZoneId!.Value));
        }

        return query;
    }

    protected override Task BeforeInsertAsync(TariffUpsertRequest request, Tariff entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    protected override Task BeforeUpdateAsync(TariffUpsertRequest request, Tariff entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    private async Task NormalizeAndCheckAsync(Tariff entity, CancellationToken cancellationToken)
    {
        entity.Name = entity.Name.Trim();
        entity.ValidFrom = DateTime.SpecifyKind(entity.ValidFrom, DateTimeKind.Utc);
        entity.ValidTo = entity.ValidTo.HasValue ? DateTime.SpecifyKind(entity.ValidTo.Value, DateTimeKind.Utc) : null;

        if (entity.ZoneId.HasValue && !await _dbContext.Zones.AnyAsync(z => z.Id == entity.ZoneId, cancellationToken))
        {
            throw new ClientException("Odabrana zona ne postoji.");
        }

        if (entity.ParkingId.HasValue && !await _dbContext.Parkings.AnyAsync(p => p.Id == entity.ParkingId, cancellationToken))
        {
            throw new ClientException("Odabrani parking ne postoji.");
        }

        if (!entity.IsActive)
        {
            return;
        }

        var validTo = entity.ValidTo ?? DateTime.MaxValue;
        var candidates = await _dbContext.Tariffs.AsNoTracking()
            .Where(t => t.Id != entity.Id && t.IsActive && t.DayType == entity.DayType
                && t.ZoneId == entity.ZoneId && t.ParkingId == entity.ParkingId
                && t.ValidFrom < validTo && (t.ValidTo == null || t.ValidTo > entity.ValidFrom))
            .Select(t => new { t.Name, t.TimeFrom, t.TimeTo })
            .ToListAsync(cancellationToken);

        var window = new TimeRange(entity.TimeFrom, entity.TimeTo);
        var clash = candidates.FirstOrDefault(t => window.Overlaps(new TimeRange(t.TimeFrom, t.TimeTo)));
        if (clash != null)
        {
            throw new ClientException(
                $"Tarifa se preklapa sa tarifom '{clash.Name}' ({clash.TimeFrom:HH\\:mm}-{clash.TimeTo:HH\\:mm}) za isti tip dana.");
        }
    }

    private static IQueryable<Tariff> WithScope(IQueryable<Tariff> query) =>
        query.Include(t => t.Zone).ThenInclude(z => z!.City)
             .Include(t => t.Parking).ThenInclude(p => p!.City);
}
