namespace ParkNow.Common.Services.Messaging;

/// <summary>
/// Bound from the RabbitMQ__* variables in .env.
/// </summary>
public class RabbitMqOptions
{
    public const string SectionName = "RabbitMQ";

    public string Host { get; set; } = string.Empty;

    public int Port { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string ToConnectionString() =>
        $"host={Host};port={Port};username={Username};password={Password};publisherConfirms=true;timeout=10";
}
