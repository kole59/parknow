using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Constants;
using ParkNow.Services.Database;
using ParkNow.WebAPI.Services.AccessManager;

namespace ParkNow.WebAPI.Hubs;

/// <summary>
/// Real-time channel for both apps (/hubs/notifications). The server pushes; the only client call is
/// WatchReservation, which checks that the caller owns the reservation or is an admin before joining its group.
/// </summary>
[Authorize]
public class NotificationHub : Hub
{
    private readonly ParkNowDbContext _dbContext;
    private readonly ILogger<NotificationHub> _logger;

    public NotificationHub(ParkNowDbContext dbContext, ILogger<NotificationHub> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        if (Context.User?.IsInRole(Roles.Admin) == true)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, HubEvents.AdminsGroup);
        }

        _logger.LogInformation("Hub connected: user {UserId}", Context.UserIdentifier);
        await base.OnConnectedAsync();
    }

    public async Task WatchReservation(int reservationId)
    {
        var userId = int.TryParse(Context.UserIdentifier, out var id) ? id : 0;
        var isAdmin = Context.User?.IsInRole(Roles.Admin) == true;
        var allowed = isAdmin || await _dbContext.Reservations.AnyAsync(r => r.Id == reservationId && r.UserId == userId, Context.ConnectionAborted);
        if (!allowed)
        {
            throw new HubException("Rezervacija nije pronađena.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, HubEvents.ReservationGroup(reservationId));
    }

    public Task UnwatchReservation(int reservationId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, HubEvents.ReservationGroup(reservationId));
}

/// <summary>Maps a connection to the user id claim, so the server can send with Clients.User(id).</summary>
public class ClaimUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection) => connection.User?.FindFirst(ClaimNames.Id)?.Value;
}
