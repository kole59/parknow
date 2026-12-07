namespace ParkNow.Model.Requests;

/// <summary>
/// Signed-in user edits their own profile. Roles, blocking and the password are not part of it.
/// </summary>
public class MyProfileUpdateRequest
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public int? CityId { get; set; }
}
