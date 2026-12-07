using Microsoft.EntityFrameworkCore;
using ParkNow.Model.Enums;

namespace ParkNow.Services.Database;

public partial class ParkNowDbContext
{
    /// <summary>
    /// Relationships, indexes and constraints (Fluent API). All foreign keys are configured here.
    /// Deletes are restricted by default so a record used elsewhere cannot disappear;
    /// cascade is enabled only for owned child data (images, notifications, role links, favorites, tokens).
    /// </summary>
    private static void CreateConfiguration(ModelBuilder modelBuilder)
    {
        ConfigureReferenceTables(modelBuilder);
        ConfigureUsers(modelBuilder);
        ConfigureParkings(modelBuilder);
        ConfigureReservations(modelBuilder);
        ConfigurePayments(modelBuilder);
        ConfigureOtherMainTables(modelBuilder);
        ConfigureInfrastructureTables(modelBuilder);
    }

    private static void ConfigureReferenceTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>().HasIndex(c => c.Name).IsUnique();

        modelBuilder.Entity<Zone>(entity =>
        {
            entity.HasIndex(z => new { z.CityId, z.Name }).IsUnique();
            entity.HasOne(z => z.City)
                .WithMany(c => c.Zones)
                .HasForeignKey(z => z.CityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VehicleType>().HasIndex(v => v.Name).IsUnique();

        modelBuilder.Entity<ReservationStatus>().HasIndex(s => s.Code).IsUnique();

        modelBuilder.Entity<SubscriptionPlan>(entity =>
        {
            entity.HasIndex(p => p.Name).IsUnique();
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_SubscriptionPlan_DurationDays", "[DurationDays] > 0");
                t.HasCheckConstraint("CK_SubscriptionPlan_DiscountPercent", "[DiscountPercent] BETWEEN 0 AND 100");
            });
        });

        modelBuilder.Entity<Role>().HasIndex(r => r.Name).IsUnique();

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasIndex(ur => new { ur.UserId, ur.RoleId }).IsUnique();
            entity.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasIndex(f => new { f.UserId, f.ParkingId }).IsUnique();
            entity.HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(f => f.Parking)
                .WithMany()
                .HasForeignKey(f => f.ParkingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasOne(u => u.City)
                .WithMany()
                .HasForeignKey(u => u.CityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(v => new { v.UserId, v.LicensePlate }).IsUnique();
            entity.HasOne(v => v.User)
                .WithMany(u => u.Vehicles)
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(v => v.VehicleType)
                .WithMany()
                .HasForeignKey(v => v.VehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureParkings(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Parking>(entity =>
        {
            entity.HasIndex(p => new { p.CityId, p.Name }).IsUnique();
            entity.HasIndex(p => new { p.Latitude, p.Longitude });
            entity.HasOne(p => p.City)
                .WithMany(c => c.Parkings)
                .HasForeignKey(p => p.CityId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(p => p.Zone)
                .WithMany(z => z.Parkings)
                .HasForeignKey(p => p.ZoneId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Parking_Latitude", "[Latitude] BETWEEN -90 AND 90");
                t.HasCheckConstraint("CK_Parking_Longitude", "[Longitude] BETWEEN -180 AND 180");
                t.HasCheckConstraint("CK_Parking_BaseHourlyRate", "[BaseHourlyRate] >= 0");
            });
        });

        modelBuilder.Entity<ParkingImage>()
            .HasOne(i => i.Parking)
            .WithMany(p => p.Images)
            .HasForeignKey(i => i.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ParkingSpot>(entity =>
        {
            entity.HasIndex(s => new { s.ParkingId, s.Label }).IsUnique();
            entity.HasOne(s => s.Parking)
                .WithMany(p => p.Spots)
                .HasForeignKey(s => s.ParkingId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(s => s.VehicleType)
                .WithMany()
                .HasForeignKey(s => s.VehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tariff>(entity =>
        {
            entity.HasOne(t => t.Zone)
                .WithMany(z => z.Tariffs)
                .HasForeignKey(t => t.ZoneId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.Parking)
                .WithMany(p => p.Tariffs)
                .HasForeignKey(t => t.ParkingId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Tariff_ZoneOrParking", "([ZoneId] IS NULL AND [ParkingId] IS NOT NULL) OR ([ZoneId] IS NOT NULL AND [ParkingId] IS NULL)");
                t.HasCheckConstraint("CK_Tariff_HourlyRate", "[HourlyRate] >= 0");
            });
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasOne(e => e.Parking)
                .WithMany(p => p.Events)
                .HasForeignKey(e => e.ParkingId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Event_Period", "[EndTime] > [StartTime]");
                t.HasCheckConstraint("CK_Event_ReservedSpotsCount", "[ReservedSpotsCount] > 0");
            });
        });
    }

    private static void ConfigureReservations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasIndex(r => r.Code).IsUnique();
            entity.HasIndex(r => new { r.ParkingSpotId, r.StartTime, r.EndTime });
            entity.HasIndex(r => new { r.UserId, r.StartTime });

            entity.HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.ParkingSpot)
                .WithMany(s => s.Reservations)
                .HasForeignKey(r => r.ParkingSpotId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Vehicle)
                .WithMany()
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Status)
                .WithMany()
                .HasForeignKey(r => r.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Event)
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.PromoCode)
                .WithMany()
                .HasForeignKey(r => r.PromoCodeId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Subscription)
                .WithMany()
                .HasForeignKey(r => r.SubscriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Reservation_Period", "[EndTime] > [StartTime]");
                t.HasCheckConstraint("CK_Reservation_TotalPrice", "[TotalPrice] >= 0");
            });
        });

        modelBuilder.Entity<ReservationAuditLog>(entity =>
        {
            entity.HasIndex(a => new { a.ReservationId, a.ChangedAt });
            entity.HasOne(a => a.Reservation)
                .WithMany(r => r.AuditLogs)
                .HasForeignKey(a => a.ReservationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.FromStatus)
                .WithMany()
                .HasForeignKey(a => a.FromStatusId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.ToStatus)
                .WithMany()
                .HasForeignKey(a => a.ToStatusId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.ChangedByUser)
                .WithMany()
                .HasForeignKey(a => a.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurePayments(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasIndex(p => p.StripePaymentIntentId).IsUnique();

            // At most one successful payment per reservation (prevents paying twice).
            entity.HasIndex(p => p.ReservationId)
                .IsUnique()
                .HasFilter($"[ReservationId] IS NOT NULL AND [Status] = {(int)PaymentStatus.Succeeded}")
                .HasDatabaseName("UX_Payment_Reservation_Succeeded");

            entity.HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(p => p.Reservation)
                .WithMany(r => r.Payments)
                .HasForeignKey(p => p.ReservationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(p => p.Subscription)
                .WithMany()
                .HasForeignKey(p => p.SubscriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Payment_Target", "([ReservationId] IS NOT NULL AND [SubscriptionId] IS NULL) OR ([ReservationId] IS NULL AND [SubscriptionId] IS NOT NULL)");
                t.HasCheckConstraint("CK_Payment_Amount", "[Amount] > 0");
            });
        });

        modelBuilder.Entity<Refund>(entity =>
        {
            entity.HasIndex(r => r.StripeRefundId).IsUnique().HasFilter("[StripeRefundId] IS NOT NULL");
            entity.HasOne(r => r.Payment)
                .WithMany(p => p.Refunds)
                .HasForeignKey(r => r.PaymentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Reservation)
                .WithMany(res => res.Refunds)
                .HasForeignKey(r => r.ReservationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.RequestedByUser)
                .WithMany()
                .HasForeignKey(r => r.RequestedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Refund_Amount", "[Amount] >= 0");
                t.HasCheckConstraint("CK_Refund_Percent", "[Percent] BETWEEN 0 AND 100");
            });
        });
    }

    private static void ConfigureOtherMainTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt });
            entity.HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(n => n.Reservation)
                .WithMany()
                .HasForeignKey(n => n.ReservationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasIndex(r => new { r.UserId, r.ParkingId }).IsUnique();
            entity.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Parking)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ParkingId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Reservation)
                .WithMany()
                .HasForeignKey(r => r.ReservationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(s => s.SubscriptionPlan)
                .WithMany()
                .HasForeignKey(s => s.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(s => s.Parking)
                .WithMany()
                .HasForeignKey(s => s.ParkingId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(s => s.Zone)
                .WithMany()
                .HasForeignKey(s => s.ZoneId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t => t.HasCheckConstraint("CK_Subscription_ParkingOrZone", "([ParkingId] IS NULL AND [ZoneId] IS NOT NULL) OR ([ParkingId] IS NOT NULL AND [ZoneId] IS NULL)"));
        });

        modelBuilder.Entity<PromoCode>(entity =>
        {
            entity.HasIndex(p => p.Code).IsUnique();
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_PromoCode_DiscountValue", "[DiscountValue] > 0");
                t.HasCheckConstraint("CK_PromoCode_Period", "[ValidTo] > [ValidFrom]");
            });
        });

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.HasIndex(a => a.PublishedAt);
            entity.HasOne(a => a.City)
                .WithMany()
                .HasForeignKey(a => a.CityId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.CreatedByUser)
                .WithMany()
                .HasForeignKey(a => a.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureInfrastructureTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(t => t.TokenHash).IsUnique();
            entity.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RevokedAccessToken>().HasIndex(t => t.Jti).IsUnique();

        modelBuilder.Entity<PasswordResetToken>()
            .HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
