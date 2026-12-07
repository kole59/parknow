namespace ParkNow.Model.Requests;

public class ReservationCancelRequest
{
    /// <summary>Required when an admin cancels, optional for the owner.</summary>
    public string? Reason { get; set; }
}
