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
        catch (StripeException ex)
        {
            _logger.LogWarning(ex, "Stripe refund for {PaymentIntentId} failed", paymentIntentId);
            throw new ClientException($"Povrat novca nije uspio ({ex.StripeError?.Message ?? ex.Message}). Rezervacija nije otkazana, pokušajte ponovo.");
        }
    }

    /// <summary>Stripe amounts are integers in the smallest currency unit (feninga for BAM).</summary>
    public static long ToMinorUnits(decimal amount) => (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);

    private StripeClient CreateClient()
    {
        if (string.IsNullOrWhiteSpace(_options.SecretKey))
        {
            throw new InvalidOperationException("Stripe__SecretKey is missing. Check the .env file.");
        }

        return new StripeClient(_options.SecretKey);
    }
}
