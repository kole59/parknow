using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

public class CitiesController : AdminWriteCRUDController<CityResponse, CitySearch, CityUpsertRequest, CityUpsertRequest, ICityService>
{
    public CitiesController(ICityService service) : base(service)
    {
    }

    /// <summary>
    /// Public so the mobile registration form can show the city dropdown before sign-in.
    /// </summary>
    [AllowAnonymous]
    public override Task<PageResult<CityResponse>> GetAll([FromQuery] CitySearch? search, CancellationToken cancellationToken)
        => base.GetAll(search, cancellationToken);
}

public class ZonesController : AdminWriteCRUDController<ZoneResponse, ZoneSearch, ZoneUpsertRequest, ZoneUpsertRequest, IZoneService>
{
    public ZonesController(IZoneService service) : base(service)
    {
    }
}

public class VehicleTypesController
    : AdminWriteCRUDController<VehicleTypeResponse, VehicleTypeSearch, VehicleTypeUpsertRequest, VehicleTypeUpsertRequest, IVehicleTypeService>
{
    public VehicleTypesController(IVehicleTypeService service) : base(service)
    {
    }
}

public class ReservationStatusesController
    : AdminWriteCRUDController<ReservationStatusResponse, ReservationStatusSearch, ReservationStatusInsertRequest, ReservationStatusUpdateRequest, IReservationStatusService>
{
    public ReservationStatusesController(IReservationStatusService service) : base(service)
    {
    }
}

public class SubscriptionPlansController
    : AdminWriteCRUDController<SubscriptionPlanResponse, SubscriptionPlanSearch, SubscriptionPlanUpsertRequest, SubscriptionPlanUpsertRequest, ISubscriptionPlanService>
{
    public SubscriptionPlansController(ISubscriptionPlanService service) : base(service)
    {
    }
}
