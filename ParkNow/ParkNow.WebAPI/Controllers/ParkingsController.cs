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

public class ParkingsController : AdminWriteCRUDController<ParkingResponse, ParkingSearch, ParkingUpsertRequest, ParkingUpsertRequest, IParkingService>
{
    private readonly IParkingImageService _imageService;

    public ParkingsController(IParkingService service, IParkingImageService imageService) : base(service)
    {
        _imageService = imageService;
    }

    /// <summary>Free spots in the period (UTC), optionally for one vehicle type.</summary>
    [HttpGet("{id:int}/AvailableSpots")]
    public Task<AvailableSpotsResponse> GetAvailableSpots(int id, [FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] int? vehicleTypeId, CancellationToken cancellationToken)
        => _service.GetAvailableSpotsAsync(id, from, to, vehicleTypeId, cancellationToken);

    /// <summary>Price before discounts with a breakdown by tariff.</summary>
    [HttpGet("{id:int}/PriceEstimate")]
    public Task<PriceEstimateResponse> GetPriceEstimate(int id, [FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken cancellationToken)
        => _service.EstimatePriceAsync(id, from, to, cancellationToken);

    [HttpGet("{id:int}/Images")]
    public Task<List<ParkingImageResponse>> GetImages(int id, CancellationToken cancellationToken)
        => _imageService.GetByParkingAsync(id, cancellationToken);

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("{id:int}/Images")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ImageContent.MaxParkingImageBytes + 64 * 1024)]
    public async Task<ParkingImageResponse> UploadImage(int id, IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            throw new ClientException("Odaberite sliku.");
        }

        using var memory = new MemoryStream();
        await file.CopyToAsync(memory, cancellationToken);
        return await _imageService.UploadAsync(id, memory.ToArray(), cancellationToken);
    }
}
