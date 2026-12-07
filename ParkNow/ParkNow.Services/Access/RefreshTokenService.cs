using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ParkNow.Common.Services.Crypto;
using ParkNow.Model.Exceptions;
using ParkNow.Services.Database;
using ParkNow.Services.Options;

namespace ParkNow.Services.Access;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly ParkNowDbContext _dbContext;
    private readonly ICryptoService _crypto;
    private readonly JwtOptions _jwtOptions;
    private readonly ILogger<RefreshTokenService> _logger;

    public RefreshTokenService(
        ParkNowDbContext dbContext,
        ICryptoService crypto,
        IOptions<JwtOptions> jwtOptions,
        ILogger<RefreshTokenService> logger)
    {
        _dbContext = dbContext;
        _crypto = crypto;
        _jwtOptions = jwtOptions.Value;
        _logger = logger;
    }

    public async Task<IssuedRefreshToken> IssueAsync(int userId, CancellationToken cancellationToken = default)
    {
        var issued = Create(userId);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return issued;
    }

    public async Task<RotatedRefreshToken> RotateAsync(string token, CancellationToken cancellationToken = default)
    {
        var hash = _crypto.HashToken(token);
        var stored = await _dbContext.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken)
            ?? throw new UnauthorizedException("Sesija nije važeća. Prijavite se ponovo.");

        if (stored.RevokedAt != null)
        {
            _logger.LogWarning("Revoked refresh token reused for user {UserId}; revoking all sessions", stored.UserId);
            await RevokeAllAsync(stored.UserId, cancellationToken);
            throw new UnauthorizedException("Sesija nije važeća. Prijavite se ponovo.");
        }

        if (stored.ExpiresAt <= DateTime.UtcNow)
        {
            throw new UnauthorizedException("Sesija je istekla. Prijavite se ponovo.");
        }

        stored.RevokedAt = DateTime.UtcNow;
        var issued = Create(stored.UserId);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new RotatedRefreshToken(stored.UserId, issued.Token, issued.ExpiresAt);
    }

    public async Task RevokeAsync(string token, int userId, CancellationToken cancellationToken = default)
    {
        var hash = _crypto.HashToken(token);
        await _dbContext.RefreshTokens
            .Where(t => t.TokenHash == hash && t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, DateTime.UtcNow), cancellationToken);
    }

    public async Task RevokeAllAsync(int userId, CancellationToken cancellationToken = default)
    {
        await _dbContext.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, DateTime.UtcNow), cancellationToken);
    }

    private IssuedRefreshToken Create(int userId)
    {
        var token = _crypto.GenerateToken(48);
        var expiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays);

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = userId,
            TokenHash = _crypto.HashToken(token),
            ExpiresAt = expiresAt
        });

        return new IssuedRefreshToken(token, expiresAt);
    }
}
