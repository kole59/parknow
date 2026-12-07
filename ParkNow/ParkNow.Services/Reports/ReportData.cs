namespace ParkNow.Services.Reports;

// Plain data passed from ReportService queries to the PDF documents.

public sealed record ReportFile(byte[] Content, string FileName)
{
    public const string ContentType = "application/pdf";
}

public sealed record ReportHeader(string Title, ReportPeriod Period, IReadOnlyList<string> Filters);

public sealed record ReservationsByParkingRow(string Parking, string City, string Zone, int Pending, int Confirmed, int Completed, int Cancelled)
{
    public int Total => Pending + Confirmed + Completed + Cancelled;
}

public sealed record RevenueRow(string Name, decimal Received, decimal Refunded)
{
    public decimal Net => Received - Refunded;
}

public sealed record MonthValue(string Label, decimal Value);

public sealed record RevenueReportData(IReadOnlyList<RevenueRow> Rows, RevenueRow Subscriptions, IReadOnlyList<MonthValue> ByMonth);

public sealed record OccupancyRow(string Parking, string City, int Spots, double AvailableHours, double ReservedHours)
{
    public double Percent => AvailableHours <= 0 ? 0 : ReservedHours / AvailableHours * 100;
}

public sealed record RefundRow(DateTime CreatedAt, string ReservationCode, string User, string Parking, decimal Amount, int Percent, string CancelledBy, string Status, string Reason, bool Succeeded);
