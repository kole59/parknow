namespace ParkNow.WebAPI.Services.AccessManager;

/// <summary>
/// Claim types written into the access token. Inbound claim mapping is off, so these names are used as-is.
/// </summary>
public static class ClaimNames
{
    public const string Id = "id";
    public const string Username = "username";
    public const string Role = "role";
    public const string FullName = "name";
    public const string Jti = "jti";
}
