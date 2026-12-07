using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkNow.Model.Constants;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Reference data: every signed-in user can read (dropdowns in both apps), only an admin can write.
/// </summary>
public abstract class AdminWriteCRUDController<TResponse, TSearch, TInsertRequest, TUpdateRequest, TService>
    : BaseCRUDController<TResponse, TSearch, TInsertRequest, TUpdateRequest, TService>
    where TSearch : BaseSearchObject
    where TService : IBaseCRUDService<TResponse, TSearch, TInsertRequest, TUpdateRequest>
{
    protected AdminWriteCRUDController(TService service) : base(service)
    {
    }

    [Authorize(Roles = Roles.Admin)]
    public override Task<TResponse> Insert([FromBody] TInsertRequest request, CancellationToken cancellationToken)
        => base.Insert(request, cancellationToken);

    [Authorize(Roles = Roles.Admin)]
    public override Task<TResponse> Update(int id, [FromBody] TUpdateRequest request, CancellationToken cancellationToken)
        => base.Update(id, request, cancellationToken);

    [Authorize(Roles = Roles.Admin)]
    public override Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => base.Delete(id, cancellationToken);
}
