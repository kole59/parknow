using EasyNetQ;
using Microsoft.Extensions.Options;
using ParkNow.Model.Messages;
using ParkNow.Worker.Email;
using Polly;
using Polly.Retry;

namespace ParkNow.Worker;

/// <summary>
/// Long-running consumer for messages published by the API. Waits for the broker with
/// exponential backoff so the container does not crash when RabbitMQ starts later.
/// Each message becomes an e-mail; sending is retried 1 s → 2 s → 4 s → 8 s, and after the last failure the
/// exception goes back to EasyNetQ, which moves the message to its error queue (nothing is silently dropped).
/// </summary>
public class MessageConsumerService : BackgroundService
{
    private const string SubscriptionId = "parknow-worker";
    private static readonly TimeSpan MaxBackoff = TimeSpan.FromSeconds(30);

    private readonly IBus _bus;
    private readonly IEmailSender _emailSender;
    private readonly SmtpOptions _smtp;
    private readonly ILogger<MessageConsumerService> _logger;
    private readonly ResiliencePipeline _retry;
    private readonly List<IDisposable> _subscriptions = new();

    public MessageConsumerService(IBus bus, IEmailSender emailSender, IOptions<SmtpOptions> smtp, ILogger<MessageConsumerService> logger)
    {
        _bus = bus;
        _emailSender = emailSender;
        _smtp = smtp.Value;
        _logger = logger;
        _retry = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 4,
                Delay = TimeSpan.FromSeconds(1),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = false,
                ShouldHandle = new PredicateBuilder().Handle<Exception>(ex => ex is not OperationCanceledException),
                OnRetry = args =>
                {
                    _logger.LogWarning(args.Outcome.Exception, "Sending e-mail failed, retry {Attempt} in {Delay} s",
                        args.AttemptNumber + 1, args.RetryDelay.TotalSeconds);
                    return default;
                }
            })
            .Build();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await WaitForBrokerAsync(stoppingToken);
        await SubscribeAsync(stoppingToken);

        _logger.LogInformation("ParkNow Worker is listening for messages ({SubscriptionId})", SubscriptionId);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task SubscribeAsync(CancellationToken stoppingToken)
    {
        await SubscribeAsync<ReservationStatusChanged>(EmailTemplates.ReservationStatusChanged, stoppingToken);
        await SubscribeAsync<PaymentSucceeded>(EmailTemplates.PaymentSucceeded, stoppingToken);
        await SubscribeAsync<RefundIssued>(EmailTemplates.RefundIssued, stoppingToken);
        await SubscribeAsync<ReservationEndingSoon>(EmailTemplates.ReservationEndingSoon, stoppingToken);
        await SubscribeAsync<PasswordResetRequested>(EmailTemplates.PasswordResetRequested, stoppingToken);
        await SubscribeAsync<ServerErrorOccurred>(m => EmailTemplates.ServerErrorOccurred(m, _smtp.AdminEmail), stoppingToken);
    }

    private async Task SubscribeAsync<T>(Func<T, EmailMessage?> template, CancellationToken stoppingToken) where T : class
    {
        var subscription = await _bus.PubSub.SubscribeAsync<T>(SubscriptionId, async (message, ct) =>
        {
            var email = template(message);
            if (email == null)
            {
                return;
            }

            _logger.LogInformation("Handling {MessageType}: \"{Subject}\"", typeof(T).Name, email.Subject);
            await _retry.ExecuteAsync(async token => await _emailSender.SendAsync(email, token), ct);
        }, _ => { }, stoppingToken);
        _subscriptions.Add(subscription);
    }

    public override void Dispose()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        base.Dispose();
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
