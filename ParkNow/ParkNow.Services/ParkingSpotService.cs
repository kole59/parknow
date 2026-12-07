using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

public class ParkingSpotService
    : BaseCRUDService<ParkingSpot, ParkingSpotResponse, ParkingSpotSearch, ParkingSpotInsertRequest, ParkingSpotUpdateRequest>, IParkingSpotService
{
    private readonly IValidator<ParkingSpotGenerateRequest> _generateValidator;

    public ParkingSpotService(
        ParkNowDbContext dbContext,
        IMapper mapper,
        IValidator<ParkingSpotInsertRequest> insertValidator,
        IValidator<ParkingSpotUpdateRequest> updateValidator,
        IValidator<ParkingSpotGenerateRequest> generateValidator)
        : base(dbContext, mapper, insertValidator, updateValidator)
    {
        _generateValidator = generateValidator;
    }

    protected override string EntityDisplayName => "Parking mjesto";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "Id", "Label", "ParkingId", "VehicleTypeId" };

    protected override string DefaultSort => "ParkingId asc, Label asc";

    protected override IQueryable<ParkingSpot> IncludeRelatedEntities(IQueryable<ParkingSpot> query, ParkingSpotSearch search) =>
        query.Include(s => s.Parking).Include(s => s.VehicleType);

    protected override IQueryable<ParkingSpot> IncludeDetails(IQueryable<ParkingSpot> query) =>
        query.Include(s => s.Parking).Include(s => s.VehicleType);

    protected override IQueryable<ParkingSpot> ApplyFilters(IQueryable<ParkingSpot> query, ParkingSpotSearch search)
    {
        if (search.ParkingId.HasValue) query = query.Where(s => s.ParkingId == search.ParkingId);
        if (search.VehicleTypeId.HasValue) query = query.Where(s => s.VehicleTypeId == search.VehicleTypeId);
        if (search.IsActive.HasValue) query = query.Where(s => s.IsActive == search.IsActive);
        if (!string.IsNullOrWhiteSpace(search.Label)) query = query.Where(s => s.Label.Contains(search.Label.Trim()));
        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<ParkingSpotResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var used = await _dbContext.Reservations.Where(r => ids.Contains(r.ParkingSpotId))
            .CountByAsync(r => r.ParkingSpotId, cancellationToken);

        DeleteGuard.Apply(items, s =>
            used.Count(s.Id) > 0
                ? $"Mjesto se ne može obrisati jer je vezano za {DeleteGuard.Plural(used.Count(s.Id), "rezervaciju", "rezervacije", "rezervacija")}. Umjesto toga ga deaktivirajte."
                : null);
    }

    protected override async Task BeforeInsertAsync(ParkingSpotInsertRequest request, ParkingSpot entity, CancellationToken cancellationToken)
    {
        entity.Label = entity.Label.Trim().ToUpperInvariant();
        await EnsureParkingAndTypeAsync(entity.ParkingId, entity.VehicleTypeId, cancellationToken);
        await EnsureUniqueLabelAsync(entity, cancellationToken);
    }

    protected override async Task BeforeUpdateAsync(ParkingSpotUpdateRequest request, ParkingSpot entity, CancellationToken cancellationToken)
    {
        entity.Label = entity.Label.Trim().ToUpperInvariant();
        await EnsureParkingAndTypeAsync(entity.ParkingId, entity.VehicleTypeId, cancellationToken);
        await EnsureUniqueLabelAsync(entity, cancellationToken);

        var entry = _dbContext.Entry(entity);
        var deactivated = entry.Property(s => s.IsActive).OriginalValue && !entity.IsActive;
        var typeChanged = entry.Property(s => s.VehicleTypeId).OriginalValue != entity.VehicleTypeId;
        if (deactivated || typeChanged)
        {
            var now = DateTime.UtcNow;
            var upcoming = await _dbContext.Reservations.AnyAsync(r =>
                r.ParkingSpotId == entity.Id && r.EndTime > now &&
                (r.Status.Code == ReservationStatusCode.Confirmed ||
                 (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now)), cancellationToken);
            if (upcoming)
            {
                throw new ClientException("Mjesto ima aktivne buduće rezervacije, pa mu se ne može promijeniti tip niti ga deaktivirati.");
            }
        }
    }

    protected override async Task BeforeDeleteAsync(ParkingSpot entity, CancellationToken cancellationToken)
    {
        var response = new ParkingSpotResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }
    }

    public async Task<List<ParkingSpotResponse>> GenerateAsync(ParkingSpotGenerateRequest request, CancellationToken cancellationToken = default)
    {
        await _generateValidator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureParkingAndTypeAsync(request.ParkingId, request.VehicleTypeId, cancellationToken);

        var prefix = (request.Prefix ?? string.Empty).Trim().ToUpperInvariant();
        var labels = Enumerable.Range(request.StartNumber, request.Count)
            .Select(n => $"{prefix}{n:00}")
            .ToList();

        var existing = await _dbContext.ParkingSpots
            .Where(s => s.ParkingId == request.ParkingId && labels.Contains(s.Label))
            .Select(s => s.Label)
            .ToListAsync(cancellationToken);
        if (existing.Count > 0)
        {
            throw new ClientException($"Oznake već postoje na ovom parkingu: {string.Join(", ", existing.Order().Take(10))}{(existing.Count > 10 ? "..." : string.Empty)}");
        }

        var spots = labels.Select(label => new ParkingSpot
        {
            ParkingId = request.ParkingId,
            Label = label,
            VehicleTypeId = request.VehicleTypeId,
            IsActive = true
        }).ToList();

        _dbContext.ParkingSpots.AddRange(spots);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var ids = spots.Select(s => s.Id).ToList();
        var created = await _dbContext.ParkingSpots.AsNoTracking()
            .Include(s => s.Parking).Include(s => s.VehicleType)
            .Where(s => ids.Contains(s.Id))
            .OrderBy(s => s.Label)
            .ToListAsync(cancellationToken);
        var result = _mapper.Map<List<ParkingSpotResponse>>(created);
        await EnrichAsync(result, cancellationToken);
        return result;
    }

    private async Task EnsureParkingAndTypeAsync(int parkingId, int vehicleTypeId, CancellationToken cancellationToken)
    {
        if (!await _dbContext.Parkings.AnyAsync(p => p.Id == parkingId, cancellationToken))
        {
            throw new ClientException("Odabrani parking ne postoji.");
        }

        if (!await _dbContext.VehicleTypes.AnyAsync(v => v.Id == vehicleTypeId, cancellationToken))
        {
            throw new ClientException("Odabrani tip vozila ne postoji.");
        }
    }

    private async Task EnsureUniqueLabelAsync(ParkingSpot entity, CancellationToken cancellationToken)
    {
        if (await _dbContext.ParkingSpots.AnyAsync(s => s.ParkingId == entity.ParkingId && s.Label == entity.Label && s.Id != entity.Id, cancellationToken))
        {
            throw new ClientException($"Mjesto '{entity.Label}' već postoji na ovom parkingu.");
        }
    }
}
