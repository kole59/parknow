using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

public class VehicleTypeService
    : BaseCRUDService<VehicleType, VehicleTypeResponse, VehicleTypeSearch, VehicleTypeUpsertRequest, VehicleTypeUpsertRequest>, IVehicleTypeService
{
    public VehicleTypeService(ParkNowDbContext dbContext, IMapper mapper, IValidator<VehicleTypeUpsertRequest> validator)
        : base(dbContext, mapper, validator, validator)
    {
    }

    protected override string EntityDisplayName => "Tip vozila";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "Name" };

    protected override string DefaultSort => "Id asc";

    protected override IQueryable<VehicleType> ApplyFilters(IQueryable<VehicleType> query, VehicleTypeSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(v => v.Name.Contains(search.Name.Trim()));
        }

        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<VehicleTypeResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var spots = await _dbContext.ParkingSpots.Where(s => ids.Contains(s.VehicleTypeId))
            .GroupBy(s => s.VehicleTypeId).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        var vehicles = await _dbContext.Vehicles.Where(v => ids.Contains(v.VehicleTypeId))
            .GroupBy(v => v.VehicleTypeId).ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);

        DeleteGuard.Apply(items, t =>
            spots.Count(t.Id) > 0 ? $"Tip vozila se ne može obrisati jer je vezan za {DeleteGuard.Plural(spots.Count(t.Id), "parking mjesto", "parking mjesta", "parking mjesta")}."
            : vehicles.Count(t.Id) > 0 ? $"Tip vozila se ne može obrisati jer je vezan za {DeleteGuard.Plural(vehicles.Count(t.Id), "vozilo", "vozila", "vozila")}."
            : null);
    }

    protected override Task BeforeInsertAsync(VehicleTypeUpsertRequest request, VehicleType entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    protected override Task BeforeUpdateAsync(VehicleTypeUpsertRequest request, VehicleType entity, CancellationToken cancellationToken)
        => NormalizeAndCheckAsync(entity, cancellationToken);

    protected override async Task BeforeDeleteAsync(VehicleType entity, CancellationToken cancellationToken)
    {
        var response = new VehicleTypeResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }
    }

    private async Task NormalizeAndCheckAsync(VehicleType entity, CancellationToken cancellationToken)
    {
        entity.Name = entity.Name.Trim();
        if (await _dbContext.VehicleTypes.AnyAsync(v => v.Name == entity.Name && v.Id != entity.Id, cancellationToken))
        {
            throw new ClientException($"Tip vozila '{entity.Name}' već postoji.");
        }
    }
}
