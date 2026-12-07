namespace ParkNow.Model.Constants;

/// <summary>
/// Actions the client may offer for a reservation (ReservationResponse.AllowedActions).
/// The server decides; the apps only show or hide buttons.
/// </summary>
public static class ReservationActions
{
    public const string Pay = "Pay";
    public const string Cancel = "Cancel";
    public const string Review = "Review";
}
