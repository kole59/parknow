using Microsoft.Extensions.Options;
using ParkNow.Services;
using ParkNow.Services.Options;

namespace ParkNow.WebAPI.BackgroundServices;

/// <summary>
/// Runs every Reservations__LifecycleIntervalSeconds: expires unpaid reservations after the payment deadline,
/// completes paid ones after their end time, sends the "ending soon" notification and expires subscriptions.
/// Each reservation changes in its own transaction through the state machine, with an audit row.
/// </summary>
public class ReservationLifecycleService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReservationLifecycleService> _logger;
    private readonly TimeSpan _interval;

    public ReservationLifecycleService(IServiceScopeFactory scopeFactory, IOptions<ReservationOptions> options, ILogger<ReservationLifecycleService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _interval = TimeSpan.FromSeconds(Math.Max(10, options.Value.LifecycleIntervalSeconds));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_interval);
        do
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Reservation lifecycle run failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        // Separate scopes, so a failure in one step leaves a clean DbContext for the next.
        var expired = await RunAsync((s, ct) => s.ExpireOverdueAsync(ct), cancellationToken);
        var completed = await RunAsync((s, ct) => s.CompleteFinishedAsync(ct), cancellationToken);
        var endingSoon = await RunAsync((s, ct) => s.NotifyEndingSoonAsync(ct), cancellationToken);
        using (var scope = _scopeFactory.CreateScope())
        {
            var subscriptions = await scope.ServiceProvider.GetRequiredService<ISubscriptionService>().ExpireAsync(cancellationToken);
            if (subscriptions > 0)
            {
                _logger.LogInformation("Subscriptions expired: {Count}", subscriptions);
            }
        }

        if (expired + completed + endingSoon > 0)
        {
            _logger.LogInformation("Reservation lifecycle: {Expired} expired, {Completed} completed, {EndingSoon} ending-soon notifications",
                expired, completed, endingSoon);
        }
    }

    private async Task<int> RunAsync(Func<IReservationService, CancellationToken, Task<int>> step, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        return await step(scope.ServiceProvider.GetRequiredService<IReservationService>(), cancellationToken);
    }
}
