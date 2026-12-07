using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Services.Database;

namespace ParkNow.Services.ReservationStateMachine;

/// <summary>
/// Created, waiting for payment until PaymentDeadline. Nothing has been charged, so cancelling never refunds.
/// </summary>
public class PendingReservationState : BaseReservationState
{
    public const string ExpiredReason = "Isteklo vrijeme za plaćanje";

    public PendingReservationState(ReservationStateDependencies deps) : base(deps)
    {
    }

    public override ReservationStatusCode? Code => ReservationStatusCode.Pending;

    public override async Task ConfirmPaymentAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        if (reservation.PromoCodeId.HasValue)
        {
            var promo = await _deps.DbContext.PromoCodes.FirstAsync(p => p.Id == reservation.PromoCodeId, cancellationToken);
            promo.UsedCount++;
        }

        await TransitionAsync(reservation, ReservationStatusCode.Confirmed, ReservationActor.System, "Plaćanje potvrđeno",
            NotificationType.ReservationConfirmed,
            "Rezervacija potvrđena",
            $"Plaćanje je uspjelo. Kod rezervacije: {reservation.Code}. Termin: {LocalFormat(reservation.StartTime)} – {LocalFormat(reservation.EndTime)}.",
            cancellationToken);
    }

    public override async Task<CancellationResult> CancelAsync(Reservation reservation, ReservationActor actor, string? reason, CancellationToken cancellationToken)
    {
        reason = CancellationRules.ResolveReason(reservation, actor, reason);
        await TransitionAsync(reservation, ReservationStatusCode.Cancelled, actor, reason,
            NotificationType.ReservationCancelled,
            "Rezervacija otkazana",
            $"Rezervacija {reservation.Code} je otkazana ({reason}). Ništa nije naplaćeno.",
            cancellationToken);
        return new CancellationResult(0, 0m);
    }

    public override async Task ExpireAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        if (reservation.PaymentDeadline > DateTime.UtcNow)
        {
            throw new ClientException("Rok za plaćanje još nije istekao.");
        }

        await TransitionAsync(reservation, ReservationStatusCode.Cancelled, ReservationActor.System, ExpiredReason,
            NotificationType.ReservationExpired,
            "Rezervacija istekla",
            $"Rezervacija {reservation.Code} nije plaćena na vrijeme, pa je otkazana i mjesto je oslobođeno.",
            cancellationToken);
    }

    public override IReadOnlyList<string> GetAllowedActions(Reservation reservation, ReservationActionContext context)
    {
        var actions = new List<string>();
        if (context.IsOwner && !context.IsPaid && reservation.PaymentDeadline > context.Now)
        {
            actions.Add(ReservationActions.Pay);
        }

        if (context.IsOwner || context.IsAdmin)
        {
            actions.Add(ReservationActions.Cancel);
        }

        return actions;
    }
}
