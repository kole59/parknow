using FluentValidation;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;
using ParkNow.Services.Images;

namespace ParkNow.Services;

/// <summary>
/// Events at a parking: an open event holds back ReservedSpotsCount spots for event reservations (optionally at a
/// special hourly rate); a closed event closes the parking to the public for its duration.
/// </summary>
public class EventService : BaseCRUDService<Event, EventResponse, EventSearch, EventUpsertRequest, EventUpsertRequest>, IEventService
{
    public EventService(ParkNowDbContext dbContext, IMapper mapper, IValidator<EventUpsertRequest> validator)
        : base(dbContext, mapper, validator, validator)
    {
    }

    protected override string EntityDisplayName => "Događaj";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "StartTime", "Name", "CreatedAt" };

    protected override string DefaultSort => "StartTime asc";

    protected override IQueryable<Event> IncludeRelatedEntities(IQueryable<Event> query, EventSearch search)
        => query.Include(e => e.Parking).ThenInclude(p => p.City);

    protected override IQueryable<Event> IncludeDetails(IQueryable<Event> query)
        => query.Include(e => e.Parking).ThenInclude(p => p.City);

    protected override IQueryable<Event> ApplyFilters(IQueryable<Event> query, EventSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Name)) query = query.Where(e => e.Name.Contains(search.Name.Trim()));
        if (search.ParkingId.HasValue) query = query.Where(e => e.ParkingId == search.ParkingId);
        if (search.CityId.HasValue) query = query.Where(e => e.Parking.CityId == search.CityId);
        if (search.DateFrom.HasValue) query = query.Where(e => e.EndTime > search.DateFrom);
        if (search.DateTo.HasValue) query = query.Where(e => e.StartTime < search.DateTo);
        if (search.OnlyUpcoming == true)
        {
            var now = DateTime.UtcNow;
            query = query.Where(e => e.EndTime > now);
        }

        return query;
    }

    protected override async Task EnrichAsync(IReadOnlyList<EventResponse> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var now = DateTime.UtcNow;
        var active = await ActiveEventReservations(ids, now).CountByAsync(r => r.EventId!.Value, cancellationToken);
        var all = await _dbContext.Reservations.Where(r => r.EventId != null && ids.Contains(r.EventId.Value))
            .CountByAsync(r => r.EventId!.Value, cancellationToken);

        foreach (var item in items)
        {
            item.ReservationsCount = active.Count(item.Id);
            item.FreeSpots = item.IsClosed || item.EndTime <= now ? 0 : Math.Max(0, item.ReservedSpotsCount - item.ReservationsCount);
        }

        DeleteGuard.Apply(items, e =>
        {
            var count = all.Count(e.Id);
            return count > 0
                ? $"Događaj se ne može obrisati jer je vezan za {DeleteGuard.Plural(count, "rezervaciju", "rezervacije", "rezervacija")}."
                : null;
        });
    }

    protected override async Task BeforeInsertAsync(EventUpsertRequest request, Event entity, CancellationToken cancellationToken)
    {
        entity.Name = entity.Name.Trim();
        await CheckParkingAndSpotsAsync(entity, cancellationToken);
    }

    protected override async Task BeforeUpdateAsync(EventUpsertRequest request, Event entity, CancellationToken cancellationToken)
    {
        entity.Name = entity.Name.Trim();
        var originalParkingId = _dbContext.Entry(entity).Property(e => e.ParkingId).OriginalValue;
        var hasReservations = await _dbContext.Reservations.AnyAsync(r => r.EventId == entity.Id, cancellationToken);
        if (hasReservations && originalParkingId != entity.ParkingId)
        {
            throw new ClientException("Parking se ne može promijeniti jer događaj već ima rezervacije.");
        }

        await CheckParkingAndSpotsAsync(entity, cancellationToken);

        var active = await ActiveEventReservations(new List<int> { entity.Id }, DateTime.UtcNow).CountAsync(cancellationToken);
        if (entity.ReservedSpotsCount < active)
        {
            throw new ClientException($"Događaj već ima {active} aktivnih rezervacija, pa broj rezervisanih mjesta ne može biti manji.");
        }
    }

    protected override async Task BeforeDeleteAsync(Event entity, CancellationToken cancellationToken)
    {
        var response = new EventResponse { Id = entity.Id };
        await EnrichAsync(new[] { response }, cancellationToken);
        if (!response.CanDelete)
        {
            throw new ClientException(response.DeleteBlockedReason!);
        }
    }

    public async Task<(byte[] Content, string MimeType)> GetImageAsync(int id, CancellationToken cancellationToken = default)
    {
        var image = await _dbContext.Events.AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new { e.Image, e.ImageMimeType })
            .FirstOrDefaultAsync(cancellationToken);
        if (image?.Image == null || image.Image.Length == 0 || image.ImageMimeType == null)
        {
            throw new NotFoundException("Slika nije pronađena.");
        }

        return (image.Image, image.ImageMimeType);
    }

    public async Task<EventResponse> SetImageAsync(int id, byte[] content, CancellationToken cancellationToken = default)
    {
        var mimeType = ImageContent.Validate(content, ImageContent.MaxParkingImageBytes);
        var entity = await FindTrackedAsync(id, cancellationToken);
        entity.Image = content;
        entity.ImageMimeType = mimeType;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<EventResponse> RemoveImageAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await FindTrackedAsync(id, cancellationToken);
        entity.Image = null;
        entity.ImageMimeType = null;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    private IQueryable<Reservation> ActiveEventReservations(List<int> eventIds, DateTime now) =>
        _dbContext.Reservations.Where(r => r.EventId != null && eventIds.Contains(r.EventId.Value) &&
            (r.Status.Code == ReservationStatusCode.Confirmed ||
             (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now)));

    private async Task CheckParkingAndSpotsAsync(Event entity, CancellationToken cancellationToken)
    {
        var parking = await _dbContext.Parkings.AsNoTracking()
            .Where(p => p.Id == entity.ParkingId)
            .Select(p => new { p.Name, ActiveSpots = p.Spots.Count(s => s.IsActive) })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new ClientException("Odabrani parking ne postoji.");

        if (entity.ReservedSpotsCount > parking.ActiveSpots)
        {
            throw new ClientException($"Parking \"{parking.Name}\" ima {parking.ActiveSpots} aktivnih mjesta, pa događaj ne može rezervisati {entity.ReservedSpotsCount}.");
        }
    }
}
