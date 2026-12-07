namespace ParkNow.Services.Access;

/// <summary>
/// Deny list of access tokens (by jti) that were logged out before they expired.
/// </summary>
public interface IRevokedAccessTokenService
{
    Task RevokeAsync(string jti, DateTime expiresAt, CancellationToken cancellationToken = default);

    Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken = default);
}
