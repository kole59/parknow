namespace ParkNow.Services.Options;

/// <summary>
/// Bound from the JwtToken__* variables in .env.
/// </summary>
public class JwtOptions
{
    public const string SectionName = "JwtToken";

    public string SecretKey { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public int DurationInMinutes { get; set; }

    public int RefreshTokenDays { get; set; }
}
