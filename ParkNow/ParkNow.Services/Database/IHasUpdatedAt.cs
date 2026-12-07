namespace ParkNow.Services.Database;

/// <summary>
/// Entities whose UpdatedAt is set in UTC by <see cref="ParkNowDbContext"/> on update.
/// </summary>
public interface IHasUpdatedAt
{
    DateTime? UpdatedAt { get; set; }
}
