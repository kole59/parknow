using Microsoft.EntityFrameworkCore;

namespace ParkNow.Services.Database;

public partial class ParkNowDbContext : DbContext
{
    public ParkNowDbContext(DbContextOptions<ParkNowDbContext> options) : base(options)
    {
    }

    // Reference tables
    public DbSet<City> Cities => Set<City>();
    public DbSet<Zone> Zones => Set<Zone>();
    public DbSet<VehicleType> VehicleTypes => Set<VehicleType>();
    public DbSet<ReservationStatus> ReservationStatuses => Set<ReservationStatus>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Favorite> Favorites => Set<Favorite>();

    // Main tables
    public DbSet<User> Users => Set<User>();
    public DbSet<Parking> Parkings => Set<Parking>();
    public DbSet<ParkingImage> ParkingImages => Set<ParkingImage>();
    public DbSet<ParkingSpot> ParkingSpots => Set<ParkingSpot>();
    public DbSet<Tariff> Tariffs => Set<Tariff>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationAuditLog> ReservationAuditLogs => Set<ReservationAuditLog>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<PromoCode> PromoCodes => Set<PromoCode>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Announcement> Announcements => Set<Announcement>();

    // Infrastructure tables
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<RevokedAccessToken> RevokedAccessTokens => Set<RevokedAccessToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CreateConfiguration(modelBuilder);
        SeedData(modelBuilder);
    }

    private readonly List<Notification> _savedNotifications = new();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetTimestamps();
        var added = ChangeTracker.Entries<Notification>().Where(e => e.State == EntityState.Added).Select(e => e.Entity).ToList();
        var result = await base.SaveChangesAsync(cancellationToken);
        _savedNotifications.AddRange(added);
        return result;
    }

    /// <summary>
    /// Notifications saved since the last call. Services push them in real time after their transaction commits,
    /// so a rolled-back change never reaches a client.
    /// </summary>
    public IReadOnlyList<Notification> TakeSavedNotifications()
    {
        var items = _savedNotifications.ToList();
        _savedNotifications.Clear();
        return items;
    }

    /// <summary>Forgets saved notifications after a failed transaction.</summary>
    public void DiscardSavedNotifications() => _savedNotifications.Clear();

    private void SetTimestamps()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added && entry.Entity is IHasCreatedAt created)
            {
                created.CreatedAt = now;
            }

            if (entry.State == EntityState.Modified && entry.Entity is IHasUpdatedAt updated)
            {
                updated.UpdatedAt = now;
            }
        }
    }
}
