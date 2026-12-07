using ParkNow.Model.Enums;

namespace ParkNow.Model.SearchObjects;

public class ReservationSearch : BaseSearchObject
{
    /// <summary>Reservation code or licence plate.</summary>
    public string? FTS { get; set; }

    /// <summary>Reservations that end after this time (UTC).</summary>
    public DateTime? DateFrom { get; set; }

    /// <summary>Reservations that start before this time (UTC).</summary>
    public DateTime? DateTo { get; set; }

    public int? CityId { get; set; }

    public int? ZoneId { get; set; }

    public int? ParkingId { get; set; }

    public ReservationStatusCode? Status { get; set; }

    public string? LicensePlate { get; set; }

    /// <summary>Admin only; a regular user always gets their own reservations.</summary>
    public int? UserId { get; set; }

    /// <summary>true: Pending or Confirmed that have not ended; false: finished, cancelled or past.</summary>
    public bool? IsActive { get; set; }
}
