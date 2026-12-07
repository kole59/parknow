namespace ParkNow.Services.Access;

public record IssuedRefreshToken(string Token, DateTime ExpiresAt);

public record RotatedRefreshToken(int UserId, string Token, DateTime ExpiresAt);

/// <summary>
/// Refresh tokens are random values; only their SHA-256 hash is stored.
/// </summary>
public interface IRefreshTokenService
{
    Task<IssuedRefreshToken> IssueAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Revokes the presented token and issues a new one. Reuse of an already revoked token
    /// revokes every token of that user (stolen token protection).
    /// </summary>
    Task<RotatedRefreshToken> RotateAsync(string token, CancellationToken cancellationToken = default);

    Task RevokeAsync(string token, int userId, CancellationToken cancellationToken = default);

    Task RevokeAllAsync(int userId, CancellationToken cancellationToken = default);
}
