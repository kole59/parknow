using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Recommender;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// "Preporučeno za vas" on the home screen and suggestions when the chosen parking is full.
/// The user comes from the JWT, so history is always the caller's own.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize]
public class ParkingRecommendationController : ControllerBase
{
    private readonly IParkingRecommendationService _service;

    public ParkingRecommendationController(IParkingRecommendationService service)
    {
        _service = service;
    }

    [HttpGet]
    public Task<List<ParkingRecommendationResponse>> Get([FromQuery] ParkingRecommendationSearch search, CancellationToken cancellationToken)
        => _service.RecommendAsync(search, cancellationToken);
}
