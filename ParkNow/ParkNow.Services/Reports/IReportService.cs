using ParkNow.Model.SearchObjects;

namespace ParkNow.Services.Reports;

/// <summary>The four admin PDF reports. Each returns the PDF bytes and a file name.</summary>
public interface IReportService
{
    Task<ReportFile> ReservationsByParkingAsync(ReservationsByParkingReportFilter filter, CancellationToken cancellationToken = default);

    Task<ReportFile> RevenueAsync(RevenueReportFilter filter, CancellationToken cancellationToken = default);

    Task<ReportFile> OccupancyAsync(OccupancyReportFilter filter, CancellationToken cancellationToken = default);

    Task<ReportFile> RefundsAsync(RefundsReportFilter filter, CancellationToken cancellationToken = default);
}
