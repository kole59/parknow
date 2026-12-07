using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>Notifications of the signed-in user. New ones also arrive live through /hubs/notifications.</summary>
public class NotificationsController : BaseReadController<NotificationResponse, NotificationSearch, INotificationService>
{
    public NotificationsController(INotificationService service) : base(service)
    {
    }

    [HttpGet("UnreadCount")]
    public Task<int> GetUnreadCount(CancellationToken cancellationToken)
        => _service.GetUnreadCountAsync(cancellationToken);

    [HttpPut("{id:int}/MarkAsRead")]
    public Task<NotificationResponse> MarkAsRead(int id, CancellationToken cancellationToken)
        => _service.MarkAsReadAsync(id, cancellationToken);

    [HttpPut("MarkAllAsRead")]
    public Task<int> MarkAllAsRead(CancellationToken cancellationToken)
        => _service.MarkAllAsReadAsync(cancellationToken);
}
