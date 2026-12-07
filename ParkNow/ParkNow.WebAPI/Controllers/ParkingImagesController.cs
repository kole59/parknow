using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.Responses;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Image bytes are served as files (cached by the client) instead of base64 inside JSON.
/// </summary>
[ApiController]
[Authorize]
[Route("[controller]")]
public class ParkingImagesController : ControllerBase
{
    private readonly IParkingImageService _service;

    public ParkingImagesController(IParkingImageService service)
    {
        _service = service;
    }

    [HttpGet("{id:int}")]
    [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var image = await _service.GetContentAsync(id, cancellationToken);
        return File(image.Content, image.MimeType);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:int}/Cover")]
    public Task<ParkingImageResponse> SetCover(int id, CancellationToken cancellationToken)
        => _service.SetCoverAsync(id, cancellationToken);

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
