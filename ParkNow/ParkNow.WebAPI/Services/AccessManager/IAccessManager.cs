using System.Security.Claims;
using ParkNow.Model.Access;

namespace ParkNow.WebAPI.Services.AccessManager;

public interface IAccessManager
{
    Task<UserLoginResponse> LoginAsync(UserLoginRequest request, CancellationToken cancellationToken = default);

    Task<UserLoginResponse> RefreshAsync(RefreshAccessTokenRequest request, CancellationToken cancellationToken = default);

    /// <summary>Revokes the current access token (by jti) and the given refresh token.</summary>
    Task LogoutAsync(ClaimsPrincipal principal, LogoutRequest request, CancellationToken cancellationToken = default);
}
