using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ParkNow.Model.Exceptions;
using ParkNow.Model.Responses;

namespace ParkNow.Services.Geocoding;

/// <summary>
/// Address lookup through Nominatim, used by the admin's "pick location" dialog.
/// Results are cached for an hour to respect the service's usage policy.
/// </summary>
public class NominatimGeocodingService : IGeocodingService
{
    public const string HttpClientName = "nominatim";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<NominatimGeocodingService> _logger;

    public NominatimGeocodingService(IHttpClientFactory httpClientFactory, IMemoryCache cache, ILogger<NominatimGeocodingService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _logger = logger;
    }

    public async Task<List<GeocodingResultResponse>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var term = query?.Trim() ?? string.Empty;
        if (term.Length < 3 || term.Length > 200)
        {
            throw new ClientException("Unesite adresu od 3 do 200 znakova.");
        }

        var cacheKey = $"geocode:{term.ToLowerInvariant()}";
        if (_cache.TryGetValue(cacheKey, out List<GeocodingResultResponse>? cached) && cached != null)
        {
            return cached;
        }

        var client = _httpClientFactory.CreateClient(HttpClientName);
        var url = $"search?format=jsonv2&countrycodes=ba&limit=5&accept-language=bs&q={Uri.EscapeDataString(term)}";

        List<NominatimPlace>? places;
        try
        {
            places = await client.GetFromJsonAsync<List<NominatimPlace>>(url, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            _logger.LogWarning(ex, "Geocoding request failed");
            throw new ClientException("Pretraga adrese trenutno nije dostupna. Odaberite lokaciju klikom na mapu.");
        }

        var results = (places ?? new List<NominatimPlace>())
            .Select(p => new GeocodingResultResponse
            {
                DisplayName = p.DisplayName,
                Latitude = double.Parse(p.Lat, CultureInfo.InvariantCulture),
                Longitude = double.Parse(p.Lon, CultureInfo.InvariantCulture)
            })
            .ToList();

        _cache.Set(cacheKey, results, TimeSpan.FromHours(1));
        return results;
    }

    private sealed class NominatimPlace
    {
        [JsonPropertyName("display_name")]
        public string DisplayName { get; set; } = string.Empty;

        [JsonPropertyName("lat")]
        public string Lat { get; set; } = "0";

        [JsonPropertyName("lon")]
        public string Lon { get; set; } = "0";
    }
}
