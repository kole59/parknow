namespace ParkNow.Services.Pricing;

public class PriceSegment
{
    public string TariffName { get; set; } = string.Empty;

    /// <summary>Local time.</summary>
    public DateTime From { get; set; }

    /// <summary>Local time.</summary>
    public DateTime To { get; set; }

    public int Minutes { get; set; }

    public decimal HourlyRate { get; set; }

    public decimal Amount { get; set; }
}

public class PriceBreakdown
{
    public decimal BasePrice { get; set; }

    public int TotalMinutes { get; set; }

    /// <summary>Number of 24-hour blocks charged at the daily maximum.</summary>
    public int DailyCapsApplied { get; set; }

    public List<PriceSegment> Segments { get; set; } = new();

    /// <summary>Short human-readable summary stored on the reservation, e.g. "Dnevna 2 h × 2,00 KM".</summary>
    public string Summary { get; set; } = string.Empty;
}
