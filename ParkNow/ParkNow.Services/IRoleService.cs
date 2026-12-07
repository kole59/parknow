using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

/// <summary>
/// Roles are fixed by the system (Admin, User) because [Authorize] attributes depend on them, so they are read-only.
/// </summary>
public interface IRoleService : IBaseReadService<RoleResponse, RoleSearch>
{
}
