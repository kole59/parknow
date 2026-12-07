namespace ParkNow.Model.Enums;

/// <summary>
/// System code of a reservation status. Matches ReservationStatus.Code and the state machine states.
/// </summary>
public enum ReservationStatusCode
{
    Pending = 1,
    Confirmed = 2,
    Completed = 3,
    Cancelled = 4
}
