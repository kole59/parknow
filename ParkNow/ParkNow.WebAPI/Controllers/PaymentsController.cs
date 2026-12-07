using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Stripe payments. The client never reports success: the webhook or Verify (a server-side check at Stripe) confirms.
/// </summary>
public class PaymentsController : BaseReadController<PaymentResponse, PaymentSearch, IPaymentService>
{
    public PaymentsController(IPaymentService service) : base(service)
    {
    }

    /// <summary>Starts (or resumes) a payment for a Pending reservation or an unpaid subscription.</summary>
    [HttpPost("CreateIntent")]
    public Task<PaymentIntentResponse> CreateIntent([FromBody] PaymentCreateIntentRequest request, CancellationToken cancellationToken)
        => _service.CreateIntentAsync(request, cancellationToken);

    /// <summary>Called by the app after the Payment Sheet closes; the server asks Stripe for the real status.</summary>
    [HttpPost("{id:int}/Verify")]
    public Task<PaymentResponse> Verify(int id, CancellationToken cancellationToken)
        => _service.VerifyAsync(id, cancellationToken);

    /// <summary>
    /// Stripe webhook. The only anonymous write endpoint: it is protected by the Stripe-Signature check instead of a JWT.
    /// </summary>
    [AllowAnonymous]
    [DisableRateLimiting]
    [HttpPost("Webhook")]
    public async Task<IActionResult> Webhook(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);
        var json = await reader.ReadToEndAsync(cancellationToken);
        await _service.HandleWebhookAsync(json, Request.Headers["Stripe-Signature"].FirstOrDefault(), cancellationToken);
        return Ok();
    }
}
