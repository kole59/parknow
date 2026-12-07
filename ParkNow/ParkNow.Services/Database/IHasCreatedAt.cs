namespace ParkNow.Services.Database;

/// <summary>
/// Entities whose CreatedAt is set in UTC by <see cref="ParkNowDbContext"/> on insert.
/// </summary>
public interface IHasCreatedAt
{
    DateTime CreatedAt { get; set; }
}
