namespace ParkNow.Worker.Email;

public record EmailMessage(string To, string ToName, string Subject, string HtmlBody);

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
