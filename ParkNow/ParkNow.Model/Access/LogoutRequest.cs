namespace ParkNow.Model.Access;

public class LogoutRequest
{
    /// <summary>
    /// Refresh token of this session; it is revoked together with the current access token.
    /// </summary>
    public string? RefreshToken { get; set; }
}
