namespace ParkNow.Services.Messaging;

/// <summary>
/// Publishes integration messages to RabbitMQ. The Worker consumes them (e-mails, admin alerts).
/// </summary>
public interface IMessagePublisher
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class;
}
