using ParkNow.Model.Enums;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Services.Database;

namespace ParkNow.Services.ReservationStateMachine;

/// <summary>
/// Reservation state machine, following the ProductStateMachine pattern from the reference project.
/// Each state overrides only the actions it allows; everything else ends here with a ClientException (HTTP 400).
/// States change the tracked entities only; ReservationService wraps each call in one transaction and saves.
/// </summary>
public abstract class BaseReservationState
{
    protected readonly ReservationStateDependencies _deps;

    protected BaseReservationState(ReservationStateDependencies deps)
    {
        _deps = deps;
    }

    /// <summary>Null for the Initial state (reservation not created yet).</summary>
    public abstract ReservationStatusCode? Code { get; }

    public virtual Task<Reservation> InsertAsync(ReservationInsertRequest request, int userId, CancellationToken cancellationToken)
        => throw new ClientException("Rezervacija je već kreirana.");

    /// <summary>Server only: called after the payment provider confirms the payment.</summary>
    public virtual Task ConfirmPaymentAsync(Reservation reservation, CancellationToken cancellationToken)
        => throw NotAllowed(reservation, "potvrditi");

    public virtual Task<CancellationResult> CancelAsync(Reservation reservation, ReservationActor actor, string? reason, CancellationToken cancellationToken)
        => throw NotAllowed(reservation, "otkazati");

    /// <summary>Lifecycle job: payment deadline passed.</summary>
    public virtual Task ExpireAsync(Reservation reservation, CancellationToken cancellationToken)
        => throw NotAllowed(reservation, "označiti kao isteklu");

    /// <summary>Lifecycle job: end time passed.</summary>
    public virtual Task CompleteAsync(Reservation reservation, CancellationToken cancellationToken)
        => throw NotAllowed(reservation, "završiti");

    public virtual IReadOnlyList<string> GetAllowedActions(Reservation reservation, ReservationActionContext context)
        => Array.Empty<string>();

    protected static ClientException NotAllowed(Reservation reservation, string action)
        => new($"Rezervacija u statusu {reservation.Status?.Name ?? reservation.StatusId.ToString()} se ne može {action}.");

    /// <summary>
    /// Changes the status, writes the audit row and the owner's notification. Saved by the caller in one SaveChanges.
    /// </summary>
    protected async Task TransitionAsync(
        Reservation reservation,
        ReservationStatusCode to,
        ReservationActor actor,
        string? reason,
        NotificationType notificationType,
        string title,
        string body,
        CancellationToken cancellationToken)
    {
        var fromStatusId = reservation.StatusId == 0 ? (int?)null : reservation.StatusId;
        var status = await _deps.GetStatusAsync(to, cancellationToken);
        reservation.Status = status;
        reservation.StatusId = status.Id;

        _deps.DbContext.ReservationAuditLogs.Add(new ReservationAuditLog
        {
            Reservation = reservation,
            FromStatusId = fromStatusId,
            ToStatusId = status.Id,
            ChangedByUserId = actor.UserId,
            ChangedAt = DateTime.UtcNow,
            Reason = reason
        });

        AddNotification(reservation, notificationType, title, body);
    }

    protected void AddNotification(Reservation reservation, NotificationType type, string title, string body)
    {
        _deps.DbContext.Notifications.Add(new Notification
        {
            UserId = reservation.UserId,
            Reservation = reservation,
            Type = type,
            Title = title,
            Body = body
        });
    }

    protected static string LocalFormat(DateTime utc) => Pricing.LocalTime.ToLocal(utc).ToString("dd.MM.yyyy. HH:mm");
}
