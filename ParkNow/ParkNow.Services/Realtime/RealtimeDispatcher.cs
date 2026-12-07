using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ParkNow.Model.Responses;
using ParkNow.Services.Database;

namespace ParkNow.Services.Realtime;

/// <summary>
/// Called by services after their transaction commits: sends the notifications saved in this request and
/// the matching live events. A push failure is logged and never undoes the committed change.
/// </summary>
public class RealtimeDispatcher
{
    private readonly ParkNowDbContext _dbContext;
    private readonly IRealtimeNotifier _notifier;
    private readonly IMapper _mapper;
    private readonly ILogger<RealtimeDispatcher> _logger;

    public RealtimeDispatcher(ParkNowDbContext dbContext, IRealtimeNotifier notifier, IMapper mapper, ILogger<RealtimeDispatcher> logger)
    {
        _dbContext = dbContext;
        _notifier = notifier;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task FlushNotificationsAsync(CancellationToken cancellationToken = default)
    {
        foreach (var notification in _dbContext.TakeSavedNotifications())
        {
            await SafeAsync(() => _notifier.NotificationAsync(notification.UserId, _mapper.Map<NotificationResponse>(notification), cancellationToken));
        }
    }

    /// <summary>Status, availability and dashboard events after a reservation transition, plus its notifications.</summary>
    public async Task ReservationChangedAsync(int reservationId, CancellationToken cancellationToken = default)
    {
        await FlushNotificationsAsync(cancellationToken);

        var change = await _dbContext.Reservations.AsNoTracking()
            .Where(r => r.Id == reservationId)
            .Select(r => new ReservationStatusChangedEvent
            {
                ReservationId = r.Id,
                Code = r.Code,
                UserId = r.UserId,
                ParkingId = r.ParkingSpot.ParkingId,
                StatusCode = r.Status.Code,
                StatusName = r.Status.Name,
                StatusColorHex = r.Status.ColorHex
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (change == null)
        {
            return;
        }

        var now = DateTime.UtcNow;
        change.ChangedAt = now;
        await SafeAsync(() => _notifier.ReservationStatusChangedAsync(change, cancellationToken));
        await SafeAsync(() => _notifier.ParkingAvailabilityChangedAsync(new ParkingAvailabilityChangedEvent { ParkingId = change.ParkingId, ChangedAt = now }, cancellationToken));
        await AdminDashboardAsync("reservation", cancellationToken);
    }

    public Task AdminDashboardAsync(string reason, CancellationToken cancellationToken = default)
        => SafeAsync(() => _notifier.AdminDashboardChangedAsync(new AdminDashboardChangedEvent { Reason = reason, ChangedAt = DateTime.UtcNow }, cancellationToken));

    private async Task SafeAsync(Func<Task> push)
    {
        try
        {
            await push();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Real-time push failed");
        }
    }
}
