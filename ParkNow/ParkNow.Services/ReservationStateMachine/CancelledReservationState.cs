using ParkNow.Model.Enums;

namespace ParkNow.Services.ReservationStateMachine;

/// <summary>Final state: no actions.</summary>
public class CancelledReservationState : BaseReservationState
{
    public CancelledReservationState(ReservationStateDependencies deps) : base(deps)
    {
    }

    public override ReservationStatusCode? Code => ReservationStatusCode.Cancelled;
}
