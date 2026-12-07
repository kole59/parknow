using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

public class ParkingSpotsController
    : AdminWriteCRUDController<ParkingSpotResponse, ParkingSpotSearch, ParkingSpotInsertRequest, ParkingSpotUpdateRequest, IParkingSpotService>
{
    public ParkingSpotsController(IParkingSpotService service) : base(service)
    {
    }

    /// <summary>Adds many spots at once, e.g. C01..C20.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPost("Generate")]
    public Task<List<ParkingSpotResponse>> Generate([FromBody] ParkingSpotGenerateRequest request, CancellationToken cancellationToken)
        => _service.GenerateAsync(request, cancellationToken);
}
