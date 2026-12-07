using ParkNow.Model.Responses;

namespace ParkNow.Services.Reports;

public interface IDashboardService
{
    Task<DashboardResponse> GetAsync(CancellationToken cancellationToken = default);
}
