namespace ParkNow.Services.Payments;

/// <summary>
/// Payment provider calls. Stripe is the only implementation; tests use a fake.
/// </summary>
public interface IPaymentGateway
{
    /// <summary>
    /// Refunds part or all of a payment. The idempotency key makes a repeated call return the same refund.
    /// Throws ClientException with a user-facing message when the provider refuses.
    /// </summary>
    Task<GatewayRefund> RefundAsync(string paymentIntentId, decimal amount, string idempotencyKey, CancellationToken cancellationToken = default);
}

public record GatewayRefund(string RefundId, string Status);
