using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ParkNow.Model.Exceptions;
using ParkNow.Services.Options;
using Stripe;

namespace ParkNow.Services.Payments;

public class StripePaymentGateway : IPaymentGateway
{
    private readonly StripeOptions _options;
    private readonly ILogger<StripePaymentGateway> _logger;

    public StripePaymentGateway(IOptions<StripeOptions> options, ILogger<StripePaymentGateway> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public string PublishableKey => _options.PublishableKey;

    public string Currency => _options.Currency;

    public async Task<GatewayIntent> CreatePaymentIntentAsync(decimal amount, IDictionary<string, string> metadata, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var service = new PaymentIntentService(CreateClient());
        try
        {
            var intent = await service.CreateAsync(
                new PaymentIntentCreateOptions
                {
                    Amount = ToMinorUnits(amount),
                    Currency = _options.Currency,
                    Metadata = new Dictionary<string, string>(metadata),
                    AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions { Enabled = true, AllowRedirects = "never" }
                },
                new RequestOptions { IdempotencyKey = idempotencyKey },
                cancellationToken);
            _logger.LogInformation("Stripe PaymentIntent {IntentId} created for {Amount} {Currency}", intent.Id, amount, _options.Currency);
            return Map(intent);
        }
        catch (Exception ex) when (IsProviderFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Stripe PaymentIntent creation failed");
            throw new ClientException($"Plaćanje se trenutno ne može pokrenuti ({Describe(ex)}).");
        }
    }

    public async Task<GatewayIntent> GetPaymentIntentAsync(string paymentIntentId, CancellationToken cancellationToken = default)
    {
        var service = new PaymentIntentService(CreateClient());
        try
        {
            return Map(await service.GetAsync(paymentIntentId, cancellationToken: cancellationToken));
        }
        catch (Exception ex) when (IsProviderFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Stripe PaymentIntent {IntentId} could not be read", paymentIntentId);
            throw new ClientException($"Status plaćanja se trenutno ne može provjeriti ({Describe(ex)}).");
        }
    }

    public async Task<GatewayRefund> RefundAsync(string paymentIntentId, decimal amount, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var service = new RefundService(CreateClient());
        try
        {
            var refund = await service.CreateAsync(
                new RefundCreateOptions { PaymentIntent = paymentIntentId, Amount = ToMinorUnits(amount) },
                new RequestOptions { IdempotencyKey = idempotencyKey },
                cancellationToken);
            _logger.LogInformation("Stripe refund {RefundId} for {PaymentIntentId}: {Amount}", refund.Id, paymentIntentId, amount);
            return new GatewayRefund(refund.Id, refund.Status);
        }
        catch (Exception ex) when (IsProviderFailure(ex, cancellationToken))
        {
            _logger.LogWarning(ex, "Stripe refund for {PaymentIntentId} failed", paymentIntentId);
            throw new ClientException($"Povrat novca nije uspio ({Describe(ex)}). Rezervacija nije otkazana, pokušajte ponovo.");
        }
    }

    public GatewayWebhookEvent ParseWebhook(string json, string? signature)
    {
        if (string.IsNullOrWhiteSpace(signature) || string.IsNullOrWhiteSpace(json))
        {
            _logger.LogWarning("Rejected webhook without Stripe-Signature header");
            throw new ClientException("Neispravan Stripe potpis.");
        }

        var secret = ResolveWebhookSecret();
        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(json, signature, secret, throwOnApiVersionMismatch: false);
        }
        catch (StripeException ex)
        {
            _logger.LogWarning("Rejected webhook with invalid signature: {Message}", ex.Message);
            throw new ClientException("Neispravan Stripe potpis.");
        }

        return stripeEvent.Data.Object switch
        {
            PaymentIntent intent => new GatewayWebhookEvent(stripeEvent.Type, Map(intent), null, null, null),
            Charge charge => new GatewayWebhookEvent(stripeEvent.Type, null, charge.PaymentIntentId, null, null),
            Stripe.Refund refund => new GatewayWebhookEvent(stripeEvent.Type, null, refund.PaymentIntentId, refund.Id, refund.Status),
            _ => new GatewayWebhookEvent(stripeEvent.Type, null, null, null, null)
        };
    }

    /// <summary>Stripe errors and network failures become a user-facing message; a cancelled request stays cancelled.</summary>
    private static bool IsProviderFailure(Exception ex, CancellationToken cancellationToken)
        => ex is StripeException or HttpRequestException || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested);

    private static string Describe(Exception ex) => ex is StripeException stripe
        ? stripe.StripeError?.Message ?? stripe.Message
        : "Stripe trenutno nije dostupan";

    /// <summary>Stripe amounts are integers in the smallest currency unit (feninga for BAM).</summary>
    public static long ToMinorUnits(decimal amount) => (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);

    private static decimal FromMinorUnits(long amount) => amount / 100m;

    private static GatewayIntent Map(PaymentIntent intent) => new(
        intent.Id,
        intent.Status,
        intent.ClientSecret,
        FromMinorUnits(intent.Amount),
        FromMinorUnits(intent.AmountReceived),
        intent.LatestChargeId,
        intent.LastPaymentError?.Message);

    /// <summary>
    /// Stripe__WebhookSecret from .env, or the file written by the stripe-cli container (Stripe__WebhookSecretFile),
    /// so local docker-compose works without copying the secret by hand.
    /// </summary>
    private string ResolveWebhookSecret()
    {
        if (!string.IsNullOrWhiteSpace(_options.WebhookSecret))
        {
            return _options.WebhookSecret;
        }

        if (!string.IsNullOrWhiteSpace(_options.WebhookSecretFile) && System.IO.File.Exists(_options.WebhookSecretFile))
        {
            var secret = System.IO.File.ReadAllText(_options.WebhookSecretFile).Trim();
            if (secret.Length > 0)
            {
                return secret;
            }
        }

        _logger.LogError("Stripe webhook secret is missing (Stripe__WebhookSecret or the stripe-cli secret file); webhook rejected");
        throw new ClientException("Stripe webhook nije konfigurisan.");
    }

    private StripeClient CreateClient()
    {
        if (string.IsNullOrWhiteSpace(_options.SecretKey))
        {
            throw new InvalidOperationException("Stripe__SecretKey is missing. Check the .env file.");
        }

        return new StripeClient(_options.SecretKey);
    }
}
