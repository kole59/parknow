using System.Security.Claims;
using System.Text;
using FluentValidation;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ParkNow.Model.Access;
using ParkNow.Model.Constants;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Responses;
using ParkNow.Services;
using ParkNow.Services.Access;
using ParkNow.Services.Options;

namespace ParkNow.WebAPI.Services.AccessManager;

/// <summary>
/// Issues JWT access tokens (short-lived, signed with HMAC-SHA256) and rotates refresh tokens.
/// </summary>
public class AccessManager : IAccessManager
{
    private readonly IUserService _userService;
    private readonly IRefreshTokenService _refreshTokens;
    private readonly IRevokedAccessTokenService _revokedTokens;
    private readonly IValidator<UserLoginRequest> _loginValidator;
    private readonly JwtOptions _jwtOptions;
    private readonly ILogger<AccessManager> _logger;

    public AccessManager(
        IUserService userService,
        IRefreshTokenService refreshTokens,
        IRevokedAccessTokenService revokedTokens,
        IValidator<UserLoginRequest> loginValidator,
        IOptions<JwtOptions> jwtOptions,
        ILogger<AccessManager> logger)
    {
        _userService = userService;
        _refreshTokens = refreshTokens;
        _revokedTokens = revokedTokens;
        _loginValidator = loginValidator;
        _jwtOptions = jwtOptions.Value;
        _logger = logger;
    }

    public async Task<UserLoginResponse> LoginAsync(UserLoginRequest request, CancellationToken cancellationToken = default)
    {
        await _loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        var user = await _userService.AuthenticateAsync(request.Username, request.Password, cancellationToken);
        EnsureClientRole(user, request.Client);

        _logger.LogInformation("User {UserId} signed in ({Client})", user.Id, request.Client ?? "api");
        return await CreateResponseAsync(user, await _refreshTokens.IssueAsync(user.Id, cancellationToken));
    }

    public async Task<UserLoginResponse> RefreshAsync(RefreshAccessTokenRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new ClientException("Refresh token je obavezan.");
        }

        var rotated = await _refreshTokens.RotateAsync(request.RefreshToken, cancellationToken);
        var user = await _userService.GetForTokenAsync(rotated.UserId, cancellationToken);

        return await CreateResponseAsync(user, new IssuedRefreshToken(rotated.Token, rotated.ExpiresAt));
    }

    public async Task LogoutAsync(ClaimsPrincipal principal, LogoutRequest request, CancellationToken cancellationToken = default)
    {
        var jti = principal.FindFirst(ClaimNames.Jti)?.Value;
        var exp = principal.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;
        if (jti != null && long.TryParse(exp, out var expSeconds))
        {
            await _revokedTokens.RevokeAsync(jti, DateTimeOffset.FromUnixTimeSeconds(expSeconds).UtcDateTime, cancellationToken);
        }

        var userId = int.Parse(principal.FindFirst(ClaimNames.Id)!.Value);
        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            await _refreshTokens.RevokeAsync(request.RefreshToken, userId, cancellationToken);
        }

        _logger.LogInformation("User {UserId} signed out", userId);
    }

    private static void EnsureClientRole(UserResponse user, string? client)
    {
        var requiredRole = client switch
        {
            "desktop" => Roles.Admin,
            "mobile" => Roles.User,
            _ => null
        };

        if (requiredRole != null && user.Roles.All(r => r.Name != requiredRole))
        {
            throw new ForbiddenException(client == "desktop"
                ? "Desktop aplikacija je namijenjena samo administratorima."
                : "Mobilna aplikacija je namijenjena korisnicima parkinga.");
        }
    }

    private Task<UserLoginResponse> CreateResponseAsync(UserResponse user, IssuedRefreshToken refreshToken)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.DurationInMinutes);
        var claims = new List<Claim>
        {
            new(ClaimNames.Id, user.Id.ToString()),
            new(ClaimNames.Username, user.Username),
            new(ClaimNames.FullName, $"{user.FirstName} {user.LastName}"),
            new(ClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };
        claims.AddRange(user.Roles.Select(r => new Claim(ClaimNames.Role, r.Name)));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = _jwtOptions.Issuer,
            Audience = _jwtOptions.Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey)),
                SecurityAlgorithms.HmacSha256)
        };

        return Task.FromResult(new UserLoginResponse
        {
            AccessToken = new JsonWebTokenHandler().CreateToken(descriptor),
            AccessTokenExpiresAt = expiresAt,
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiresAt = refreshToken.ExpiresAt,
            User = user
        });
    }
}
