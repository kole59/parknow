using ParkNow.Services.Formatting;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Services.Database;

namespace ParkNow.Services.ReservationStateMachine;

/// <summary>
/// Paid. Cancelling always goes through the refund flow; the amount comes from what was actually charged.
/// </summary>
public class ConfirmedReservationState : BaseReservationState
{
    public ConfirmedReservationState(ReservationStateDependencies deps) : base(deps)
    {
    }

    public override ReservationStatusCode? Code => ReservationStatusCode.Confirmed;

    public override async Task<CancellationResult> CancelAsync(Reservation reservation, ReservationActor actor, string? reason, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        if (now >= reservation.EndTime)
        {
            throw new ClientException("Termin rezervacije je prošao, pa se ne može otkazati.");
        }

        reason = CancellationRules.ResolveReason(reservation, actor, reason);
        var byAdmin = CancellationRules.IsAdminCancellation(reservation, actor);

        var payment = await _deps.DbContext.Payments
            .FirstOrDefaultAsync(p => p.ReservationId == reservation.Id && p.Status == PaymentStatus.Succeeded, cancellationToken);
        var amountPaid = payment?.AmountReceived ?? payment?.Amount ?? 0m;
        var decision = _deps.RefundPolicy.Evaluate(amountPaid, reservation.StartTime, now, byAdmin);

        if (payment != null && decision.Amount > 0)
        {
            var refund = new Refund
            {
                Payment = payment,
                Reservation = reservation,
                Amount = decision.Amount,
                Percent = decision.Percent,
                Status = RefundStatus.Pending,
                Reason = reason,
                RequestedByUserId = actor.UserId ?? reservation.UserId
            };
            _deps.DbContext.Refunds.Add(refund);

            // If the provider refuses, the exception rolls back the whole transaction and the reservation stays Confirmed.
            var result = await _deps.PaymentGateway.RefundAsync(payment.StripePaymentIntentId, decision.Amount, $"refund-{payment.Id}", cancellationToken);
            refund.StripeRefundId = result.RefundId;
            if (result.Status == "succeeded")
            {
                refund.Status = RefundStatus.Succeeded;
                refund.ProcessedAt = now;
            }

            payment.Status = decision.Amount >= amountPaid ? PaymentStatus.Refunded : PaymentStatus.PartiallyRefunded;

            AddNotification(reservation, NotificationType.RefundIssued, "Povrat novca",
                $"Za rezervaciju {reservation.Code} vraćeno je {BsFormat.Money(decision.Amount)} ({decision.Percent}%). Novac stiže na karticu u roku od 5 do 10 radnih dana.");
            await Realtime.AdminNotifications.AddAsync(_deps.DbContext, NotificationType.RefundIssued, "Novi povrat novca",
                $"Rezervacija {reservation.Code}: vraćeno {BsFormat.Money(decision.Amount)} ({decision.Percent}%). Razlog: {reason}", reservation.Id, cancellationToken);
        }

        var refundText = decision.Amount > 0 ? $"Povrat: {BsFormat.Money(decision.Amount)}." : "Bez povrata novca.";
        await TransitionAsync(reservation, ReservationStatusCode.Cancelled, actor, reason,
            NotificationType.ReservationCancelled,
            "Rezervacija otkazana",
            $"Rezervacija {reservation.Code} je otkazana ({reason}). {refundText}",
            cancellationToken);

        return new CancellationResult(decision.Percent, decision.Amount);
    }

    public override async Task CompleteAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        if (reservation.EndTime > DateTime.UtcNow)
        {
            throw new ClientException("Rezervacija još traje.");
        }

        await TransitionAsync(reservation, ReservationStatusCode.Completed, ReservationActor.System, null,
            NotificationType.ReservationCompleted,
            "Rezervacija završena",
            $"Hvala što ste koristili ParkNow. Ocijenite parking za rezervaciju {reservation.Code} u narednih {_deps.Options.ReviewWindowDays} dana.",
            cancellationToken);
    }

    public override IReadOnlyList<string> GetAllowedActions(Reservation reservation, ReservationActionContext context)
        => (context.IsOwner || context.IsAdmin) && reservation.EndTime > context.Now
            ? new[] { ReservationActions.Cancel }
            : Array.Empty<string>();
}
