using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

/// <summary>
/// Vehicles of the signed-in user. A vehicle with past reservations is archived (IsActive = false) instead of deleted,
/// so reservation history keeps its licence plate.
/// </summary>
public class VehicleService : BaseCRUDService<Vehicle, VehicleResponse, VehicleSearch, VehicleUpsertRequest, VehicleUpsertRequest>, IVehicleService
{
    private readonly IAuthenticatedUserAccessor _currentUser;

    public VehicleService(ParkNowDbContext dbContext, IMapper mapper, IValidator<VehicleUpsertRequest> validator, IAuthenticatedUserAccessor currentUser)
        : base(dbContext, mapper, validator, validator)
    {
        _currentUser = currentUser;
    }

    protected override string EntityDisplayName => "Vozilo";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "LicensePlate", "CreatedAt" };

    protected override string DefaultSort => "IsDefault desc, CreatedAt asc";

    protected override IQueryable<Vehicle> IncludeRelatedEntities(IQueryable<Vehicle> query, VehicleSearch search) => query.Include(v => v.VehicleType);

    protected override IQueryable<Vehicle> IncludeDetails(IQueryable<Vehicle> query) => Scope(query.Include(v => v.VehicleType));

    protected override IQueryable<Vehicle> ApplyFilters(IQueryable<Vehicle> query, VehicleSearch search)
    {
        if (_currentUser.IsInRole(Roles.Admin) && search.UserId.HasValue)
        {
            query = query.Where(v => v.UserId == search.UserId);
        }
        else if (!_currentUser.IsInRole(Roles.Admin) || !search.UserId.HasValue)
        {
            query = query.Where(v => v.UserId == _currentUser.GetRequiredUserId());
        }

        query = query.Where(v => v.IsActive == (search.IsActive ?? true));
        if (search.VehicleTypeId.HasValue) query = query.Where(v => v.VehicleTypeId == search.VehicleTypeId);
        if (!string.IsNullOrWhiteSpace(search.LicensePlate)) query = query.Where(v => v.LicensePlate.Contains(search.LicensePlate.Trim()));
        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<VehicleResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var now = DateTime.UtcNow;
        var upcoming = await _dbContext.Reservations
            .Where(r => ids.Contains(r.VehicleId) && r.EndTime > now &&
                (r.Status.Code == ReservationStatusCode.Confirmed ||
                 (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now)))
            .Select(r => r.VehicleId).Distinct().ToListAsync(cancellationToken);

        DeleteGuard.Apply(items, v =>
            upcoming.Contains(v.Id) ? "Vozilo se ne može obrisati jer ima aktivne rezervacije." : null);
    }

    protected override async Task BeforeInsertAsync(VehicleUpsertRequest request, Vehicle entity, CancellationToken cancellationToken)
    {
        entity.UserId = _currentUser.GetRequiredUserId();
        entity.IsActive = true;
        await NormalizeAndCheckAsync(entity, cancellationToken);

        var hasDefault = await _dbContext.Vehicles.AnyAsync(v => v.UserId == entity.UserId && v.IsActive && v.IsDefault, cancellationToken);
        if (!hasDefault)
        {
            entity.IsDefault = true;
        }
        else if (entity.IsDefault)
        {
            await ClearDefaultAsync(entity.UserId, null, cancellationToken);
        }
    }

    protected override async Task BeforeUpdateAsync(VehicleUpsertRequest request, Vehicle entity, CancellationToken cancellationToken)
    {
        EnsureOwner(entity);
        if (!entity.IsActive)
        {
            throw new NotFoundException("Vozilo nije pronađeno.");
        }

        await NormalizeAndCheckAsync(entity, cancellationToken);

        var wasDefault = _dbContext.Entry(entity).Property(v => v.IsDefault).OriginalValue;
        if (entity.IsDefault && !wasDefault)
        {
            await ClearDefaultAsync(entity.UserId, entity.Id, cancellationToken);
        }
        else if (!entity.IsDefault && wasDefault)
        {
            throw new ClientException("Odaberite drugo zadano vozilo umjesto isključivanja ovog.");
        }
    }

    public override async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await FindTrackedAsync(id, cancellationToken);
        EnsureOwner(entity);

        var response = new VehicleResponse { Id = id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }

        if (await _dbContext.Reservations.AnyAsync(r => r.VehicleId == id, cancellationToken))
        {
            entity.IsActive = false;
            entity.IsDefault = false;
        }
        else
        {
            _dbContext.Vehicles.Remove(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        // Keep exactly one default vehicle among the remaining ones.
        {
            var next = await _dbContext.Vehicles
                .Where(v => v.UserId == entity.UserId && v.IsActive && v.Id != id)
                .OrderBy(v => v.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
            if (next != null && !await _dbContext.Vehicles.AnyAsync(v => v.UserId == entity.UserId && v.IsActive && v.IsDefault, cancellationToken))
            {
                next.IsDefault = true;
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }

    private void EnsureOwner(Vehicle entity)
    {
        if (entity.UserId != _currentUser.GetRequiredUserId())
        {
            throw new NotFoundException("Vozilo nije pronađeno.");
        }
    }

    private IQueryable<Vehicle> Scope(IQueryable<Vehicle> query) =>
        _currentUser.IsInRole(Roles.Admin) ? query : query.Where(v => v.UserId == _currentUser.GetRequiredUserId());

    private async Task NormalizeAndCheckAsync(Vehicle entity, CancellationToken cancellationToken)
    {
        entity.LicensePlate = entity.LicensePlate.Trim().ToUpperInvariant();
        entity.Color = entity.Color.Trim();
        entity.Nickname = string.IsNullOrWhiteSpace(entity.Nickname) ? null : entity.Nickname.Trim();

        if (!await _dbContext.VehicleTypes.AnyAsync(t => t.Id == entity.VehicleTypeId, cancellationToken))
        {
            throw new ClientException("Odabrani tip vozila ne postoji.");
        }

        var duplicate = await _dbContext.Vehicles
            .FirstOrDefaultAsync(v => v.UserId == entity.UserId && v.LicensePlate == entity.LicensePlate && v.Id != entity.Id, cancellationToken);
        if (duplicate is { IsActive: true })
        {
            throw new ClientException($"Vozilo sa oznakom {entity.LicensePlate} već postoji.");
        }

        if (duplicate is { IsActive: false })
        {
            throw new ClientException($"Vozilo sa oznakom {entity.LicensePlate} je ranije uklonjeno i čuva se u historiji rezervacija. Koristite drugu oznaku.");
        }
    }

    private Task ClearDefaultAsync(int userId, int? exceptId, CancellationToken cancellationToken) =>
        _dbContext.Vehicles
            .Where(v => v.UserId == userId && v.IsDefault && v.Id != exceptId)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.IsDefault, false), cancellationToken);
}
