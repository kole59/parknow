namespace ParkNow.Services.Options;

/// <summary>
/// Bound from Geocoding__* in .env. Nominatim (OpenStreetMap) requires an identifying User-Agent.
/// </summary>
public class GeocodingOptions
{
    public const string SectionName = "Geocoding";

    public string BaseUrl { get; set; } = "https://nominatim.openstreetmap.org/";

    public string UserAgent { get; set; } = "ParkNowBiH/1.0";
}
