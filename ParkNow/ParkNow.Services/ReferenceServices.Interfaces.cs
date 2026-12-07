using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

public interface ICityService : IBaseCRUDService<CityResponse, CitySearch, CityUpsertRequest, CityUpsertRequest>
{
}

public interface IZoneService : IBaseCRUDService<ZoneResponse, ZoneSearch, ZoneUpsertRequest, ZoneUpsertRequest>
{
}

public interface IVehicleTypeService : IBaseCRUDService<VehicleTypeResponse, VehicleTypeSearch, VehicleTypeUpsertRequest, VehicleTypeUpsertRequest>
{
}

public interface IReservationStatusService
    : IBaseCRUDService<ReservationStatusResponse, ReservationStatusSearch, ReservationStatusInsertRequest, ReservationStatusUpdateRequest>
{
}

public interface ISubscriptionPlanService
    : IBaseCRUDService<SubscriptionPlanResponse, SubscriptionPlanSearch, SubscriptionPlanUpsertRequest, SubscriptionPlanUpsertRequest>
{
}

public interface IFavoriteService : IBaseReadService<FavoriteResponse, FavoriteSearch>
{
    Task<FavoriteResponse> AddAsync(FavoriteInsertRequest request, CancellationToken cancellationToken = default);

    Task RemoveAsync(int id, CancellationToken cancellationToken = default);

    Task RemoveByParkingAsync(int parkingId, CancellationToken cancellationToken = default);
}
