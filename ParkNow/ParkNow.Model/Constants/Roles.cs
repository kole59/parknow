namespace ParkNow.Model.Constants;

/// <summary>
/// Role names. Must match the seeded Role.Name values and every [Authorize(Roles = ...)] attribute.
/// </summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
}
