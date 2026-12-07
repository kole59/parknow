using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Subscriptions: a user buys (then pays through /Payments/CreateIntent), an admin only views.
/// </summary>
public class SubscriptionsController : BaseReadController<SubscriptionResponse, SubscriptionSearch, ISubscriptionService>
{
    public SubscriptionsController(ISubscriptionService service) : base(service)
    {
    }

    [Authorize(Roles = Roles.User)]
    [HttpPost]
    public Task<SubscriptionResponse> Insert([FromBody] SubscriptionInsertRequest request, CancellationToken cancellationToken)
        => _service.InsertAsync(request, cancellationToken);
}
