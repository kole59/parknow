namespace ParkNow.Services.ReservationStateMachine;

/// <summary>
/// Who triggers a transition. UserId is null for automatic changes (expiry, completion), shown as "Sistem" in the audit log.
/// </summary>
public record ReservationActor(int? UserId, bool IsAdmin)
{
    public static readonly ReservationActor System = new(null, false);
}

/// <summary>Data a state needs to decide which actions the current user may see.</summary>
public record ReservationActionContext(bool IsOwner, bool IsAdmin, bool IsPaid, bool HasReview, DateTime Now);

/// <summary>Result of a cancellation: refund details for the response and the e-mail.</summary>
public record CancellationResult(int RefundPercent, decimal RefundAmount);
