using ParkNow.Model.Access;

namespace ParkNow.Services.Access;

public interface IPasswordResetService
{
    /// <summary>
    /// Creates a 6-digit code valid for 15 minutes and publishes it for the Worker to e-mail.
    /// Does nothing visible when the e-mail is unknown, so accounts cannot be discovered.
    /// </summary>
    Task RequestAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);

    Task ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);
}
