namespace ParkNow.Model.Requests;

/// <summary>
/// New reservation by the signed-in user. There is no price field: the server calculates it.
/// </summary>
public class ReservationInsertRequest
{
    public int ParkingSpotId { get; set; }

    public int VehicleId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    /// <summary>Set when booking one of the spots an event holds back.</summary>
    public int? EventId { get; set; }

    public string? PromoCode { get; set; }
}
