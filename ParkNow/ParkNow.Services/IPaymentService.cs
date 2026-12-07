using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

public interface IPaymentService : IBaseReadService<PaymentResponse, PaymentSearch>
{
    /// <summary>Creates (or reuses an open) Stripe PaymentIntent for the reservation's or subscription's amount from the database.</summary>
    Task<PaymentIntentResponse> CreateIntentAsync(PaymentCreateIntentRequest request, CancellationToken cancellationToken = default);

    /// <summary>Asks Stripe for the PaymentIntent status and confirms on the server if it succeeded (fallback when the webhook is late).</summary>
    Task<PaymentResponse> VerifyAsync(int paymentId, CancellationToken cancellationToken = default);

    /// <summary>Stripe webhook: verifies the signature, then handles succeeded, failed and refund events. Idempotent.</summary>
    Task HandleWebhookAsync(string json, string? signature, CancellationToken cancellationToken = default);
}
