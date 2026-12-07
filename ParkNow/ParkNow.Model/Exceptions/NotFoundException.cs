namespace ParkNow.Model.Exceptions;

/// <summary>
/// Requested record does not exist or is not visible to the current user. Mapped to HTTP 404.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
