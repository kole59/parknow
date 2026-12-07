namespace ParkNow.Services;

/// <summary>
/// Current user taken from the validated JWT. Services never accept a user id from the client
/// for operations on the current user.
/// </summary>
public interface IAuthenticatedUserAccessor
{
    int? GetUserId();

    int GetRequiredUserId();

    bool IsInRole(string role);
}
