namespace ParkNow.Model.Requests;

/// <summary>
/// Self-registration from the mobile app. Has no role field: new accounts always get the User role.
/// </summary>
public class UserRegisterRequest
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public int? CityId { get; set; }

    public string Password { get; set; } = string.Empty;

    public string PasswordConfirmation { get; set; } = string.Empty;
}
