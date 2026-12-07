using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Generic read-only controller (paged list with filters, details by id). Requires authentication.
/// </summary>
[ApiController]
[Authorize]
[Route("[controller]")]
public abstract class BaseReadController<TResponse, TSearch, TService> : ControllerBase
    where TSearch : BaseSearchObject
    where TService : IBaseReadService<TResponse, TSearch>
{
    protected readonly TService _service;

    protected BaseReadController(TService service)
    {
        _service = service;
    }

    [HttpGet]
    public virtual Task<PageResult<TResponse>> GetAll([FromQuery] TSearch? search, CancellationToken cancellationToken)
    {
        return _service.GetAllAsync(search, cancellationToken);
    }

    [HttpGet("{id:int}")]
    public virtual Task<TResponse> GetById(int id, CancellationToken cancellationToken)
    {
        return _service.GetByIdAsync(id, cancellationToken);
    }
}
