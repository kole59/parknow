using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

public class CityService : BaseCRUDService<City, CityResponse, CitySearch, CityUpsertRequest, CityUpsertRequest>, ICityService
{
    public CityService(ParkNowDbContext dbContext, IMapper mapper, IValidator<CityUpsertRequest> validator)
        : base(dbContext, mapper, validator, validator)
    {
    }

    protected override string EntityDisplayName => "Grad";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "Name", "PostalCode" };

    protected override string DefaultSort => "Name asc";

    protected override IQueryable<City> ApplyFilters(IQueryable<City> query, CitySearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(c => c.Name.Contains(search.Name.Trim()));
        }

        if (search.IsActive.HasValue)
        {
            query = query.Where(c => c.IsActive == search.IsActive);
        }

        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<CityResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var zones = await _dbContext.Zones.Where(z => ids.Contains(z.CityId))
            .GroupBy(z => z.CityId).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        var parkings = await _dbContext.Parkings.Where(p => ids.Contains(p.CityId))
            .GroupBy(p => p.CityId).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        var users = await _dbContext.Users.Where(u => u.CityId != null && ids.Contains(u.CityId.Value))
            .GroupBy(u => u.CityId!.Value).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        var announcements = await _dbContext.Announcements.Where(a => a.CityId != null && ids.Contains(a.CityId.Value))
            .GroupBy(a => a.CityId!.Value).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);

        foreach (var item in items)
        {
            item.ZoneCount = zones.Count(item.Id);
            item.ParkingCount = parkings.Count(item.Id);
        }

        DeleteGuard.Apply(items, c =>
            c.ParkingCount > 0 ? $"Grad se ne može obrisati jer je vezan za {DeleteGuard.Plural(c.ParkingCount, "parking", "parkinga", "parkinga")}."
            : c.ZoneCount > 0 ? $"Grad se ne može obrisati jer ima {DeleteGuard.Plural(c.ZoneCount, "zonu", "zone", "zona")}."
            : users.Count(c.Id) > 0 ? $"Grad se ne može obrisati jer je naveden kod {DeleteGuard.Plural(users.Count(c.Id), "korisnika", "korisnika", "korisnika")}. Umjesto toga ga deaktivirajte."
            : announcements.Count(c.Id) > 0 ? "Grad se ne može obrisati jer je vezan za obavijesti."
            : null);
    }

    protected override Task BeforeInsertAsync(CityUpsertRequest request, City entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    protected override Task BeforeUpdateAsync(CityUpsertRequest request, City entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    protected override async Task BeforeDeleteAsync(City entity, CancellationToken cancellationToken)
    {
        var response = new CityResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }
    }

    private async Task NormalizeAndCheckAsync(City entity, CancellationToken cancellationToken)
    {
        entity.Name = entity.Name.Trim();
        entity.PostalCode = string.IsNullOrWhiteSpace(entity.PostalCode) ? null : entity.PostalCode.Trim();

        if (await _dbContext.Cities.AnyAsync(c => c.Name == entity.Name && c.Id != entity.Id, cancellationToken))
        {
            throw new ClientException($"Grad '{entity.Name}' već postoji.");
        }
    }
}
