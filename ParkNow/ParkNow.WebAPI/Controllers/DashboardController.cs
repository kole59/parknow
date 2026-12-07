using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.Responses;
using ParkNow.Services.Reports;

namespace ParkNow.WebAPI.Controllers;

/// <summary>Admin dashboard numbers for the desktop app.</summary>
[ApiController]
[Route("[controller]")]
[Authorize(Roles = Roles.Admin)]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet]
    public Task<DashboardResponse> Get(CancellationToken cancellationToken) => _service.GetAsync(cancellationToken);
}
