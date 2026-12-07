namespace ParkNow.Services.Options;

/// <summary>
/// Stripe sandbox settings, bound from Stripe__* in .env. Keys never appear in code or appsettings.
/// </summary>
public class StripeOptions
{
    public const string SectionName = "Stripe";

    public string SecretKey { get; set; } = string.Empty;

    public string PublishableKey { get; set; } = string.Empty;

    public string WebhookSecret { get; set; } = string.Empty;

    /// <summary>File with the signing secret written by the stripe-cli container; used when WebhookSecret is empty.</summary>
    public string WebhookSecretFile { get; set; } = string.Empty;

    public string Currency { get; set; } = "bam";
}
