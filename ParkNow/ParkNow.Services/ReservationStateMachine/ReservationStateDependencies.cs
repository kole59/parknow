using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ParkNow.Model.Enums;
using ParkNow.Services.Availability;
using ParkNow.Services.Database;
using ParkNow.Services.Options;
using ParkNow.Services.Payments;
using ParkNow.Services.Reservations;

namespace ParkNow.Services.ReservationStateMachine;

/// <summary>
/// Services shared by all states, injected once instead of into every state constructor.
/// </summary>
public class ReservationStateDependencies
{
    private Dictionary<ReservationStatusCode, ReservationStatus>? _statuses;

    public ReservationStateDependencies(
        ParkNowDbContext dbContext,
        IAvailabilityService availability,
        IReservationPricingService pricing,
        IPaymentGateway paymentGateway,
        RefundPolicy refundPolicy,
        IOptions<ReservationOptions> options)
    {
        DbContext = dbContext;
        Availability = availability;
        Pricing = pricing;
        PaymentGateway = paymentGateway;
        RefundPolicy = refundPolicy;
        Options = options.Value;
    }

    public ParkNowDbContext DbContext { get; }

    public IAvailabilityService Availability { get; }

    public IReservationPricingService Pricing { get; }

    public IPaymentGateway PaymentGateway { get; }

    public RefundPolicy RefundPolicy { get; }

    public ReservationOptions Options { get; }

    /// <summary>Status rows by code (tracked, loaded once per request).</summary>
    public async Task<ReservationStatus> GetStatusAsync(ReservationStatusCode code, CancellationToken cancellationToken)
    {
        _statuses ??= await DbContext.ReservationStatuses.ToDictionaryAsync(s => s.Code, cancellationToken);
        return _statuses[code];
    }
}
