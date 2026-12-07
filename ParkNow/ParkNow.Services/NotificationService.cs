using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services.Database;

namespace ParkNow.Services;

public class NotificationService : BaseReadService<Notification, NotificationResponse, NotificationSearch>, INotificationService
{
    private readonly IAuthenticatedUserAccessor _currentUser;

    public NotificationService(ParkNowDbContext dbContext, IMapper mapper, IAuthenticatedUserAccessor currentUser)
        : base(dbContext, mapper)
    {
        _currentUser = currentUser;
    }

    protected override string EntityDisplayName => "Notifikacija";

    protected override IReadOnlyCollection<string> AllowedSortColumns => new[] { "CreatedAt" };

    protected override string DefaultSort => "CreatedAt desc";

    private IQueryable<Notification> Own(IQueryable<Notification> query) => query.Where(n => n.UserId == _currentUser.GetRequiredUserId());

    protected override IQueryable<Notification> IncludeDetails(IQueryable<Notification> query) => Own(query);

    protected override IQueryable<Notification> ApplyFilters(IQueryable<Notification> query, NotificationSearch search)
    {
        query = Own(query);
        if (search.IsRead.HasValue) query = query.Where(n => n.IsRead == search.IsRead);
        if (search.Type.HasValue) query = query.Where(n => n.Type == search.Type);
        return query;
    }

    public Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default)
        => Own(_dbContext.Notifications).CountAsync(n => !n.IsRead, cancellationToken);

    public async Task<NotificationResponse> MarkAsReadAsync(int id, CancellationToken cancellationToken = default)
    {
        var notification = await Own(_dbContext.Notifications).FirstOrDefaultAsync(n => n.Id == id, cancellationToken)
            ?? throw new NotFoundException("Notifikacija nije pronađena.");
        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return _mapper.Map<NotificationResponse>(notification);
    }

    public async Task<int> MarkAllAsReadAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var unread = await Own(_dbContext.Notifications).Where(n => !n.IsRead).ToListAsync(cancellationToken);
        foreach (var notification in unread)
        {
            notification.IsRead = true;
            notification.ReadAt = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return unread.Count;
    }
}
