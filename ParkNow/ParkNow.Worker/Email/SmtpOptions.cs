namespace ParkNow.Worker.Email;

/// <summary>SMTP settings from Smtp__* in .env (Mailpit in docker-compose).</summary>
public class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = "localhost";

    public int Port { get; set; } = 1025;

    public string? Username { get; set; }

    public string? Password { get; set; }

    /// <summary>true: TLS (implicit or STARTTLS, chosen by port); false: plain SMTP as Mailpit expects.</summary>
    public bool UseSsl { get; set; }

    public string FromAddress { get; set; } = "no-reply@parknow.ba";

    public string FromName { get; set; } = "PARKNOW BIH";

    /// <summary>Receives server error reports.</summary>
    public string AdminEmail { get; set; } = "admin@parknow.ba";
}
