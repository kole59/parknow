using ParkNow.Model.Responses;

namespace ParkNow.Services.Geocoding;

public interface IGeocodingService
{
    /// <summary>Address search limited to Bosnia and Herzegovina, at most 5 results.</summary>
    Task<List<GeocodingResultResponse>> SearchAsync(string query, CancellationToken cancellationToken = default);
}
