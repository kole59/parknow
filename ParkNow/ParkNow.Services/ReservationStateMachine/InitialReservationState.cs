using ParkNow.Services.Formatting;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Services.Database;

namespace ParkNow.Services.ReservationStateMachine;

/// <summary>
/// Creates a reservation. Every rule is checked on the server; the price comes from IReservationPricingService.
/// Runs inside the serializable transaction opened by ReservationService, so two requests for the same spot cannot both pass.
/// </summary>
public class InitialReservationState : BaseReservationState
{
    private const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public InitialReservationState(ReservationStateDependencies deps) : base(deps)
    {
    }

    public override ReservationStatusCode? Code => null;

    public override async Task<Reservation> InsertAsync(ReservationInsertRequest request, int userId, CancellationToken cancellationToken)
    {
        var db = _deps.DbContext;
        var options = _deps.Options;
        var now = DateTime.UtcNow;
        var start = request.StartTime;
        var end = request.EndTime;

        _deps.Availability.ValidatePeriod(start, end);
        if (start < now.AddMinutes(options.MinLeadMinutes))
        {
            throw new ClientException($"Rezervacija može početi najranije {options.MinLeadMinutes} minuta od sada.");
        }

        var spot = await db.ParkingSpots
            .Include(s => s.Parking)
            .Include(s => s.VehicleType)
            .FirstOrDefaultAsync(s => s.Id == request.ParkingSpotId, cancellationToken)
            ?? throw new NotFoundException("Parking mjesto nije pronađeno.");
        if (!spot.IsActive || !spot.Parking.IsActive)
        {
            throw new ClientException($"Mjesto {spot.Label} trenutno nije dostupno.");
        }

        var vehicle = await db.Vehicles
            .Include(v => v.VehicleType)
            .FirstOrDefaultAsync(v => v.Id == request.VehicleId && v.UserId == userId && v.IsActive, cancellationToken)
            ?? throw new ClientException("Odabrano vozilo nije pronađeno među vašim vozilima.");
        if (vehicle.VehicleTypeId != spot.VehicleTypeId)
        {
            throw new ClientException($"Mjesto {spot.Label} je za tip vozila \"{spot.VehicleType.Name}\", a odabrano vozilo je \"{vehicle.VehicleType.Name}\".");
        }

        var hoursMessage = _deps.Availability.CheckOpeningHours(spot.Parking, start, end);
        if (hoursMessage != null)
        {
            throw new ClientException(hoursMessage);
        }

        var closedEvent = await db.Events.AsNoTracking()
            .Where(e => e.ParkingId == spot.ParkingId && e.IsClosed && e.StartTime < end && e.EndTime > start)
            .Select(e => e.Name)
            .FirstOrDefaultAsync(cancellationToken);
        if (closedEvent != null)
        {
            throw new ClientException($"Parking je zatvoren za javnost tokom događaja \"{closedEvent}\".");
        }

        if (!await _deps.Availability.IsSpotFreeAsync(spot.Id, start, end, cancellationToken: cancellationToken))
        {
            throw new ClientException($"Mjesto {spot.Label} je zauzeto u odabranom terminu. Odaberite drugo mjesto ili termin.");
        }

        var vehicleBusy = await db.Reservations.AnyAsync(r =>
            r.VehicleId == vehicle.Id && r.StartTime < end && r.EndTime > start &&
            (r.Status.Code == ReservationStatusCode.Confirmed ||
             (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now)), cancellationToken);
        if (vehicleBusy)
        {
            throw new ClientException($"Za vozilo {vehicle.LicensePlate} već imate rezervaciju u tom terminu.");
        }

        if (request.EventId.HasValue)
        {
            await EnsureEventSpotLeftAsync(request.EventId.Value, now, cancellationToken);
        }
        else
        {
            // Spots held back for an event are free only for event reservations.
            var free = await _deps.Availability.GetFreeSpotsAsync(spot.ParkingId, start, end, spot.VehicleTypeId, cancellationToken);
            if (free.All(s => s.Id != spot.Id))
            {
                throw new ClientException($"Mjesto {spot.Label} je u tom terminu rezervisano za događaj. Odaberite drugo mjesto ili rezervišite kroz događaj.");
            }
        }

        var quote = await _deps.Pricing.QuoteAsync(userId, spot.ParkingId, start, end, request.EventId, request.PromoCode, cancellationToken);

        var reservation = new Reservation
        {
            Code = await GenerateCodeAsync(cancellationToken),
            UserId = userId,
            ParkingSpotId = spot.Id,
            ParkingSpot = spot,
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            EventId = quote.EventId,
            PromoCodeId = quote.PromoCodeId,
            SubscriptionId = quote.SubscriptionId,
            StartTime = start,
            EndTime = end,
            PaymentDeadline = now.AddMinutes(options.PaymentDeadlineMinutes),
            BasePrice = quote.Breakdown.BasePrice,
            SubscriptionDiscount = quote.SubscriptionDiscount,
            PromoDiscount = quote.PromoDiscount,
            TotalPrice = quote.TotalPrice,
            AppliedTariffSummary = Truncate(quote.Breakdown.Summary, 500)
        };
        db.Reservations.Add(reservation);

        await TransitionAsync(reservation, ReservationStatusCode.Pending, new ReservationActor(userId, false), null,
            NotificationType.ReservationCreated,
            "Rezervacija kreirana",
            $"Rezervacija {reservation.Code} ({spot.Parking.Name}, mjesto {spot.Label}) čeka plaćanje {BsFormat.Money(reservation.TotalPrice)} do {LocalFormat(reservation.PaymentDeadline.Value)}.",
            cancellationToken);

        return reservation;
    }

    private async Task EnsureEventSpotLeftAsync(int eventId, DateTime now, CancellationToken cancellationToken)
    {
        var ev = await _deps.DbContext.Events.AsNoTracking()
            .Where(e => e.Id == eventId)
            .Select(e => new
            {
                e.Name,
                e.ReservedSpotsCount,
                Used = _deps.DbContext.Reservations.Count(r => r.EventId == eventId && (r.Status.Code == ReservationStatusCode.Confirmed ||
                    (r.Status.Code == ReservationStatusCode.Pending && r.PaymentDeadline > now)))
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Događaj nije pronađen.");

        if (ev.Used >= ev.ReservedSpotsCount)
        {
            throw new ClientException($"Sva mjesta za događaj \"{ev.Name}\" su zauzeta.");
        }
    }

    private async Task<string> GenerateCodeAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            var code = "PN-" + new string(RandomNumberGenerator.GetItems<char>(CodeAlphabet, 6));
            if (!await _deps.DbContext.Reservations.AnyAsync(r => r.Code == code, cancellationToken))
            {
                return code;
            }
        }
    }

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..(max - 1)] + "…";
}
