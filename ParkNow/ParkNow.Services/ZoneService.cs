using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

public class ZoneService : BaseCRUDService<Zone, ZoneResponse, ZoneSearch, ZoneUpsertRequest, ZoneUpsertRequest>, IZoneService
{
    public ZoneService(ParkNowDbContext dbContext, IMapper mapper, IValidator<ZoneUpsertRequest> validator)
        : base(dbContext, mapper, validator, validator)
    {
    }

    protected override string EntityDisplayName => "Zona";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "Name", "CityId" };

    protected override string DefaultSort => "CityId asc, Name asc";

    protected override IQueryable<Zone> IncludeRelatedEntities(IQueryable<Zone> query, ZoneSearch search) => query.Include(z => z.City);

    protected override IQueryable<Zone> IncludeDetails(IQueryable<Zone> query) => query.Include(z => z.City);

    protected override IQueryable<Zone> ApplyFilters(IQueryable<Zone> query, ZoneSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(z => z.Name.Contains(search.Name.Trim()));
        }

        if (search.CityId.HasValue)
        {
            query = query.Where(z => z.CityId == search.CityId);
        }

        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<ZoneResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var parkings = await _dbContext.Parkings.Where(p => ids.Contains(p.ZoneId))
            .GroupBy(p => p.ZoneId).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        var tariffs = await _dbContext.Tariffs.Where(t => t.ZoneId != null && ids.Contains(t.ZoneId.Value))
            .GroupBy(t => t.ZoneId!.Value).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        var subscriptions = await _dbContext.Subscriptions.Where(s => s.ZoneId != null && ids.Contains(s.ZoneId.Value))
            .GroupBy(s => s.ZoneId!.Value).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);

        foreach (var item in items)
        {
            item.ParkingCount = parkings.Count(item.Id);
        }

        DeleteGuard.Apply(items, z =>
            z.ParkingCount > 0 ? $"Zona se ne može obrisati jer je vezana za {DeleteGuard.Plural(z.ParkingCount, "parking", "parkinga", "parkinga")}."
            : subscriptions.Count(z.Id) > 0 ? "Zona se ne može obrisati jer postoje pretplate za nju."
            : tariffs.Count(z.Id) > 0 ? $"Zona se ne može obrisati jer ima {DeleteGuard.Plural(tariffs.Count(z.Id), "tarifu", "tarife", "tarifa")}. Prvo obrišite tarife."
            : null);
    }

    protected override Task BeforeInsertAsync(ZoneUpsertRequest request, Zone entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    protected override async Task BeforeUpdateAsync(ZoneUpsertRequest request, Zone entity, CancellationToken cancellationToken)
    {
        var originalCityId = _dbContext.Entry(entity).Property(z => z.CityId).OriginalValue;
        if (originalCityId != entity.CityId && await _dbContext.Parkings.AnyAsync(p => p.ZoneId == entity.Id, cancellationToken))
        {
            throw new ClientException("Grad zone se ne može promijeniti dok joj pripadaju parkinzi.");
        }

        await NormalizeAndCheckAsync(entity, cancellationToken);
    }

    protected override async Task BeforeDeleteAsync(Zone entity, CancellationToken cancellationToken)
    {
        var response = new ZoneResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }
    }

    private async Task NormalizeAndCheckAsync(Zone entity, CancellationToken cancellationToken)
    {
        entity.Name = entity.Name.Trim();
        entity.Description = string.IsNullOrWhiteSpace(entity.Description) ? null : entity.Description.Trim();
        entity.ColorHex = entity.ColorHex.ToUpperInvariant();

        if (!await _dbContext.Cities.AnyAsync(c => c.Id == entity.CityId, cancellationToken))
        {
            throw new ClientException("Odabrani grad ne postoji.");
        }

        if (await _dbContext.Zones.AnyAsync(z => z.CityId == entity.CityId && z.Name == entity.Name && z.Id != entity.Id, cancellationToken))
        {
            throw new ClientException($"Zona '{entity.Name}' već postoji u odabranom gradu.");
        }
    }
}
