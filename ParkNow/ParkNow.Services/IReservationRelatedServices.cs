using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

public interface IPromoCodeService : IBaseCRUDService<PromoCodeResponse, PromoCodeSearch, PromoCodeUpsertRequest, PromoCodeUpsertRequest>
{
}

public interface IEventService : IBaseCRUDService<EventResponse, EventSearch, EventUpsertRequest, EventUpsertRequest>
{
    Task<(byte[] Content, string MimeType)> GetImageAsync(int id, CancellationToken cancellationToken = default);

    Task<EventResponse> SetImageAsync(int id, byte[] content, CancellationToken cancellationToken = default);

    Task<EventResponse> RemoveImageAsync(int id, CancellationToken cancellationToken = default);
}
