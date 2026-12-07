using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Reservations. A user sees and changes only their own; an admin sees all and can cancel with a reason.
/// Status changes go through the state machine; confirmation happens only on the server after payment.
/// </summary>
public class ReservationsController : BaseReadController<ReservationResponse, ReservationSearch, IReservationService>
{
    public ReservationsController(IReservationService service) : base(service)
    {
    }

    /// <summary>Price with tariffs, subscription and promo discount, before booking.</summary>
    [Authorize(Roles = Roles.User)]
    [HttpPost("Quote")]
    public Task<ReservationQuoteResponse> Quote([FromBody] ReservationQuoteRequest request, CancellationToken cancellationToken)
        => _service.QuoteAsync(request, cancellationToken);

    /// <summary>Creates a Pending reservation that holds the spot until the payment deadline.</summary>
    [Authorize(Roles = Roles.User)]
    [HttpPost]
    public Task<ReservationResponse> Insert([FromBody] ReservationInsertRequest request, CancellationToken cancellationToken)
        => _service.InsertAsync(request, cancellationToken);

    /// <summary>Cancels a Pending or Confirmed reservation; a paid one is refunded by the refund policy.</summary>
    [HttpPost("{id:int}/Cancel")]
    public Task<ReservationResponse> Cancel(int id, [FromBody] ReservationCancelRequest request, CancellationToken cancellationToken)
        => _service.CancelAsync(id, request, cancellationToken);
}
