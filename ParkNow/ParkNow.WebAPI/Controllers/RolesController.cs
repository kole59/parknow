using Microsoft.AspNetCore.Authorization;
using ParkNow.Model.Constants;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;
using ParkNow.Services;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Read-only list of roles for the role checkboxes on the desktop user form.
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class RolesController : BaseReadController<RoleResponse, RoleSearch, IRoleService>
{
    public RolesController(IRoleService service) : base(service)
    {
    }
}
