using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Favourite parkings of the signed-in user (the heart button in the mobile app).
/// </summary>
public class FavoritesController : BaseReadController<FavoriteResponse, FavoriteSearch, IFavoriteService>
{
    public FavoritesController(IFavoriteService service) : base(service)
    {
    }

    [HttpPost]
    public Task<FavoriteResponse> Add([FromBody] FavoriteInsertRequest request, CancellationToken cancellationToken)
        => _service.AddAsync(request, cancellationToken);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remove(int id, CancellationToken cancellationToken)
    {
        await _service.RemoveAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpDelete("Parking/{parkingId:int}")]
    public async Task<IActionResult> RemoveByParking(int parkingId, CancellationToken cancellationToken)
    {
        await _service.RemoveByParkingAsync(parkingId, cancellationToken);
        return NoContent();
    }
}
