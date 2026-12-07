namespace ParkNow.Model.Requests;

/// <summary>
/// Price preview before booking. The price itself is always calculated on the server.
/// </summary>
public class ReservationQuoteRequest
{
    public int ParkingId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int? EventId { get; set; }

    public string? PromoCode { get; set; }
}
