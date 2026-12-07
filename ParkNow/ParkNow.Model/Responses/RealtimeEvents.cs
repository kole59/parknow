using ParkNow.Model.Enums;

namespace ParkNow.Model.Responses;

public class ReservationStatusChangedEvent
{
    public int ReservationId { get; set; }

    public string Code { get; set; } = string.Empty;

    public int UserId { get; set; }

    public int ParkingId { get; set; }

    public ReservationStatusCode StatusCode { get; set; }

    public string StatusName { get; set; } = string.Empty;

    public string StatusColorHex { get; set; } = string.Empty;

    public DateTime ChangedAt { get; set; }
}

public class ParkingAvailabilityChangedEvent
{
    public int ParkingId { get; set; }

    public DateTime ChangedAt { get; set; }
}

public class AdminDashboardChangedEvent
{
    /// <summary>reservation, payment, refund, paymentFailed</summary>
    public string Reason { get; set; } = string.Empty;

    public DateTime ChangedAt { get; set; }
}
