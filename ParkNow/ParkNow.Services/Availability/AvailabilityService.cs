using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Services.Database;
using Microsoft.Extensions.Options;
using ParkNow.Services.Options;
using ParkNow.Services.Pricing;

namespace ParkNow.Services.Availability;

public class AvailabilityService : IAvailabilityService
{
    private readonly ParkNowDbContext _dbContext;
    private readonly ReservationOptions _options;

    public AvailabilityService(ParkNowDbContext dbContext, IOptions<ReservationOptions> options)
    {
        _dbContext = dbContext;
        _options = options.Value;
    }

    public void ValidatePeriod(DateTime fromUtc, DateTime toUtc, bool allowPast = false)
    {
        if (toUtc <= fromUtc)
        {
            throw new ClientException("Vrijeme odlaska mora biti nakon vremena dolaska.");
        }

        if (toUtc - fromUtc < TimeSpan.FromMinutes(_options.MinDurationMinutes))
        {
            throw new ClientException($"Najkraći termin je {_options.MinDurationMinutes} minuta.");
        }

        if (toUtc - fromUtc > TimeSpan.FromDays(_options.MaxDurationDays))
        {
            throw new ClientException($"Najduži termin je {_options.MaxDurationDays} dana.");
        }

        var now = DateTime.UtcNow;
        if (!allowPast && toUtc <= now)
        {
            throw new ClientException("Termin je već prošao.");
        }

        if (fromUtc > now.AddDays(_options.MaxAdvanceDays))
        {
            throw new ClientException($"Rezervisati se može najviše {_options.MaxAdvanceDays} dana unaprijed.");
        }
    }

    public string? CheckOpeningHours(Parking parking, DateTime fromUtc, DateTime toUtc)
    {
        if (parking.OpenFrom == null || parking.OpenTo == null)
        {
            return null;
        }

        var hours = new TimeRange(parking.OpenFrom.Value, parking.OpenTo.Value);
        var entry = TimeOnly.FromDateTime(LocalTime.ToLocal(fromUtc));
        var exit = TimeOnly.FromDateTime(LocalTime.ToLocal(toUtc));

        // Exit exactly at closing time is allowed.
        var exitOk = hours.Contains(exit) || exit == hours.To;
        return hours.Contains(entry) && exitOk
            ? null
            : $"Parking radi od {parking.OpenFrom:HH\\:mm} do {parking.OpenTo:HH\\:mm}; ulaz i izlaz moraju biti u radnom vremenu.";
    }

    public async Task<Dictionary<int, int>> CountFreeSpotsAsync(
        IReadOnlyCollection<int> parkingIds, DateTime fromUtc, DateTime toUtc, int? vehicleTypeId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var free = await FreeSpotsQuery(fromUtc, toUtc, vehicleTypeId, now)
            .Where(s => parkingIds.Contains(s.ParkingId))
            .GroupBy(s => s.ParkingId)
            .Select(g => new { ParkingId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.ParkingId, x => x.Count, cancellationToken);

        var heldBack = await HeldBackForEventsAsync(parkingIds, fromUtc, toUtc, now, cancellationToken);
        var parkings = await _dbContext.Parkings
            .Where(p => parkingIds.Contains(p.Id))
            .Select(p => new Parking { Id = p.Id, OpenFrom = p.OpenFrom, OpenTo = p.OpenTo, IsActive = p.IsActive })
            .ToListAsync(cancellationToken);

        var result = new Dictionary<int, int>();
        foreach (var parking in parkings)
        {
            var count = free.GetValueOrDefault(parking.Id);
            if (!parking.IsActive || CheckOpeningHours(parking, fromUtc, toUtc) != null)
            {
                count = 0;
            }
            else if (heldBack.TryGetValue(parking.Id, out var held))
            {
                count = held == int.MaxValue ? 0 : Math.Max(0, count - held);
            }

            result[parking.Id] = count;
        }

        return result;
    }

    public async Task<List<ParkingSpot>> GetFreeSpotsAsync(
        int parkingId, DateTime fromUtc, DateTime toUtc, int? vehicleTypeId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var spots = await FreeSpotsQuery(fromUtc, toUtc, vehicleTypeId, now)
            .Where(s => s.ParkingId == parkingId)
            .Include(s => s.VehicleType)
            .Include(s => s.Parking)
            .OrderBy(s => s.Label)
            .ToListAsync(cancellationToken);

        var heldBack = await HeldBackForEventsAsync(new[] { parkingId }, fromUtc, toUtc, now, cancellationToken);
        if (heldBack.TryGetValue(parkingId, out var held))
        {
            // Spots for an event are taken from the end of the list, so regular users keep the first ones.
            spots = held == int.MaxValue ? new List<ParkingSpot>() : spots.Take(Math.Max(0, spots.Count - held)).ToList();
        }

        return spots;
    }

    public async Task<bool> IsSpotFreeAsync(int spotId, DateTime fromUtc, DateTime toUtc, int? excludeReservationId = null, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return !await BlockingReservations(fromUtc, toUtc, now)
            .AnyAsync(r => r.ParkingSpotId == spotId && r.Id != excludeReservationId, cancellationToken);
    }

    private IQueryable<ParkingSpot> FreeSpotsQuery(DateTime fromUtc, DateTime toUtc, int? vehicleTypeId, DateTime now)
    {
        var blocking = BlockingReservations(fromUtc, toUtc, now);
        var query = _dbContext.ParkingSpots.AsNoTracking()
            .Where(s => s.IsActive && s.Parking.IsActive)
            .Where(s => !blocking.Any(r => r.ParkingSpotId == s.Id));

        if (vehicleTypeId.HasValue)
        {
            query = query.Where(s => s.VehicleTypeId == vehicleTypeId);
        }

        return query;
    }

    private IQueryable<Reservation> BlockingReservations(DateTime fromUtc, DateTime toUtc, DateTime now) =>
        _dbContext.Reservations.Where(r =>
            r.StartTime < toUtc && r.EndTime > fromUtc &&
            (r.Status.Code == ReservationStatusCode.Confirmed ||
             (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now)));

    /// <summary>
    /// Spots each parking keeps for overlapping events: reserved count minus event reservations already made.
    /// int.MaxValue marks a parking closed for an event.
    /// </summary>
    private async Task<Dictionary<int, int>> HeldBackForEventsAsync(
        IEnumerable<int> parkingIds, DateTime fromUtc, DateTime toUtc, DateTime now, CancellationToken cancellationToken)
    {
        var ids = parkingIds.ToList();
        var blocking = BlockingReservations(fromUtc, toUtc, now);
        var events = await _dbContext.Events.AsNoTracking()
            .Where(e => ids.Contains(e.ParkingId) && e.StartTime < toUtc && e.EndTime > fromUtc)
            .Select(e => new
            {
                e.ParkingId,
                e.IsClosed,
                e.ReservedSpotsCount,
                Used = blocking.Count(r => r.EventId == e.Id)
            })
            .ToListAsync(cancellationToken);

        var result = new Dictionary<int, int>();
        foreach (var e in events)
        {
            if (e.IsClosed)
            {
                result[e.ParkingId] = int.MaxValue;
                continue;
            }

            var held = Math.Max(0, e.ReservedSpotsCount - e.Used);
            if (result.TryGetValue(e.ParkingId, out var current) && current != int.MaxValue)
            {
                result[e.ParkingId] = current + held;
            }
            else if (!result.ContainsKey(e.ParkingId))
            {
                result[e.ParkingId] = held;
            }
        }

        return result;
    }
}
