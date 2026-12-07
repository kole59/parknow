using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Reports;

namespace ParkNow.WebAPI.Controllers;

/// <summary>Admin PDF reports. The controller only passes the filter on and returns the file.</summary>
[ApiController]
[Route("[controller]")]
[Authorize(Roles = Roles.Admin)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service)
    {
        _service = service;
    }

    [HttpGet("ReservationsByParking")]
    public async Task<IActionResult> ReservationsByParking([FromQuery] ReservationsByParkingReportFilter filter, CancellationToken cancellationToken)
        => Pdf(await _service.ReservationsByParkingAsync(filter, cancellationToken));

    [HttpGet("Revenue")]
    public async Task<IActionResult> Revenue([FromQuery] RevenueReportFilter filter, CancellationToken cancellationToken)
        => Pdf(await _service.RevenueAsync(filter, cancellationToken));

    [HttpGet("Occupancy")]
    public async Task<IActionResult> Occupancy([FromQuery] OccupancyReportFilter filter, CancellationToken cancellationToken)
        => Pdf(await _service.OccupancyAsync(filter, cancellationToken));

    [HttpGet("Refunds")]
    public async Task<IActionResult> Refunds([FromQuery] RefundsReportFilter filter, CancellationToken cancellationToken)
        => Pdf(await _service.RefundsAsync(filter, cancellationToken));

    private FileContentResult Pdf(ReportFile file) => File(file.Content, ReportFile.ContentType, file.FileName);
}
