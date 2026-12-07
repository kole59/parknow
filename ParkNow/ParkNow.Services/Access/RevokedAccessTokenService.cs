using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ParkNow.Services.Database;

namespace ParkNow.Services.Access;

/// <summary>
/// Checked on every authenticated request, so results are cached in memory for a short time.
/// Expired rows are removed when a new token is revoked.
/// </summary>
public class RevokedAccessTokenService : IRevokedAccessTokenService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(1);

    private readonly ParkNowDbContext _dbContext;
    private readonly IMemoryCache _cache;

    public RevokedAccessTokenService(ParkNowDbContext dbContext, IMemoryCache cache)
    {
        _dbContext = dbContext;
        _cache = cache;
    }

    public async Task RevokeAsync(string jti, DateTime expiresAt, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        await _dbContext.RevokedAccessTokens
            .Where(t => t.ExpiresAt < now)
            .ExecuteDeleteAsync(cancellationToken);

        if (expiresAt > now && !await _dbContext.RevokedAccessTokens.AnyAsync(t => t.Jti == jti, cancellationToken))
        {
            _dbContext.RevokedAccessTokens.Add(new RevokedAccessToken { Jti = jti, ExpiresAt = expiresAt });
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        _cache.Set(CacheKey(jti), true, expiresAt > now ? expiresAt - now : CacheDuration);
    }

    public async Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CacheKey(jti), out bool revoked))
        {
            return revoked;
        }

        revoked = await _dbContext.RevokedAccessTokens.AnyAsync(t => t.Jti == jti, cancellationToken);
        _cache.Set(CacheKey(jti), revoked, CacheDuration);
        return revoked;
    }

    private static string CacheKey(string jti) => $"revoked-jti:{jti}";
}
