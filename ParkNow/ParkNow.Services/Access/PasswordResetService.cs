using System.Security.Cryptography;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ParkNow.Common.Services.Crypto;
using ParkNow.Model.Access;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Messages;
using ParkNow.Services.Database;
using ParkNow.Services.Messaging;

namespace ParkNow.Services.Access;

public class PasswordResetService : IPasswordResetService
{
    public static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(15);
    private const int MaxActiveCodesPerHour = 5;
    private const int MaxWrongAttempts = 5;
    private const string InvalidCodeMessage = "Kod nije ispravan ili je istekao.";

    private readonly ParkNowDbContext _dbContext;
    private readonly ICryptoService _crypto;
    private readonly IMessagePublisher _publisher;
    private readonly IRefreshTokenService _refreshTokens;
    private readonly IValidator<ResetPasswordRequest> _resetValidator;
    private readonly IMemoryCache _cache;
    private readonly ILogger<PasswordResetService> _logger;

    public PasswordResetService(
        ParkNowDbContext dbContext,
        ICryptoService crypto,
        IMessagePublisher publisher,
        IRefreshTokenService refreshTokens,
        IValidator<ResetPasswordRequest> resetValidator,
        IMemoryCache cache,
        ILogger<PasswordResetService> logger)
    {
        _dbContext = dbContext;
        _crypto = crypto;
        _publisher = publisher;
        _refreshTokens = refreshTokens;
        _resetValidator = resetValidator;
        _cache = cache;
        _logger = logger;
    }

    public async Task RequestAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email?.Trim() ?? string.Empty;
        if (email.Length == 0)
        {
            throw new ClientException("Unesite e-mail adresu.");
        }

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive && !u.IsBlocked, cancellationToken);
        if (user == null)
        {
            _logger.LogInformation("Password reset requested for an unknown or inactive e-mail");
            return;
        }

        var now = DateTime.UtcNow;
        var recent = await _dbContext.PasswordResetTokens
            .CountAsync(t => t.UserId == user.Id && t.CreatedAt > now.AddHours(-1), cancellationToken);
        if (recent >= MaxActiveCodesPerHour)
        {
            _logger.LogWarning("Too many password reset requests for user {UserId}", user.Id);
            return;
        }

        // Only the newest code is valid.
        await _dbContext.PasswordResetTokens
            .Where(t => t.UserId == user.Id && t.UsedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.UsedAt, now), cancellationToken);

        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var expiresAt = now.Add(CodeLifetime);
        _dbContext.PasswordResetTokens.Add(new PasswordResetToken
        {
            UserId = user.Id,
            CodeHash = HashCode(user.Id, code),
            ExpiresAt = expiresAt
        });
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _publisher.PublishAsync(new PasswordResetRequested
        {
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            Code = code,
            ExpiresAt = expiresAt
        }, cancellationToken);
    }

    public async Task ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        await _resetValidator.ValidateAndThrowAsync(request, cancellationToken);

        var email = request.Email.Trim();
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive && !u.IsBlocked, cancellationToken)
            ?? throw new ClientException(InvalidCodeMessage);

        var now = DateTime.UtcNow;
        var hash = HashCode(user.Id, request.Code);
        var token = await _dbContext.PasswordResetTokens
            .Where(t => t.UserId == user.Id && t.UsedAt == null && t.ExpiresAt > now)
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (token == null)
        {
            throw new ClientException(InvalidCodeMessage);
        }

        if (token.CodeHash != hash)
        {
            // A 6-digit code allows only a few guesses; after that the code is burned.
            var key = $"reset-attempts:{token.Id}";
            var attempts = _cache.Get<int>(key) + 1;
            _cache.Set(key, attempts, CodeLifetime);
            if (attempts >= MaxWrongAttempts)
            {
                token.UsedAt = now;
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogWarning("Password reset code burned after {Attempts} wrong attempts for user {UserId}", attempts, user.Id);
            }

            throw new ClientException(InvalidCodeMessage);
        }

        token.UsedAt = now;
        user.PasswordSalt = _crypto.GenerateSalt();
        user.PasswordHash = _crypto.GenerateHash(request.NewPassword, user.PasswordSalt);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _refreshTokens.RevokeAllAsync(user.Id, cancellationToken);
        _logger.LogInformation("Password reset completed for user {UserId}", user.Id);
    }

    // The user id is mixed in so equal codes of different users have different hashes.
    private string HashCode(int userId, string code) => _crypto.HashToken($"{userId}:{code}");
}
