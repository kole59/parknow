using ParkNow.Model.Enums;

namespace ParkNow.Model.SearchObjects;

public class NotificationSearch : BaseSearchObject
{
    public bool? IsRead { get; set; }

    public NotificationType? Type { get; set; }
}
