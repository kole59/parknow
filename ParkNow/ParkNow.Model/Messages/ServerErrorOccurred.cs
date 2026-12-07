namespace ParkNow.Model.Messages;

/// <summary>
/// Published by the API's exception filter for an unexpected error (HTTP 500). The Worker e-mails the administrator.
/// Carries no stack trace; that stays in the server log under the same trace id.
/// </summary>
public class ServerErrorOccurred
{
    public DateTime OccurredAt { get; set; }

    public string Method { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public string User { get; set; } = string.Empty;

    public string TraceId { get; set; } = string.Empty;

    public string ExceptionType { get; set; } = string.Empty;
}
