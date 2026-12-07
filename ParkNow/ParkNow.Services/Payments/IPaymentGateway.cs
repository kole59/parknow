namespace ParkNow.Services.Payments;

/// <summary>
/// Payment provider calls. Stripe is the only implementation; tests use a fake.
/// </summary>
public interface IPaymentGateway
{
    string PublishableKey { get; }

    string Currency { get; }

    /// <summary>Creates a PaymentIntent for the amount in KM. The idempotency key prevents duplicates on retries.</summary>
    Task<GatewayIntent> CreatePaymentIntentAsync(decimal amount, IDictionary<string, string> metadata, string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>Reads the PaymentIntent from the provider (server-side verification; the client is never trusted).</summary>
    Task<GatewayIntent> GetPaymentIntentAsync(string paymentIntentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Refunds part or all of a payment. The idempotency key makes a repeated call return the same refund.
    /// Throws ClientException with a user-facing message when the provider refuses.
    /// </summary>
    Task<GatewayRefund> RefundAsync(string paymentIntentId, decimal amount, string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>Verifies the webhook signature and reads the event. Throws ClientException for an invalid signature.</summary>
    GatewayWebhookEvent ParseWebhook(string json, string? signature);
}

public record GatewayRefund(string RefundId, string Status);

/// <summary>Amounts are in KM (converted from the provider's minor units).</summary>
public record GatewayIntent(string Id, string Status, string? ClientSecret, decimal Amount, decimal AmountReceived, string? ChargeId, string? FailureMessage)
{
    public const string Succeeded = "succeeded";
    public const string Canceled = "canceled";

    /// <summary>Still waiting for the customer: the same intent can be shown again in the Payment Sheet.</summary>
    public bool IsOpen => Status is "requires_payment_method" or "requires_confirmation" or "requires_action" or "processing";
}

public record GatewayWebhookEvent(string Type, GatewayIntent? Intent, string? RefundedPaymentIntentId, string? RefundId, string? RefundStatus)
{
    public const string PaymentSucceeded = "payment_intent.succeeded";
    public const string PaymentFailed = "payment_intent.payment_failed";
    public const string ChargeRefunded = "charge.refunded";
    public const string RefundUpdated = "refund.updated";
}
