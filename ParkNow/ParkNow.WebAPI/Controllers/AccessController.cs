using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ParkNow.Model.Access;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Services;
using ParkNow.Services.Access;
using ParkNow.WebAPI.Services.AccessManager;

namespace ParkNow.WebAPI.Controllers;

/// <summary>
/// Sign in, registration, token refresh, sign out and password reset.
/// Only these endpoints (and the Stripe webhook) allow anonymous access.
/// </summary>
[ApiController]
[Route("[controller]")]
[EnableRateLimiting(RateLimiting.AccessPolicy)]
public class AccessController : ControllerBase
{
    private readonly IAccessManager _accessManager;
    private readonly IUserService _userService;
    private readonly IPasswordResetService _passwordResetService;

    public AccessController(IAccessManager accessManager, IUserService userService, IPasswordResetService passwordResetService)
    {
        _accessManager = accessManager;
        _userService = userService;
        _passwordResetService = passwordResetService;
    }

    [AllowAnonymous]
    [HttpPost("Login")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<UserLoginResponse> Login([FromBody] UserLoginRequest request, CancellationToken cancellationToken)
    {
        return _accessManager.LoginAsync(request, cancellationToken);
    }

    [AllowAnonymous]
    [HttpPost("Refresh")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public Task<UserLoginResponse> Refresh([FromBody] RefreshAccessTokenRequest request, CancellationToken cancellationToken)
    {
        return _accessManager.RefreshAsync(request, cancellationToken);
    }

    [AllowAnonymous]
    [HttpPost("Register")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public Task<UserResponse> Register([FromBody] UserRegisterRequest request, CancellationToken cancellationToken)
    {
        return _userService.RegisterAsync(request, cancellationToken);
    }

    [Authorize]
    [DisableRateLimiting]
    [HttpPost("Logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest request, CancellationToken cancellationToken)
    {
        await _accessManager.LogoutAsync(User, request, cancellationToken);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("ForgotPassword")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        await _passwordResetService.RequestAsync(request, cancellationToken);
        return Ok(new { message = "Ako nalog sa ovom e-mail adresom postoji, poslali smo kod za promjenu lozinke." });
    }

    [AllowAnonymous]
    [HttpPost("ResetPassword")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        await _passwordResetService.ResetAsync(request, cancellationToken);
        return Ok(new { message = "Lozinka je promijenjena. Prijavite se novom lozinkom." });
    }
}
