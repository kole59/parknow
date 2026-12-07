namespace ParkNow.Model.SearchObjects;

/// <summary>
/// Period of a PDF report in local (Sarajevo) dates, both days included.
/// Without dates the report covers the current month. The period can be at most one year.
/// </summary>
public class ReportPeriodFilter
{
    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }
}

public class ReservationsByParkingReportFilter : ReportPeriodFilter
{
    public int? CityId { get; set; }

    public int? ZoneId { get; set; }

    public int? StatusId { get; set; }
}

public enum RevenueGrouping
{
    Parking = 1,
    Zone = 2
}

public class RevenueReportFilter : ReportPeriodFilter
{
    public RevenueGrouping GroupBy { get; set; } = RevenueGrouping.Parking;
}

public class OccupancyReportFilter : ReportPeriodFilter
{
    public int? CityId { get; set; }

    public int? ParkingId { get; set; }
}

public enum CancelledBy
{
    User = 1,
    Admin = 2
}

public class RefundsReportFilter : ReportPeriodFilter
{
    public CancelledBy? CancelledBy { get; set; }
}
