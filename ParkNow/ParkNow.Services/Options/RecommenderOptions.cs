namespace ParkNow.Services.Options;

/// <summary>Recommender settings from .env (Recommender__*). The weights are constants in RecommenderWeights.</summary>
public class RecommenderOptions
{
    public const string SectionName = "Recommender";

    /// <summary>Only parkings within this distance of the requested point are candidates.</summary>
    public double RadiusKm { get; set; } = 10;

    /// <summary>Popularity counts reservations from this many recent days.</summary>
    public int PopularityDays { get; set; } = 30;
}
