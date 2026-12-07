using Microsoft.EntityFrameworkCore;

namespace ParkNow.Services.Database;

public partial class ParkNowDbContext
{
    /// <summary>
    /// Relationships, indexes and constraints (Fluent API). All foreign keys are configured here.
    /// </summary>
    private static void CreateConfiguration(ModelBuilder modelBuilder)
    {
    }
}
