using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;
using ParkNow.Services.Images;

namespace ParkNow.WebAPI.Controllers;

/// <summary>Events: every signed-in user can browse them, only an admin can change them.</summary>
public class EventsController : AdminWriteCRUDController<EventResponse, EventSearch, EventUpsertRequest, EventUpsertRequest, IEventService>
{
    public EventsController(IEventService service) : base(service)
    {
    }

    [HttpGet("{id:int}/Image")]
    [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> GetImage(int id, CancellationToken cancellationToken)
    {
        var image = await _service.GetImageAsync(id, cancellationToken);
        return File(image.Content, image.MimeType);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:int}/Image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ImageContent.MaxParkingImageBytes + 64 * 1024)]
    public async Task<EventResponse> SetImage(int id, IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            throw new ClientException("Odaberite sliku.");
        }

        using var memory = new MemoryStream();
        await file.CopyToAsync(memory, cancellationToken);
        return await _service.SetImageAsync(id, memory.ToArray(), cancellationToken);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}/Image")]
    public Task<EventResponse> RemoveImage(int id, CancellationToken cancellationToken)
        => _service.RemoveImageAsync(id, cancellationToken);
}
