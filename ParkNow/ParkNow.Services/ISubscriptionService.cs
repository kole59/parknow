using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

public interface ISubscriptionService : IBaseReadService<SubscriptionResponse, SubscriptionSearch>
{
    /// <summary>Creates a subscription waiting for payment (or returns the user's existing unpaid one for the same plan and place).</summary>
    Task<SubscriptionResponse> InsertAsync(SubscriptionInsertRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Server only, inside PaymentService's transaction: PendingPayment → Active. A renewal starts when the
    /// current active subscription for the same place ends. Returns false when it was already active.
    /// </summary>
    Task<bool> ActivateInCurrentTransactionAsync(int subscriptionId, CancellationToken cancellationToken = default);

    /// <summary>Lifecycle: Active past EndDate and unpaid ones older than a day become Expired.</summary>
    Task<int> ExpireAsync(CancellationToken cancellationToken = default);
}
