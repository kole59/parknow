namespace ParkNow.WebAPI;

public static class RateLimiting
{
    /// <summary>
    /// Anonymous access endpoints (login, register, password reset): 20 requests per minute per IP.
    /// </summary>
    public const string AccessPolicy = "access";
}
