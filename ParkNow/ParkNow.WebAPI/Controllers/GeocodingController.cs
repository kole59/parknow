using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.Responses;
using ParkNow.Services.Geocoding;

namespace ParkNow.WebAPI.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("[controller]")]
public class GeocodingController : ControllerBase
{
    private readonly IGeocodingService _service;

    public GeocodingController(IGeocodingService service)
    {
        _service = service;
    }

    /// <summary>Finds coordinates for an address in BiH (desktop "pick location" dialog).</summary>
    [HttpGet("Search")]
    public Task<List<GeocodingResultResponse>> Search([FromQuery] string query, CancellationToken cancellationToken)
        => _service.SearchAsync(query, cancellationToken);
}
