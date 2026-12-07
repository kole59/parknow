namespace ParkNow.Model.Messages;

/// <summary>
/// Published by the API when a user asks for a password reset. The Worker e-mails the code.
/// The code is sent only through this message and is stored in the database as a hash.
/// </summary>
public class PasswordResetRequested
{
    public int UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
