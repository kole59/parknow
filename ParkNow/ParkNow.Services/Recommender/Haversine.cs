namespace ParkNow.Services.Recommender;

/// <summary>Great-circle distance between two coordinates.</summary>
public static class Haversine
{
    public const double EarthRadiusKm = 6371.0;
    public const double KmPerDegreeLatitude = 111.32;

    public static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return 2 * EarthRadiusKm * Math.Asin(Math.Min(1, Math.Sqrt(a)));
    }

    /// <summary>Rectangle around a point that contains the whole circle of the given radius (rough SQL filter).</summary>
    public static (double MinLat, double MaxLat, double MinLon, double MaxLon) BoundingBox(double lat, double lon, double radiusKm)
    {
        var dLat = radiusKm / KmPerDegreeLatitude;
        var dLon = radiusKm / (KmPerDegreeLatitude * Math.Max(0.01, Math.Cos(ToRadians(lat))));
        return (lat - dLat, lat + dLat, lon - dLon, lon + dLon);
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
