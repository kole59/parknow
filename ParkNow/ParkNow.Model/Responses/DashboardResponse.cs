using ParkNow.Model.Enums;

namespace ParkNow.Model.Responses;

/// <summary>Admin dashboard: cards, top 5 parkings, last 10 reservations and a 14-day trend.</summary>
public class DashboardResponse
{
    /// <summary>Reservations starting today (local date), without cancelled ones.</summary>
    public int ReservationsToday { get; set; }

    /// <summary>Confirmed stays in progress right now.</summary>
    public int ActiveNow { get; set; }

    /// <summary>Reservations waiting for payment.</summary>
    public int PendingPayment { get; set; }

    /// <summary>Paid this month minus refunds this month (local month).</summary>
    public decimal RevenueThisMonth { get; set; }

    /// <summary>Active stays / active spots, in percent.</summary>
    public double OccupancyNowPercent { get; set; }

    public int ActiveSpots { get; set; }

    public List<DashboardTopParking> TopParkings { get; set; } = new();

    public List<DashboardReservation> LatestReservations { get; set; } = new();

    public List<DashboardDayCount> ReservationsByDay { get; set; } = new();
}

public class DashboardTopParking
{
    public int ParkingId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string CityName { get; set; } = string.Empty;

    /// <summary>Confirmed and completed reservations in the last 30 days.</summary>
    public int Reservations { get; set; }

    public double? AverageRating { get; set; }
}

public class DashboardReservation
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string UserFullName { get; set; } = string.Empty;

    public string ParkingName { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public ReservationStatusCode StatusCode { get; set; }

    public string StatusName { get; set; } = string.Empty;

    public string StatusColorHex { get; set; } = string.Empty;

    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class DashboardDayCount
{
    /// <summary>Local date.</summary>
    public DateOnly Date { get; set; }

    public int Count { get; set; }
}
