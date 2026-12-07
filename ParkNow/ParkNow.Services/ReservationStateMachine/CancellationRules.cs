using ParkNow.Model.Exceptions;
using ParkNow.Services.Database;

namespace ParkNow.Services.ReservationStateMachine;

internal static class CancellationRules
{
    /// <summary>
    /// An admin cancelling someone else's reservation must give a reason; the owner may leave it empty.
    /// </summary>
    public static string ResolveReason(Reservation reservation, ReservationActor actor, string? reason)
    {
        var byOwner = actor.UserId == reservation.UserId;
        if (!byOwner && !actor.IsAdmin)
        {
            throw new ForbiddenException("Ne možete otkazati tuđu rezervaciju.");
        }

        reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        if (!byOwner && reason == null)
        {
            throw new ClientException("Unesite razlog otkazivanja.");
        }

        if (reason?.Length > 500)
        {
            throw new ClientException("Razlog može imati najviše 500 znakova.");
        }

        return byOwner ? reason ?? "Otkazao korisnik" : $"Otkazao administrator: {reason}";
    }

    public static bool IsAdminCancellation(Reservation reservation, ReservationActor actor)
        => actor.IsAdmin && actor.UserId != reservation.UserId;
}
