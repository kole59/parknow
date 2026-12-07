using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

public interface IBaseReadService<TResponse, TSearch>
    where TSearch : BaseSearchObject
{
    Task<PageResult<TResponse>> GetAllAsync(TSearch? search = null, CancellationToken cancellationToken = default);

    Task<TResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
