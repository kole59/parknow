using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ParkNow.Services.Database;

/// <summary>
/// All dates are stored in UTC. SQL Server datetime2 does not keep DateTimeKind, so values read back are
/// marked as UTC; the API then serializes them with a trailing "Z" and clients convert to local time.
/// </summary>
public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter()
        : base(
            v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : v,
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
    {
    }
}
