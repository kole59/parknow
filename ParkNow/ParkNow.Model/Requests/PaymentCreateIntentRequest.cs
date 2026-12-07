namespace ParkNow.Model.Requests;

/// <summary>
/// Starts a payment for exactly one of: a Pending reservation or a subscription waiting for payment.
/// The amount is never sent by the client; the server takes it from the database.
/// </summary>
public class PaymentCreateIntentRequest
{
    public int? ReservationId { get; set; }

    public int? SubscriptionId { get; set; }
}
