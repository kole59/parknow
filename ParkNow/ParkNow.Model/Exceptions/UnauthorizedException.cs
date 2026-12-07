namespace ParkNow.Model.Exceptions;

/// <summary>
/// Credentials or token are not valid. Mapped to HTTP 401.
/// </summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}
