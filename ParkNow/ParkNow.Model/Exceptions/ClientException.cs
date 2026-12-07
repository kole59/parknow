namespace ParkNow.Model.Exceptions;

/// <summary>
/// User-facing business rule violation. Mapped to HTTP 400 with the message shown to the user.
/// </summary>
public class ClientException : Exception
{
    public ClientException(string message) : base(message)
    {
    }

    public ClientException(string message, Exception inner) : base(message, inner)
    {
    }
}
