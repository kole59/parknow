using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

public interface IParkingService : IBaseCRUDService<ParkingResponse, ParkingSearch, ParkingUpsertRequest, ParkingUpsertRequest>
{
    Task<AvailableSpotsResponse> GetAvailableSpotsAsync(int parkingId, DateTime fromUtc, DateTime toUtc, int? vehicleTypeId, CancellationToken cancellationToken = default);

    Task<PriceEstimateResponse> EstimatePriceAsync(int parkingId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);
}

public interface IParkingImageService
{
    Task<List<ParkingImageResponse>> GetByParkingAsync(int parkingId, CancellationToken cancellationToken = default);

    Task<(byte[] Content, string MimeType)> GetContentAsync(int id, CancellationToken cancellationToken = default);

    Task<ParkingImageResponse> UploadAsync(int parkingId, byte[] content, CancellationToken cancellationToken = default);

    Task<ParkingImageResponse> SetCoverAsync(int id, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IParkingSpotService : IBaseCRUDService<ParkingSpotResponse, ParkingSpotSearch, ParkingSpotInsertRequest, ParkingSpotUpdateRequest>
{
    Task<List<ParkingSpotResponse>> GenerateAsync(ParkingSpotGenerateRequest request, CancellationToken cancellationToken = default);
}

public interface ITariffService : IBaseCRUDService<TariffResponse, TariffSearch, TariffUpsertRequest, TariffUpsertRequest>
{
}

public interface IVehicleService : IBaseCRUDService<VehicleResponse, VehicleSearch, VehicleUpsertRequest, VehicleUpsertRequest>
{
}
