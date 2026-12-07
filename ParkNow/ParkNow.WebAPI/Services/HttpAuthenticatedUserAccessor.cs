using ParkNow.Model.Exceptions;
using ParkNow.Services;
using ParkNow.WebAPI.Services.AccessManager;

namespace ParkNow.WebAPI.Services;

/// <summary>
/// Reads the current user from the validated JWT through <see cref="IHttpContextAccessor"/>.
/// </summary>
public class HttpAuthenticatedUserAccessor : IAuthenticatedUserAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpAuthenticatedUserAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? GetUserId()
    {
        var value = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimNames.Id)?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }

    public int GetRequiredUserId()
    {
        return GetUserId() ?? throw new ForbiddenException("Korisnik nije prijavljen.");
    }

    public bool IsInRole(string role)
    {
        return _httpContextAccessor.HttpContext?.User.IsInRole(role) == true;
    }
}
