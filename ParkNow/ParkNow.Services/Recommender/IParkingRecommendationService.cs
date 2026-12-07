using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services.Recommender;

public interface IParkingRecommendationService
{
    /// <summary>Best parkings with free spots near the requested point and period, each with its reasons.</summary>
    Task<List<ParkingRecommendationResponse>> RecommendAsync(ParkingRecommendationSearch search, CancellationToken cancellationToken = default);
}
