namespace ParkNow.Services.Pricing;

public interface IPricingService
{
    /// <summary>
    /// Base price of a stay from the parking's own and zone tariffs valid at the start of the stay.
    /// With an event, the event's special hourly rate (if any) applies instead of tariffs.
    /// </summary>
    Task<PriceBreakdown> CalculateAsync(int parkingId, DateTime fromUtc, DateTime toUtc, int? eventId = null, CancellationToken cancellationToken = default);
}
