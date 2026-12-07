using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Services.Database;

namespace ParkNow.Services.ReservationStateMachine;

/// <summary>Final state. The owner can review the parking for ReviewWindowDays after the end.</summary>
public class CompletedReservationState : BaseReservationState
{
    public CompletedReservationState(ReservationStateDependencies deps) : base(deps)
    {
    }

    public override ReservationStatusCode? Code => ReservationStatusCode.Completed;

    public override IReadOnlyList<string> GetAllowedActions(Reservation reservation, ReservationActionContext context)
        => context.IsOwner && !context.HasReview && context.Now <= reservation.EndTime.AddDays(_deps.Options.ReviewWindowDays)
            ? new[] { ReservationActions.Review }
            : Array.Empty<string>();
}
