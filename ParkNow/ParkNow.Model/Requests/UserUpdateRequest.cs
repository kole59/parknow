namespace ParkNow.Model.Requests;

/// <summary>
/// Admin edits a user. The password changes only when ChangePassword is true; the admin does not enter the old one.
/// </summary>
public class UserUpdateRequest
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public int? CityId { get; set; }

    public List<int> RoleIds { get; set; } = new();

    public bool IsActive { get; set; } = true;

    public bool IsBlocked { get; set; }

    public bool ChangePassword { get; set; }

    public string? Password { get; set; }

    public string? PasswordConfirmation { get; set; }
}
