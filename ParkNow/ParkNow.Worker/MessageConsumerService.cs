using EasyNetQ;

namespace ParkNow.Worker;

/// <summary>
/// Long-running consumer for messages published by the API. Waits for the broker with
/// exponential backoff so the container does not crash when RabbitMQ starts later.
/// Message subscriptions are registered in <see cref="SubscribeAsync"/>.
/// </summary>
public class MessageConsumerService : BackgroundService
{
    private const string SubscriptionId = "parknow-worker";
    private static readonly TimeSpan MaxBackoff = TimeSpan.FromSeconds(30);

    private readonly IBus _bus;
    private readonly ILogger<MessageConsumerService> _logger;

    public MessageConsumerService(IBus bus, ILogger<MessageConsumerService> logger)
    {
        _bus = bus;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await WaitForBrokerAsync(stoppingToken);
        await SubscribeAsync(stoppingToken);

        _logger.LogInformation("ParkNow Worker is listening for messages ({SubscriptionId})", SubscriptionId);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private Task SubscribeAsync(CancellationToken stoppingToken)
    {
        // Handlers for e-mail messages are added together with the messages (phase 8).
        return Task.CompletedTask;
    }

    private async Task WaitForBrokerAsync(CancellationToken stoppingToken)
    {
        var delay = TimeSpan.FromSeconds(1);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await _bus.Advanced.ExchangeDeclarePassiveAsync("amq.direct", stoppingToken);
                _logger.LogInformation("Connected to RabbitMQ");
                return;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning("RabbitMQ is not reachable yet ({Error}). Retrying in {Delay} s", ex.Message, delay.TotalSeconds);
                await Task.Delay(delay, stoppingToken);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, MaxBackoff.TotalSeconds));
            }
        }
    }
}
