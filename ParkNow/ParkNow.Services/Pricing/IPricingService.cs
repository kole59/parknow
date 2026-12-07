namespace ParkNow.Services.Pricing;

public interface IPricingService
{
    /// <summary>
    /// Base price of a stay from the parking's own and zone tariffs valid at the start of the stay.
    /// With an event, the event's special hourly rate (if any) applies instead of tariffs.
    /// </summary>
    Task<PriceBreakdown> CalculateAsync(int parkingId, DateTime fromUtc, DateTime toUtc, int? eventId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Base prices of the same stay at several parkings, with two queries in total (recommender, map).
    /// Parkings that do not exist are left out.
    /// </summary>
    Task<Dictionary<int, decimal>> CalculateManyAsync(IReadOnlyCollection<int> parkingIds, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);
}
