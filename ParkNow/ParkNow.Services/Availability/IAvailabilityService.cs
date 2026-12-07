using ParkNow.Services.Database;

namespace ParkNow.Services.Availability;

/// <summary>
/// Which spots are free in a period. A spot is taken by a Confirmed reservation, or by a Pending one whose
/// payment deadline has not passed. Open events hold back their reserved spots for event reservations,
/// and a closed event makes the whole parking unavailable.
/// </summary>
public interface IAvailabilityService
{
    /// <summary>Throws ClientException when the period is not acceptable (order, length, how far ahead).</summary>
    void ValidatePeriod(DateTime fromUtc, DateTime toUtc, bool allowPast = false);

    /// <summary>Returns a message when entry or exit is outside the opening hours, otherwise null.</summary>
    string? CheckOpeningHours(Parking parking, DateTime fromUtc, DateTime toUtc);

    Task<Dictionary<int, int>> CountFreeSpotsAsync(
        IReadOnlyCollection<int> parkingIds, DateTime fromUtc, DateTime toUtc, int? vehicleTypeId, CancellationToken cancellationToken = default);

    Task<List<ParkingSpot>> GetFreeSpotsAsync(
        int parkingId, DateTime fromUtc, DateTime toUtc, int? vehicleTypeId, CancellationToken cancellationToken = default);

    Task<bool> IsSpotFreeAsync(int spotId, DateTime fromUtc, DateTime toUtc, int? excludeReservationId = null, CancellationToken cancellationToken = default);
}
