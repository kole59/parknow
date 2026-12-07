namespace ParkNow.Model.Exceptions;

/// <summary>
/// Authenticated user is not allowed to perform the action. Mapped to HTTP 403.
/// </summary>
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}
