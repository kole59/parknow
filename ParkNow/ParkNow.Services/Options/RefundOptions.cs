namespace ParkNow.Services.Options;

/// <summary>
/// Refund policy for cancelling a paid reservation, bound from Refunds__* in .env.
/// </summary>
public class RefundOptions
{
    public const string SectionName = "Refunds";

    /// <summary>Cancelling at least this many hours before the start returns the whole amount.</summary>
    public int FullRefundHours { get; set; } = 2;

    /// <summary>Percent returned when the user cancels later than that, but before the start.</summary>
    public int PartialRefundPercent { get; set; } = 50;
}
