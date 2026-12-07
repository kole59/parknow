namespace ParkNow.Model.Responses;

public class PriceSegmentResponse
{
    public string TariffName { get; set; } = string.Empty;

    /// <summary>Local time (Europe/Sarajevo).</summary>
    public DateTime From { get; set; }

    public DateTime To { get; set; }

    public int Minutes { get; set; }

    public decimal HourlyRate { get; set; }

    public decimal Amount { get; set; }
}

public class PriceEstimateResponse
{
    public int ParkingId { get; set; }

    public DateTime From { get; set; }

    public DateTime To { get; set; }

    public int TotalMinutes { get; set; }

    public decimal BasePrice { get; set; }

    public int DailyCapsApplied { get; set; }

    public string Summary { get; set; } = string.Empty;

    public List<PriceSegmentResponse> Segments { get; set; } = new();
}
