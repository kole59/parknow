using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

/// <summary>Notifications of the signed-in user only (admins too see just their own inbox).</summary>
public interface INotificationService : IBaseReadService<NotificationResponse, NotificationSearch>
{
    Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default);

    Task<NotificationResponse> MarkAsReadAsync(int id, CancellationToken cancellationToken = default);

    Task<int> MarkAllAsReadAsync(CancellationToken cancellationToken = default);
}

public interface IAnnouncementService : IBaseCRUDService<AnnouncementResponse, AnnouncementSearch, AnnouncementUpsertRequest, AnnouncementUpsertRequest>
{
    Task<(byte[] Content, string MimeType)> GetImageAsync(int id, CancellationToken cancellationToken = default);

    Task<AnnouncementResponse> SetImageAsync(int id, byte[] content, CancellationToken cancellationToken = default);

    Task<AnnouncementResponse> RemoveImageAsync(int id, CancellationToken cancellationToken = default);
}
