using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Model.Enums;
using ParkNow.Services.Database;

namespace ParkNow.Services.Realtime;

/// <summary>Adds the same notification for every active admin (desktop inbox: refunds, failed payments).</summary>
public static class AdminNotifications
{
    public static async Task AddAsync(ParkNowDbContext dbContext, NotificationType type, string title, string body, int? reservationId, CancellationToken cancellationToken)
    {
        var adminIds = await dbContext.Users
            .Where(u => u.IsActive && u.UserRoles.Any(ur => ur.Role.Name == Roles.Admin))
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        foreach (var adminId in adminIds)
        {
            dbContext.Notifications.Add(new Notification
            {
                UserId = adminId,
                ReservationId = reservationId,
                Type = type,
                Title = title,
                Body = body
            });
        }
    }
}
