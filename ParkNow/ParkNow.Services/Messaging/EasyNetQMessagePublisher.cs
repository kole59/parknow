using EasyNetQ;
using Microsoft.Extensions.Logging;

namespace ParkNow.Services.Messaging;

/// <summary>
/// Uses the single IBus registered at startup (one connection for the whole API, not one per publish).
/// </summary>
public class EasyNetQMessagePublisher : IMessagePublisher
{
    private readonly IBus _bus;
    private readonly ILogger<EasyNetQMessagePublisher> _logger;

    public EasyNetQMessagePublisher(IBus bus, ILogger<EasyNetQMessagePublisher> logger)
    {
        _bus = bus;
        _logger = logger;
    }

    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            await _bus.PubSub.PublishAsync(message, cancellationToken);
            _logger.LogInformation("Published {MessageType}", typeof(T).Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Publishing {MessageType} failed", typeof(T).Name);
            throw;
        }
    }
}
