namespace ParkNow.Model.Access;

public class UserLoginRequest
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Application the user signs in to: "desktop" requires the Admin role, "mobile" the User role.
    /// </summary>
    public string? Client { get; set; }
}
