namespace ParkNow.Services.Recommender;

/// <summary>
/// Weights of the hybrid score. They add up to 1, so the score is between 0 and 1.
/// The same numbers are documented in recommender-dokumentacija.md.
/// </summary>
public static class RecommenderWeights
{
    public const double Proximity = 0.35;
    public const double History = 0.20;
    public const double Rating = 0.20;
    public const double Popularity = 0.15;
    public const double Availability = 0.10;

    /// <summary>Bayesian prior: a parking without reviews counts as rated PriorRating by PriorWeight reviewers.</summary>
    public const double PriorRating = 3.5;
    public const double PriorWeight = 5;
}

/// <summary>Signal names returned in Reasons, so the apps can show an icon per signal.</summary>
public static class RecommenderSignals
{
    public const string Proximity = "Proximity";
    public const string History = "History";
    public const string Rating = "Rating";
    public const string Popularity = "Popularity";
    public const string Availability = "Availability";
}
