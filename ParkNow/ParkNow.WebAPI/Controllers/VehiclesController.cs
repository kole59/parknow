using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Vehicles of the signed-in user; the owner always comes from the token.
/// </summary>
public class VehiclesController : BaseCRUDController<VehicleResponse, VehicleSearch, VehicleUpsertRequest, VehicleUpsertRequest, IVehicleService>
{
    public VehiclesController(IVehicleService service) : base(service)
    {
    }
}
