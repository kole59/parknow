using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ParkNow.Services.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PromoCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DiscountType = table.Column<int>(type: "int", nullable: false),
                    DiscountValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaxUses = table.Column<int>(type: "int", nullable: true),
                    UsedCount = table.Column<int>(type: "int", nullable: false),
                    MinReservationAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromoCodes", x => x.Id);
                    table.CheckConstraint("CK_PromoCode_DiscountValue", "[DiscountValue] > 0");
                    table.CheckConstraint("CK_PromoCode_Period", "[ValidTo] > [ValidFrom]");
                });

            migrationBuilder.CreateTable(
                name: "ReservationStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ColorHex = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RevokedAccessTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Jti = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RevokedAccessTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountPercent = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionPlans", x => x.Id);
                    table.CheckConstraint("CK_SubscriptionPlan_DiscountPercent", "[DiscountPercent] BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_SubscriptionPlan_DurationDays", "[DurationDays] > 0");
                });

            migrationBuilder.CreateTable(
                name: "VehicleTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordSalt = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ProfileImage = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ProfileImageMimeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Zones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    ColorHex = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Zones_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Announcements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Image = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ImageMimeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Announcements_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Announcements_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PasswordResetTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CodeHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasswordResetTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PasswordResetTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    DateAssigned = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    VehicleTypeId = table.Column<int>(type: "int", nullable: false),
                    LicensePlate = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Nickname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vehicles_VehicleTypes_VehicleTypeId",
                        column: x => x.VehicleTypeId,
                        principalTable: "VehicleTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Parkings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    BaseHourlyRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DailyMaxPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    OpenFrom = table.Column<TimeOnly>(type: "time", nullable: true),
                    OpenTo = table.Column<TimeOnly>(type: "time", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parkings", x => x.Id);
                    table.CheckConstraint("CK_Parking_BaseHourlyRate", "[BaseHourlyRate] >= 0");
                    table.CheckConstraint("CK_Parking_Latitude", "[Latitude] BETWEEN -90 AND 90");
                    table.CheckConstraint("CK_Parking_Longitude", "[Longitude] BETWEEN -180 AND 180");
                    table.ForeignKey(
                        name: "FK_Parkings_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Parkings_Zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Image = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ImageMimeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ParkingId = table.Column<int>(type: "int", nullable: false),
                    ReservedSpotsCount = table.Column<int>(type: "int", nullable: false),
                    SpecialHourlyRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                    table.CheckConstraint("CK_Event_Period", "[EndTime] > [StartTime]");
                    table.CheckConstraint("CK_Event_ReservedSpotsCount", "[ReservedSpotsCount] > 0");
                    table.ForeignKey(
                        name: "FK_Events_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ParkingId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParkingImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParkingId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    MimeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsCover = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParkingImages_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParkingSpots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParkingId = table.Column<int>(type: "int", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    VehicleTypeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingSpots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParkingSpots_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParkingSpots_VehicleTypes_VehicleTypeId",
                        column: x => x.VehicleTypeId,
                        principalTable: "VehicleTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Subscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SubscriptionPlanId = table.Column<int>(type: "int", nullable: false),
                    ParkingId = table.Column<int>(type: "int", nullable: true),
                    ZoneId = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PricePaid = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountPercent = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscriptions", x => x.Id);
                    table.CheckConstraint("CK_Subscription_ParkingOrZone", "([ParkingId] IS NULL AND [ZoneId] IS NOT NULL) OR ([ParkingId] IS NOT NULL AND [ZoneId] IS NULL)");
                    table.ForeignKey(
                        name: "FK_Subscriptions_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subscriptions_SubscriptionPlans_SubscriptionPlanId",
                        column: x => x.SubscriptionPlanId,
                        principalTable: "SubscriptionPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subscriptions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subscriptions_Zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tariffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ZoneId = table.Column<int>(type: "int", nullable: true),
                    ParkingId = table.Column<int>(type: "int", nullable: true),
                    DayType = table.Column<int>(type: "int", nullable: false),
                    TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                    TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tariffs", x => x.Id);
                    table.CheckConstraint("CK_Tariff_HourlyRate", "[HourlyRate] >= 0");
                    table.CheckConstraint("CK_Tariff_ZoneOrParking", "([ZoneId] IS NULL AND [ParkingId] IS NOT NULL) OR ([ZoneId] IS NOT NULL AND [ParkingId] IS NULL)");
                    table.ForeignKey(
                        name: "FK_Tariffs_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tariffs_Zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ParkingSpotId = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: true),
                    PromoCodeId = table.Column<int>(type: "int", nullable: true),
                    SubscriptionId = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentDeadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BasePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SubscriptionDiscount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PromoDiscount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AppliedTariffSummary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.CheckConstraint("CK_Reservation_Period", "[EndTime] > [StartTime]");
                    table.CheckConstraint("CK_Reservation_TotalPrice", "[TotalPrice] >= 0");
                    table.ForeignKey(
                        name: "FK_Reservations_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_ParkingSpots_ParkingSpotId",
                        column: x => x.ParkingSpotId,
                        principalTable: "ParkingSpots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_PromoCodes_PromoCodeId",
                        column: x => x.PromoCodeId,
                        principalTable: "PromoCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_ReservationStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "ReservationStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ReservationId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Purpose = table.Column<int>(type: "int", nullable: false),
                    ReservationId = table.Column<int>(type: "int", nullable: true),
                    SubscriptionId = table.Column<int>(type: "int", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AmountReceived = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    StripePaymentIntentId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StripeChargeId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    FailureMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.CheckConstraint("CK_Payment_Amount", "[Amount] > 0");
                    table.CheckConstraint("CK_Payment_Target", "([ReservationId] IS NOT NULL AND [SubscriptionId] IS NULL) OR ([ReservationId] IS NULL AND [SubscriptionId] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_Payments_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReservationAuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservationId = table.Column<int>(type: "int", nullable: false),
                    FromStatusId = table.Column<int>(type: "int", nullable: true),
                    ToStatusId = table.Column<int>(type: "int", nullable: false),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationAuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReservationAuditLogs_ReservationStatuses_FromStatusId",
                        column: x => x.FromStatusId,
                        principalTable: "ReservationStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservationAuditLogs_ReservationStatuses_ToStatusId",
                        column: x => x.ToStatusId,
                        principalTable: "ReservationStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservationAuditLogs_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservationAuditLogs_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ParkingId = table.Column<int>(type: "int", nullable: false),
                    ReservationId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.CheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_Reviews_Parkings_ParkingId",
                        column: x => x.ParkingId,
                        principalTable: "Parkings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Refunds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<int>(type: "int", nullable: false),
                    ReservationId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Percent = table.Column<int>(type: "int", nullable: false),
                    StripeRefundId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RequestedByUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Refunds", x => x.Id);
                    table.CheckConstraint("CK_Refund_Amount", "[Amount] >= 0");
                    table.CheckConstraint("CK_Refund_Percent", "[Percent] BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_Refunds_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Refunds_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Refunds_Users_RequestedByUserId",
                        column: x => x.RequestedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "IsActive", "Name", "PostalCode" },
                values: new object[,]
                {
                    { 1, true, "Sarajevo", "71000" },
                    { 2, true, "Mostar", "88000" },
                    { 3, true, "Banja Luka", "78000" },
                    { 4, true, "Tuzla", "75000" },
                    { 5, true, "Zenica", "72000" },
                    { 6, true, "Bihać", "77000" },
                    { 7, true, "Trebinje", "89101" },
                    { 8, true, "Brčko", "76100" }
                });

            migrationBuilder.InsertData(
                table: "PromoCodes",
                columns: new[] { "Id", "Code", "Description", "DiscountType", "DiscountValue", "IsActive", "MaxUses", "MinReservationAmount", "UsedCount", "ValidFrom", "ValidTo" },
                values: new object[,]
                {
                    { 1, "PARKNOW10", "10% popusta na sve rezervacije", 1, 10.00m, true, null, null, 13, new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 31, 22, 59, 0, 0, DateTimeKind.Utc) },
                    { 2, "DOBRODOSLI5", "5 KM popusta za nove korisnike", 2, 5.00m, true, 500, 8.00m, 2, new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 31, 22, 59, 0, 0, DateTimeKind.Utc) },
                    { 3, "LJETO20", "Ljetna akcija 20%", 1, 20.00m, true, 200, null, 4, new DateTime(2026, 5, 31, 22, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 31, 21, 59, 0, 0, DateTimeKind.Utc) },
                    { 4, "EVENT15", "15% popusta za rezervacije na događajima", 1, 15.00m, true, 300, null, 0, new DateTime(2026, 11, 30, 23, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 6, 30, 21, 59, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "ReservationStatuses",
                columns: new[] { "Id", "Code", "ColorHex", "Name" },
                values: new object[,]
                {
                    { 1, 1, "#F9A825", "Na čekanju" },
                    { 2, 2, "#2E7D32", "Potvrđeno" },
                    { 3, 3, "#757575", "Završeno" },
                    { 4, 4, "#C62828", "Otkazano" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Administrator sistema (desktop aplikacija)", "Admin" },
                    { 2, "Korisnik mobilne aplikacije", "User" }
                });

            migrationBuilder.InsertData(
                table: "SubscriptionPlans",
                columns: new[] { "Id", "DiscountPercent", "DurationDays", "IsActive", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 20, 30, true, "Mjesečna", 60.00m },
                    { 2, 30, 365, true, "Godišnja", 600.00m }
                });

            migrationBuilder.InsertData(
                table: "VehicleTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Osobni automobil" },
                    { 2, "Kombi" },
                    { 3, "Motocikl" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CityId", "CreatedAt", "Email", "FirstName", "IsActive", "IsBlocked", "LastLoginAt", "LastName", "PasswordHash", "PasswordSalt", "PhoneNumber", "ProfileImage", "ProfileImageMimeType", "Username" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Utc), "desktop@parknow.ba", "Admin", true, false, null, "Desktop", "Luyu+XaOFRqvBBPStjyyq14tXpMW4Q7tLgV/w9yzZfo=", "3PJqIQedY2FSRi+DfgbQeA==", "+38761000001", null, "image/jpeg", "desktop" },
                    { 2, 1, new DateTime(2026, 1, 21, 10, 0, 0, 0, DateTimeKind.Utc), "mobile@parknow.ba", "Mobilni", true, false, null, "Korisnik", "Q6s+MRpTrk5ksqa2wRAQGUdfs96VlosQghd0DhPO1Ew=", "KCeSw6x5HgYggSQuVh8rtw==", "+38761000002", null, "image/jpeg", "mobile" },
                    { 3, 1, new DateTime(2026, 2, 1, 11, 0, 0, 0, DateTimeKind.Utc), "amina.hodzic@parknow.ba", "Amina", true, false, null, "Hodžić", "FCkfVuAd+tS3N4pgrCfXBbpSirKW/XwJ1s1GRPBn7nc=", "PN2wkauhO+hyD+lGVgFR5A==", "+38761123456", null, "image/jpeg", "amina.hodzic" },
                    { 4, 1, new DateTime(2026, 2, 12, 12, 0, 0, 0, DateTimeKind.Utc), "emir.begic@parknow.ba", "Emir", true, false, null, "Begić", "hh/NrZHZLiT8GuOn6+6x/PW12EZhDuf+MdnZFCMNlO4=", "K4RWrFubZGdSvE7JKliZjw==", "+38762234567", null, "image/jpeg", "emir.begic" },
                    { 5, 2, new DateTime(2026, 2, 23, 13, 0, 0, 0, DateTimeKind.Utc), "lejla.kovacevic@parknow.ba", "Lejla", true, false, null, "Kovačević", "gNsRgTKqbkczuMzf7GQ4oZ/dIE1t2RBlVsGj1ZtL5Jk=", "fERwFM/hudh6QSr5nCrpSA==", "+38763345678", null, "image/jpeg", "lejla.kovacevic" },
                    { 6, 2, new DateTime(2026, 3, 6, 14, 0, 0, 0, DateTimeKind.Utc), "tarik.mehmedovic@parknow.ba", "Tarik", true, false, null, "Mehmedović", "Tn1/9/SutLhQ2fHMiraoejCld4YRXC4g6Z7EpjFK1rE=", "e0frFeIZumDTbqrxd3g6fg==", "+38761456789", null, "image/jpeg", "tarik.mehmedovic" },
                    { 7, 2, new DateTime(2026, 3, 17, 15, 0, 0, 0, DateTimeKind.Utc), "ivana.maric@parknow.ba", "Ivana", true, false, null, "Marić", "hko4fKy1HZlPfWyRzf2+cmQDKM/tDoMvmtAHXfXJ93k=", "ORqecmqL3Ws43z9dtjeHYQ==", "+38763567890", null, "image/jpeg", "ivana.maric" },
                    { 8, 3, new DateTime(2026, 3, 28, 16, 0, 0, 0, DateTimeKind.Utc), "nikola.petrovic@parknow.ba", "Nikola", true, false, null, "Petrović", "Q5wBH4jDaUgJlFkR+a0IhRmO7iYc/Dr7kt7UFXUJaRE=", "FehP5MkPiDcZbAK+BryObQ==", "+38765678901", null, "image/jpeg", "nikola.petrovic" },
                    { 9, 4, new DateTime(2026, 4, 8, 16, 0, 0, 0, DateTimeKind.Utc), "selma.alic@parknow.ba", "Selma", true, false, null, "Alić", "pGLpSfF88exGyvzGVzdVWaEChJq3vbj8GWIW7Q7/VOE=", "mKqTNMvyQLPRbXz4N+xsWg==", "+38762789012", null, "image/jpeg", "selma.alic" },
                    { 10, 5, new DateTime(2026, 4, 19, 17, 0, 0, 0, DateTimeKind.Utc), "haris.mujic@parknow.ba", "Haris", true, false, null, "Mujić", "+qmr5NXPs6XTARJSFuXFkpZz60Lxlp+mVPKkfRius8o=", "PinN09RszYD8AYHvYaMc3Q==", "+38761890123", null, "image/jpeg", "haris.mujic" },
                    { 11, 7, new DateTime(2026, 4, 30, 18, 0, 0, 0, DateTimeKind.Utc), "marko.juric@parknow.ba", "Marko", true, false, null, "Jurić", "KkVkNKCRufb66vVAU0HHdTnomqqvNdlcbG0L8CZgxYo=", "fM30nDh3X6hLHIiLsSbcBg==", "+38763901234", null, "image/jpeg", "marko.juric" },
                    { 12, 1, new DateTime(2026, 5, 11, 19, 0, 0, 0, DateTimeKind.Utc), "dzenana.softic@parknow.ba", "Dženana", true, false, null, "Softić", "DLh46hDDZVvgX5zaAY5tI+WjVgdq0t4YfQ7sXql3fRA=", "Bufp4tsuDIN3ITU5Ul7PJA==", "+38762012345", null, "image/jpeg", "dzenana.softic" }
                });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "CityId", "ColorHex", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 1, "#D32F2F", "Uži centar grada Sarajevo", "Zona A" },
                    { 2, 1, "#FBC02D", "Šire gradsko područje, Sarajevo", "Zona B" },
                    { 3, 2, "#D32F2F", "Uži centar grada Mostar", "Zona A" },
                    { 4, 2, "#FBC02D", "Šire gradsko područje, Mostar", "Zona B" },
                    { 5, 3, "#D32F2F", "Uži centar grada Banja Luka", "Zona A" },
                    { 6, 3, "#FBC02D", "Šire gradsko područje, Banja Luka", "Zona B" },
                    { 7, 4, "#D32F2F", "Uži centar grada Tuzla", "Zona A" },
                    { 8, 4, "#FBC02D", "Šire gradsko područje, Tuzla", "Zona B" },
                    { 9, 5, "#D32F2F", "Uži centar grada Zenica", "Zona A" },
                    { 10, 5, "#FBC02D", "Šire gradsko područje, Zenica", "Zona B" },
                    { 11, 6, "#D32F2F", "Uži centar grada Bihać", "Zona A" },
                    { 12, 6, "#FBC02D", "Šire gradsko područje, Bihać", "Zona B" },
                    { 13, 7, "#D32F2F", "Uži centar grada Trebinje", "Zona A" },
                    { 14, 7, "#FBC02D", "Šire gradsko područje, Trebinje", "Zona B" },
                    { 15, 8, "#D32F2F", "Uži centar grada Brčko", "Zona A" },
                    { 16, 8, "#FBC02D", "Šire gradsko područje, Brčko", "Zona B" },
                    { 17, 1, "#6A1B9A", "Garaže u samom centru Sarajeva", "Premium" },
                    { 18, 2, "#6A1B9A", "Garaže u samom centru Mostara", "Premium" }
                });

            migrationBuilder.InsertData(
                table: "Announcements",
                columns: new[] { "Id", "CityId", "Content", "CreatedByUserId", "Image", "ImageMimeType", "PublishedAt", "Title" },
                values: new object[,]
                {
                    { 1, null, "PARKNOW BIH vam omogućava da pronađete i rezervišete parking mjesto u gradovima širom Bosne i Hercegovine. Rezervacija se plaća karticom, a potvrdu dobijate odmah u aplikaciji i na e-mail.", 1, null, "image/jpeg", new DateTime(2026, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Dobro došli u PARKNOW BIH" },
                    { 2, 2, "Garaža Rondo je sada dostupna za rezervaciju. Natkrivena mjesta, video nadzor 0-24 i popust uz godišnju pretplatu.", 1, null, "image/jpeg", new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Nova garaža u Mostaru" },
                    { 3, null, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", 1, null, "image/jpeg", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), "Zimski režim parkiranja" },
                    { 4, 1, "Uz mjesečnu pretplatu za Zonu A u Sarajevu ostvarujete 20% popusta na svaku rezervaciju.", 1, null, "image/jpeg", new DateTime(2026, 12, 4, 11, 0, 0, 0, DateTimeKind.Utc), "Mjesečna pretplata u Sarajevu" }
                });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "Body", "CreatedAt", "IsRead", "ReadAt", "ReservationId", "Title", "Type", "UserId" },
                values: new object[,]
                {
                    { 1, "Vaša pretplata „Godišnja” je aktivna do 01.03.2027.", new DateTime(2026, 3, 1, 7, 1, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 3, 1, 11, 44, 0, 0, DateTimeKind.Utc), null, "Pretplata aktivirana", 9, 5 },
                    { 9, "Vaša pretplata „Mjesečna” je aktivna do 02.12.2026.", new DateTime(2026, 11, 2, 11, 1, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 2, 14, 23, 0, 0, DateTimeKind.Utc), null, "Pretplata aktivirana", 9, 9 },
                    { 20, "Vaša pretplata „Mjesečna” je aktivna do 20.12.2026.", new DateTime(2026, 11, 20, 8, 1, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 20, 12, 2, 0, 0, DateTimeKind.Utc), null, "Pretplata aktivirana", 9, 2 },
                    { 36, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Zimski režim parkiranja", 10, 2 },
                    { 37, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Zimski režim parkiranja", 10, 3 },
                    { 38, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Zimski režim parkiranja", 10, 4 },
                    { 39, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Zimski režim parkiranja", 10, 5 },
                    { 40, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 1, 8, 16, 0, 0, DateTimeKind.Utc), null, "Zimski režim parkiranja", 10, 6 },
                    { 41, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 1, 7, 28, 0, 0, DateTimeKind.Utc), null, "Zimski režim parkiranja", 10, 7 },
                    { 42, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Zimski režim parkiranja", 10, 8 },
                    { 43, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 1, 10, 58, 0, 0, DateTimeKind.Utc), null, "Zimski režim parkiranja", 10, 9 },
                    { 44, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 1, 9, 21, 0, 0, DateTimeKind.Utc), null, "Zimski režim parkiranja", 10, 10 },
                    { 45, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 1, 11, 34, 0, 0, DateTimeKind.Utc), null, "Zimski režim parkiranja", 10, 11 },
                    { 46, "Zbog najavljenih snježnih padavina moguće je privremeno zatvaranje dijela otvorenih parkinga. Pratite obavijesti u aplikaciji.", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Utc), null, "Zimski režim parkiranja", 10, 12 },
                    { 50, "Uz mjesečnu pretplatu za Zonu A u Sarajevu ostvarujete 20% popusta na svaku rezervaciju.", new DateTime(2026, 12, 4, 11, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Mjesečna pretplata u Sarajevu", 10, 2 },
                    { 51, "Uz mjesečnu pretplatu za Zonu A u Sarajevu ostvarujete 20% popusta na svaku rezervaciju.", new DateTime(2026, 12, 4, 11, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Mjesečna pretplata u Sarajevu", 10, 3 },
                    { 52, "Uz mjesečnu pretplatu za Zonu A u Sarajevu ostvarujete 20% popusta na svaku rezervaciju.", new DateTime(2026, 12, 4, 11, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 4, 13, 39, 0, 0, DateTimeKind.Utc), null, "Mjesečna pretplata u Sarajevu", 10, 4 },
                    { 53, "Uz mjesečnu pretplatu za Zonu A u Sarajevu ostvarujete 20% popusta na svaku rezervaciju.", new DateTime(2026, 12, 4, 11, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Mjesečna pretplata u Sarajevu", 10, 12 }
                });

            migrationBuilder.InsertData(
                table: "Parkings",
                columns: new[] { "Id", "Address", "BaseHourlyRate", "CityId", "CreatedAt", "DailyMaxPrice", "Description", "IsActive", "Latitude", "Longitude", "Name", "OpenFrom", "OpenTo", "UpdatedAt", "ZoneId" },
                values: new object[,]
                {
                    { 1, "Terezija bb", 2.00m, 1, new DateTime(2026, 1, 6, 7, 0, 0, 0, DateTimeKind.Utc), 20.00m, "Otvoreni parking uz Dom mladih i Skenderiju, blizu Miljacke.", true, 43.854700000000001, 18.410699999999999, "Skenderija", null, null, null, 1 },
                    { 2, "Trg djece Sarajeva 1", 3.00m, 1, new DateTime(2026, 1, 7, 7, 0, 0, 0, DateTimeKind.Utc), 30.00m, "Podzemna garaža u centru grada, direktan ulaz u tržni centar.", true, 43.859099999999998, 18.412500000000001, "Garaža BBI", new TimeOnly(6, 0, 0), new TimeOnly(23, 0, 0), null, 17 },
                    { 3, "Zmaja od Bosne 4", 2.00m, 1, new DateTime(2026, 1, 8, 7, 0, 0, 0, DateTimeKind.Utc), 20.00m, "Parking uz poslovne zgrade na Marijin Dvoru.", true, 43.856200000000001, 18.401499999999999, "Marijin Dvor", null, null, null, 1 },
                    { 4, "Obala Kulina bana 20", 2.00m, 1, new DateTime(2026, 1, 9, 7, 0, 0, 0, DateTimeKind.Utc), 20.00m, "Najbliži parking starom gradu i Sebilju.", true, 43.859699999999997, 18.431000000000001, "Baščaršija", null, null, null, 1 },
                    { 5, "Zagrebačka 12", 1.00m, 1, new DateTime(2026, 1, 10, 7, 0, 0, 0, DateTimeKind.Utc), 10.00m, "Stambeno naselje, mirna lokacija sa dosta mjesta.", true, 43.848399999999998, 18.391999999999999, "Grbavica", null, null, null, 2 },
                    { 6, "Bulevar Meše Selimovića 85", 1.00m, 1, new DateTime(2026, 1, 11, 7, 0, 0, 0, DateTimeKind.Utc), 10.00m, "Parking uz glavnu saobraćajnicu i tramvajsku stanicu.", true, 43.849499999999999, 18.356000000000002, "Otoka", null, null, null, 2 },
                    { 7, "Rade Bitange 2", 2.00m, 2, new DateTime(2026, 1, 12, 7, 0, 0, 0, DateTimeKind.Utc), 20.00m, "Parking na nekoliko minuta hoda od Starog mosta.", true, 43.337499999999999, 17.815000000000001, "Stari Most", null, null, null, 3 },
                    { 8, "Kralja Petra Krešimira IV 5", 3.00m, 2, new DateTime(2026, 1, 13, 7, 0, 0, 0, DateTimeKind.Utc), 30.00m, "Natkrivena garaža kod Ronda, video nadzor 0-24.", true, 43.345999999999997, 17.802, "Garaža Rondo", new TimeOnly(6, 0, 0), new TimeOnly(23, 0, 0), null, 18 },
                    { 9, "Bulevar narodne revolucije 30", 1.00m, 2, new DateTime(2026, 1, 14, 7, 0, 0, 0, DateTimeKind.Utc), 10.00m, "Parking duž Bulevara, pogodan za cjelodnevno parkiranje.", true, 43.341999999999999, 17.808499999999999, "Bulevar", null, null, null, 4 },
                    { 10, "Bijeli Brijeg bb", 1.00m, 2, new DateTime(2026, 1, 15, 7, 0, 0, 0, DateTimeKind.Utc), 10.00m, "Veliki otvoreni parking uz stadion.", true, 43.350000000000001, 17.798999999999999, "Stadion Bijeli Brijeg", null, null, null, 4 },
                    { 11, "Gospodska ulica 8", 2.00m, 3, new DateTime(2026, 1, 16, 7, 0, 0, 0, DateTimeKind.Utc), 20.00m, "Parking u pješačkoj zoni centra Banje Luke.", true, 44.773499999999999, 17.190999999999999, "Gospodska", null, null, null, 5 },
                    { 12, "Kralja Petra I Karađorđevića 3", 2.00m, 3, new DateTime(2026, 1, 17, 7, 0, 0, 0, DateTimeKind.Utc), 20.00m, "Parking uz tvrđavu Kastel i obalu Vrbasa.", true, 44.768999999999998, 17.193000000000001, "Kastel", null, null, null, 5 },
                    { 13, "Bulevar vojvode Živojina Mišića 20", 1.00m, 3, new DateTime(2026, 1, 18, 7, 0, 0, 0, DateTimeKind.Utc), 10.00m, "Parking uz sportsku dvoranu Borik.", true, 44.780999999999999, 17.209, "Borik", null, null, null, 6 },
                    { 14, "Trg slobode 4", 1.60m, 4, new DateTime(2026, 1, 19, 7, 0, 0, 0, DateTimeKind.Utc), 16.00m, "Centralni parking Tuzle, blizu Panonskih jezera.", true, 44.538499999999999, 18.675999999999998, "Trg slobode", null, null, null, 7 },
                    { 15, "Mejdan bb", 0.80m, 4, new DateTime(2026, 1, 20, 7, 0, 0, 0, DateTimeKind.Utc), 8.00m, "Parking uz sportsko-rekreativni centar Mejdan.", true, 44.530000000000001, 18.690000000000001, "Mejdan", null, null, null, 8 },
                    { 16, "Kamberovića polje bb", 1.60m, 5, new DateTime(2026, 1, 21, 7, 0, 0, 0, DateTimeKind.Utc), 16.00m, "Parking u centru Zenice, uz šetalište.", true, 44.201999999999998, 17.907, "Kamberovića polje", null, null, null, 9 },
                    { 17, "Bosanska 10", 1.40m, 6, new DateTime(2026, 1, 22, 7, 0, 0, 0, DateTimeKind.Utc), 14.00m, "Parking u centru Bihaća, blizu Une.", true, 44.816000000000003, 15.869999999999999, "Centar Bihać", null, null, null, 11 },
                    { 18, "Trg slobode 2", 1.40m, 7, new DateTime(2026, 1, 23, 7, 0, 0, 0, DateTimeKind.Utc), 14.00m, "Parking ispod platana u starom dijelu Trebinja.", true, 42.710999999999999, 18.344000000000001, "Platani", null, null, null, 13 },
                    { 19, "Bulevar mira 1", 1.40m, 8, new DateTime(2026, 1, 24, 7, 0, 0, 0, DateTimeKind.Utc), 14.00m, "Parking u centru Brčkog, uz zgradu Vlade Distrikta.", true, 44.872, 18.809999999999999, "Distrikt centar", null, null, null, 15 },
                    { 20, "Kurta Schorka 36", 1.00m, 1, new DateTime(2026, 1, 25, 7, 0, 0, 0, DateTimeKind.Utc), 25.00m, "Parking za duži boravak uz Međunarodni aerodrom Sarajevo.", true, 43.8247, 18.331499999999998, "Aerodrom", null, null, null, 2 }
                });

            migrationBuilder.InsertData(
                table: "Subscriptions",
                columns: new[] { "Id", "CreatedAt", "DiscountPercent", "EndDate", "ParkingId", "PricePaid", "StartDate", "Status", "SubscriptionPlanId", "UserId", "ZoneId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 20, 7, 55, 0, 0, DateTimeKind.Utc), 20, new DateTime(2026, 12, 20, 8, 0, 0, 0, DateTimeKind.Utc), null, 60.00m, new DateTime(2026, 11, 20, 8, 0, 0, 0, DateTimeKind.Utc), 2, 1, 2, 1 },
                    { 3, new DateTime(2026, 8, 1, 7, 55, 0, 0, DateTimeKind.Utc), 20, new DateTime(2026, 8, 31, 8, 0, 0, 0, DateTimeKind.Utc), null, 60.00m, new DateTime(2026, 8, 1, 8, 0, 0, 0, DateTimeKind.Utc), 3, 1, 3, 1 }
                });

            migrationBuilder.InsertData(
                table: "Tariffs",
                columns: new[] { "Id", "DayType", "HourlyRate", "IsActive", "Name", "ParkingId", "TimeFrom", "TimeTo", "ValidFrom", "ValidTo", "ZoneId" },
                values: new object[,]
                {
                    { 1, 1, 1.60m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 1 },
                    { 2, 1, 2.00m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 1 },
                    { 3, 1, 1.00m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 1 },
                    { 4, 2, 1.40m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 1 },
                    { 5, 3, 1.00m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 1 },
                    { 6, 1, 0.80m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 2 },
                    { 7, 1, 1.00m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 2 },
                    { 8, 1, 0.50m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 2 },
                    { 9, 2, 0.70m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 2 },
                    { 10, 3, 0.50m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 2 },
                    { 11, 1, 1.60m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 3 },
                    { 12, 1, 2.00m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 3 },
                    { 13, 1, 1.00m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 3 },
                    { 14, 2, 1.40m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 3 },
                    { 15, 3, 1.00m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 3 },
                    { 16, 1, 0.80m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 4 },
                    { 17, 1, 1.00m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 4 },
                    { 18, 1, 0.50m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 4 },
                    { 19, 2, 0.70m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 4 },
                    { 20, 3, 0.50m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 4 },
                    { 21, 1, 1.60m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 5 },
                    { 22, 1, 2.00m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 5 },
                    { 23, 1, 1.00m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 5 },
                    { 24, 2, 1.40m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 5 },
                    { 25, 3, 1.00m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 5 },
                    { 26, 1, 0.80m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 6 },
                    { 27, 1, 1.00m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 6 },
                    { 28, 1, 0.50m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 6 },
                    { 29, 2, 0.70m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 6 },
                    { 30, 3, 0.50m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 6 },
                    { 31, 1, 1.28m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 7 },
                    { 32, 1, 1.60m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 7 },
                    { 33, 1, 0.80m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 7 },
                    { 34, 2, 1.12m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 7 },
                    { 35, 3, 0.80m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 7 },
                    { 36, 1, 0.64m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 8 },
                    { 37, 1, 0.80m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 8 },
                    { 38, 1, 0.40m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 8 },
                    { 39, 2, 0.56m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 8 },
                    { 40, 3, 0.40m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 8 },
                    { 41, 1, 1.28m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 9 },
                    { 42, 1, 1.60m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 9 },
                    { 43, 1, 0.80m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 9 },
                    { 44, 2, 1.12m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 9 },
                    { 45, 3, 0.80m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 9 },
                    { 46, 1, 0.64m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 10 },
                    { 47, 1, 0.80m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 10 },
                    { 48, 1, 0.40m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 10 },
                    { 49, 2, 0.56m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 10 },
                    { 50, 3, 0.40m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 10 },
                    { 51, 1, 1.12m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 11 },
                    { 52, 1, 1.40m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 11 },
                    { 53, 1, 0.70m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 11 },
                    { 54, 2, 0.98m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 11 },
                    { 55, 3, 0.70m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 11 },
                    { 56, 1, 0.56m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 12 },
                    { 57, 1, 0.70m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 12 },
                    { 58, 1, 0.35m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 12 },
                    { 59, 2, 0.49m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 12 },
                    { 60, 3, 0.35m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 12 },
                    { 61, 1, 1.12m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 13 },
                    { 62, 1, 1.40m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 13 },
                    { 63, 1, 0.70m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 13 },
                    { 64, 2, 0.98m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 13 },
                    { 65, 3, 0.70m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 13 },
                    { 66, 1, 0.56m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 14 },
                    { 67, 1, 0.70m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 14 },
                    { 68, 1, 0.35m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 14 },
                    { 69, 2, 0.49m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 14 },
                    { 70, 3, 0.35m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 14 },
                    { 71, 1, 1.12m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 15 },
                    { 72, 1, 1.40m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 15 },
                    { 73, 1, 0.70m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 15 },
                    { 74, 2, 0.98m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 15 },
                    { 75, 3, 0.70m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 15 },
                    { 76, 1, 0.56m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 16 },
                    { 77, 1, 0.70m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 16 },
                    { 78, 1, 0.35m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 16 },
                    { 79, 2, 0.49m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 16 },
                    { 80, 3, 0.35m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 16 },
                    { 81, 1, 2.40m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 17 },
                    { 82, 1, 3.00m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 17 },
                    { 83, 1, 1.50m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 17 },
                    { 84, 2, 2.10m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 17 },
                    { 85, 3, 1.50m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 17 },
                    { 86, 1, 2.40m, true, "Jutarnja", null, new TimeOnly(6, 0, 0), new TimeOnly(10, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 18 },
                    { 87, 1, 3.00m, true, "Dnevna", null, new TimeOnly(10, 0, 0), new TimeOnly(20, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 18 },
                    { 88, 1, 1.50m, true, "Noćna", null, new TimeOnly(20, 0, 0), new TimeOnly(6, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 18 },
                    { 89, 2, 2.10m, true, "Vikend", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 18 },
                    { 90, 3, 1.50m, true, "Praznik", null, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, 18 }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "DateAssigned", "RoleId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Utc), 1, 1 },
                    { 2, new DateTime(2026, 1, 21, 10, 0, 0, 0, DateTimeKind.Utc), 2, 2 },
                    { 3, new DateTime(2026, 2, 1, 11, 0, 0, 0, DateTimeKind.Utc), 2, 3 },
                    { 4, new DateTime(2026, 2, 12, 12, 0, 0, 0, DateTimeKind.Utc), 2, 4 },
                    { 5, new DateTime(2026, 2, 23, 13, 0, 0, 0, DateTimeKind.Utc), 2, 5 },
                    { 6, new DateTime(2026, 3, 6, 14, 0, 0, 0, DateTimeKind.Utc), 2, 6 },
                    { 7, new DateTime(2026, 3, 17, 15, 0, 0, 0, DateTimeKind.Utc), 2, 7 },
                    { 8, new DateTime(2026, 3, 28, 16, 0, 0, 0, DateTimeKind.Utc), 2, 8 },
                    { 9, new DateTime(2026, 4, 8, 16, 0, 0, 0, DateTimeKind.Utc), 2, 9 },
                    { 10, new DateTime(2026, 4, 19, 17, 0, 0, 0, DateTimeKind.Utc), 2, 10 },
                    { 11, new DateTime(2026, 4, 30, 18, 0, 0, 0, DateTimeKind.Utc), 2, 11 },
                    { 12, new DateTime(2026, 5, 11, 19, 0, 0, 0, DateTimeKind.Utc), 1, 12 },
                    { 13, new DateTime(2026, 5, 11, 19, 0, 0, 0, DateTimeKind.Utc), 2, 12 }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "Color", "CreatedAt", "IsActive", "IsDefault", "LicensePlate", "Nickname", "UserId", "VehicleTypeId" },
                values: new object[,]
                {
                    { 1, "Siva", new DateTime(2026, 1, 21, 11, 0, 0, 0, DateTimeKind.Utc), true, true, "J38-J-533", "Moj auto", 2, 1 },
                    { 2, "Zelena", new DateTime(2026, 1, 21, 11, 0, 0, 0, DateTimeKind.Utc), true, false, "J24-J-499", "Drugi auto", 2, 1 },
                    { 3, "Bijela", new DateTime(2026, 2, 1, 12, 0, 0, 0, DateTimeKind.Utc), true, true, "O43-T-896", "Moj auto", 3, 1 },
                    { 4, "Crvena", new DateTime(2026, 2, 12, 13, 0, 0, 0, DateTimeKind.Utc), true, true, "M72-J-248", "Moj auto", 4, 1 },
                    { 5, "Plava", new DateTime(2026, 2, 12, 13, 0, 0, 0, DateTimeKind.Utc), true, false, "T51-A-922", "Drugi auto", 4, 1 },
                    { 6, "Siva", new DateTime(2026, 2, 23, 14, 0, 0, 0, DateTimeKind.Utc), true, true, "O48-K-589", "Moj auto", 5, 1 },
                    { 7, "Zelena", new DateTime(2026, 3, 6, 15, 0, 0, 0, DateTimeKind.Utc), true, true, "K73-M-444", "Moj auto", 6, 1 },
                    { 8, "Zelena", new DateTime(2026, 3, 6, 15, 0, 0, 0, DateTimeKind.Utc), true, false, "A44-M-771", "Motor", 6, 3 },
                    { 9, "Crvena", new DateTime(2026, 3, 17, 16, 0, 0, 0, DateTimeKind.Utc), true, true, "E12-K-787", "Moj auto", 7, 1 },
                    { 10, "Plava", new DateTime(2026, 3, 28, 17, 0, 0, 0, DateTimeKind.Utc), true, true, "K23-A-497", "Moj auto", 8, 1 },
                    { 11, "Plava", new DateTime(2026, 4, 8, 17, 0, 0, 0, DateTimeKind.Utc), true, true, "J44-A-780", "Moj auto", 9, 1 },
                    { 12, "Bijela", new DateTime(2026, 4, 19, 18, 0, 0, 0, DateTimeKind.Utc), true, true, "O54-J-950", "Moj auto", 10, 1 },
                    { 13, "Zelena", new DateTime(2026, 4, 30, 19, 0, 0, 0, DateTimeKind.Utc), true, true, "E72-M-334", "Moj auto", 11, 1 },
                    { 14, "Bijela", new DateTime(2026, 5, 11, 20, 0, 0, 0, DateTimeKind.Utc), true, true, "J47-J-739", "Moj auto", 12, 1 },
                    { 15, "Bijela", new DateTime(2026, 5, 11, 20, 0, 0, 0, DateTimeKind.Utc), true, false, "E75-E-796", "Službeni kombi", 12, 2 }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "CreatedAt", "Description", "EndTime", "Image", "ImageMimeType", "IsClosed", "Name", "ParkingId", "ReservedSpotsCount", "SpecialHourlyRate", "StartTime" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 21, 9, 0, 0, 0, DateTimeKind.Utc), "Veliki zimski koncert u dvorani Skenderija. Dio parkinga rezervisan je za posjetioce koncerta po posebnoj cijeni.", new DateTime(2027, 2, 13, 22, 30, 0, 0, DateTimeKind.Utc), null, "image/jpeg", false, "Koncert u Skenderiji", 1, 10, 4.00m, new DateTime(2027, 2, 13, 17, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 11, 22, 9, 0, 0, 0, DateTimeKind.Utc), "Prvenstvena utakmica na stadionu Bijeli Brijeg. Parkiralište otvoreno tri sata prije početka.", new DateTime(2027, 3, 7, 18, 0, 0, 0, DateTimeKind.Utc), null, "image/jpeg", false, "Utakmica na Bijelom Brijegu", 10, 15, 3.00m, new DateTime(2027, 3, 7, 13, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 11, 23, 9, 0, 0, 0, DateTimeKind.Utc), "Sajam privrede i obrtništva na Mejdanu. Parking je zatvoren za javnost tokom postavke sajma.", new DateTime(2027, 4, 11, 18, 0, 0, 0, DateTimeKind.Utc), null, "image/jpeg", true, "Proljetni sajam Tuzla", 15, 20, null, new DateTime(2027, 4, 10, 5, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Favorites",
                columns: new[] { "Id", "CreatedAt", "ParkingId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 21, 9, 0, 0, 0, DateTimeKind.Utc), 1, 2 },
                    { 2, new DateTime(2026, 6, 22, 9, 0, 0, 0, DateTimeKind.Utc), 2, 2 },
                    { 3, new DateTime(2026, 6, 24, 9, 0, 0, 0, DateTimeKind.Utc), 4, 2 },
                    { 4, new DateTime(2026, 7, 2, 10, 0, 0, 0, DateTimeKind.Utc), 1, 3 },
                    { 5, new DateTime(2026, 7, 3, 10, 0, 0, 0, DateTimeKind.Utc), 2, 3 },
                    { 6, new DateTime(2026, 7, 14, 11, 0, 0, 0, DateTimeKind.Utc), 2, 4 },
                    { 7, new DateTime(2026, 7, 16, 11, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 8, new DateTime(2026, 7, 30, 12, 0, 0, 0, DateTimeKind.Utc), 7, 5 },
                    { 9, new DateTime(2026, 8, 10, 13, 0, 0, 0, DateTimeKind.Utc), 7, 6 },
                    { 10, new DateTime(2026, 8, 11, 13, 0, 0, 0, DateTimeKind.Utc), 8, 6 },
                    { 11, new DateTime(2026, 8, 21, 14, 0, 0, 0, DateTimeKind.Utc), 7, 7 },
                    { 12, new DateTime(2026, 8, 17, 14, 0, 0, 0, DateTimeKind.Utc), 3, 7 },
                    { 13, new DateTime(2026, 8, 26, 15, 0, 0, 0, DateTimeKind.Utc), 1, 8 },
                    { 14, new DateTime(2026, 9, 19, 16, 0, 0, 0, DateTimeKind.Utc), 14, 9 },
                    { 15, new DateTime(2026, 9, 20, 16, 0, 0, 0, DateTimeKind.Utc), 15, 9 },
                    { 16, new DateTime(2026, 9, 17, 17, 0, 0, 0, DateTimeKind.Utc), 1, 10 },
                    { 17, new DateTime(2026, 9, 20, 17, 0, 0, 0, DateTimeKind.Utc), 4, 10 },
                    { 18, new DateTime(2026, 10, 1, 18, 0, 0, 0, DateTimeKind.Utc), 4, 11 },
                    { 19, new DateTime(2026, 10, 9, 19, 0, 0, 0, DateTimeKind.Utc), 1, 12 },
                    { 20, new DateTime(2026, 10, 10, 19, 0, 0, 0, DateTimeKind.Utc), 2, 12 }
                });

            migrationBuilder.InsertData(
                table: "ParkingImages",
                columns: new[] { "Id", "Content", "CreatedAt", "IsCover", "MimeType", "ParkingId" },
                values: new object[,]
                {
                    { 1, new byte[0], new DateTime(2026, 1, 6, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 1 },
                    { 2, new byte[0], new DateTime(2026, 1, 6, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 1 },
                    { 3, new byte[0], new DateTime(2026, 1, 7, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 2 },
                    { 4, new byte[0], new DateTime(2026, 1, 7, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 2 },
                    { 5, new byte[0], new DateTime(2026, 1, 8, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 3 },
                    { 6, new byte[0], new DateTime(2026, 1, 8, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 3 },
                    { 7, new byte[0], new DateTime(2026, 1, 9, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 4 },
                    { 8, new byte[0], new DateTime(2026, 1, 9, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 4 },
                    { 9, new byte[0], new DateTime(2026, 1, 10, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 5 },
                    { 10, new byte[0], new DateTime(2026, 1, 10, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 5 },
                    { 11, new byte[0], new DateTime(2026, 1, 11, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 6 },
                    { 12, new byte[0], new DateTime(2026, 1, 11, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 6 },
                    { 13, new byte[0], new DateTime(2026, 1, 12, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 7 },
                    { 14, new byte[0], new DateTime(2026, 1, 12, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 7 },
                    { 15, new byte[0], new DateTime(2026, 1, 13, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 8 },
                    { 16, new byte[0], new DateTime(2026, 1, 13, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 8 },
                    { 17, new byte[0], new DateTime(2026, 1, 14, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 9 },
                    { 18, new byte[0], new DateTime(2026, 1, 14, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 9 },
                    { 19, new byte[0], new DateTime(2026, 1, 15, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 10 },
                    { 20, new byte[0], new DateTime(2026, 1, 15, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 10 },
                    { 21, new byte[0], new DateTime(2026, 1, 16, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 11 },
                    { 22, new byte[0], new DateTime(2026, 1, 16, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 11 },
                    { 23, new byte[0], new DateTime(2026, 1, 17, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 12 },
                    { 24, new byte[0], new DateTime(2026, 1, 17, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 12 },
                    { 25, new byte[0], new DateTime(2026, 1, 18, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 13 },
                    { 26, new byte[0], new DateTime(2026, 1, 18, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 13 },
                    { 27, new byte[0], new DateTime(2026, 1, 19, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 14 },
                    { 28, new byte[0], new DateTime(2026, 1, 19, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 14 },
                    { 29, new byte[0], new DateTime(2026, 1, 20, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 15 },
                    { 30, new byte[0], new DateTime(2026, 1, 20, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 15 },
                    { 31, new byte[0], new DateTime(2026, 1, 21, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 16 },
                    { 32, new byte[0], new DateTime(2026, 1, 21, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 16 },
                    { 33, new byte[0], new DateTime(2026, 1, 22, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 17 },
                    { 34, new byte[0], new DateTime(2026, 1, 22, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 17 },
                    { 35, new byte[0], new DateTime(2026, 1, 23, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 18 },
                    { 36, new byte[0], new DateTime(2026, 1, 23, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 18 },
                    { 37, new byte[0], new DateTime(2026, 1, 24, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 19 },
                    { 38, new byte[0], new DateTime(2026, 1, 24, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 19 },
                    { 39, new byte[0], new DateTime(2026, 1, 25, 7, 30, 0, 0, DateTimeKind.Utc), true, "image/jpeg", 20 },
                    { 40, new byte[0], new DateTime(2026, 1, 25, 7, 30, 0, 0, DateTimeKind.Utc), false, "image/jpeg", 20 }
                });

            migrationBuilder.InsertData(
                table: "ParkingSpots",
                columns: new[] { "Id", "IsActive", "Label", "ParkingId", "VehicleTypeId" },
                values: new object[,]
                {
                    { 1, true, "A01", 1, 1 },
                    { 2, true, "A02", 1, 1 },
                    { 3, true, "A03", 1, 1 },
                    { 4, true, "A04", 1, 1 },
                    { 5, true, "A05", 1, 1 },
                    { 6, true, "A06", 1, 1 },
                    { 7, true, "A07", 1, 1 },
                    { 8, true, "A08", 1, 1 },
                    { 9, true, "A09", 1, 1 },
                    { 10, true, "A10", 1, 1 },
                    { 11, true, "B01", 1, 1 },
                    { 12, true, "B02", 1, 1 },
                    { 13, true, "B03", 1, 1 },
                    { 14, true, "B04", 1, 1 },
                    { 15, true, "B05", 1, 1 },
                    { 16, true, "B06", 1, 1 },
                    { 17, true, "B07", 1, 1 },
                    { 18, true, "B08", 1, 1 },
                    { 19, true, "B09", 1, 1 },
                    { 20, true, "B10", 1, 1 },
                    { 21, true, "C01", 1, 1 },
                    { 22, true, "C02", 1, 1 },
                    { 23, true, "C03", 1, 1 },
                    { 24, true, "C04", 1, 1 },
                    { 25, true, "C05", 1, 1 },
                    { 26, true, "C06", 1, 1 },
                    { 27, true, "C07", 1, 1 },
                    { 28, true, "C08", 1, 1 },
                    { 29, true, "C09", 1, 1 },
                    { 30, true, "C10", 1, 1 },
                    { 31, true, "D01", 1, 1 },
                    { 32, true, "D02", 1, 1 },
                    { 33, true, "D03", 1, 1 },
                    { 34, true, "D04", 1, 1 },
                    { 35, true, "D05", 1, 1 },
                    { 36, true, "D06", 1, 1 },
                    { 37, true, "D07", 1, 1 },
                    { 38, true, "D08", 1, 2 },
                    { 39, true, "D09", 1, 3 },
                    { 40, true, "D10", 1, 3 },
                    { 41, true, "A01", 2, 1 },
                    { 42, true, "A02", 2, 1 },
                    { 43, true, "A03", 2, 1 },
                    { 44, true, "A04", 2, 1 },
                    { 45, true, "A05", 2, 1 },
                    { 46, true, "A06", 2, 1 },
                    { 47, true, "A07", 2, 1 },
                    { 48, true, "A08", 2, 1 },
                    { 49, true, "A09", 2, 1 },
                    { 50, true, "A10", 2, 1 },
                    { 51, true, "B01", 2, 1 },
                    { 52, true, "B02", 2, 1 },
                    { 53, true, "B03", 2, 1 },
                    { 54, true, "B04", 2, 1 },
                    { 55, true, "B05", 2, 1 },
                    { 56, true, "B06", 2, 1 },
                    { 57, true, "B07", 2, 1 },
                    { 58, true, "B08", 2, 1 },
                    { 59, true, "B09", 2, 1 },
                    { 60, true, "B10", 2, 1 },
                    { 61, true, "C01", 2, 1 },
                    { 62, true, "C02", 2, 1 },
                    { 63, true, "C03", 2, 1 },
                    { 64, true, "C04", 2, 1 },
                    { 65, true, "C05", 2, 1 },
                    { 66, true, "C06", 2, 1 },
                    { 67, true, "C07", 2, 1 },
                    { 68, true, "C08", 2, 1 },
                    { 69, true, "C09", 2, 1 },
                    { 70, true, "C10", 2, 1 },
                    { 71, true, "D01", 2, 1 },
                    { 72, true, "D02", 2, 1 },
                    { 73, true, "D03", 2, 1 },
                    { 74, true, "D04", 2, 2 },
                    { 75, true, "D05", 2, 3 },
                    { 76, true, "D06", 2, 3 },
                    { 77, true, "A01", 3, 1 },
                    { 78, true, "A02", 3, 1 },
                    { 79, true, "A03", 3, 1 },
                    { 80, true, "A04", 3, 1 },
                    { 81, true, "A05", 3, 1 },
                    { 82, true, "A06", 3, 1 },
                    { 83, true, "A07", 3, 1 },
                    { 84, true, "A08", 3, 1 },
                    { 85, true, "A09", 3, 1 },
                    { 86, true, "A10", 3, 1 },
                    { 87, true, "B01", 3, 1 },
                    { 88, true, "B02", 3, 1 },
                    { 89, true, "B03", 3, 1 },
                    { 90, true, "B04", 3, 1 },
                    { 91, true, "B05", 3, 1 },
                    { 92, true, "B06", 3, 1 },
                    { 93, true, "B07", 3, 1 },
                    { 94, true, "B08", 3, 1 },
                    { 95, true, "B09", 3, 1 },
                    { 96, true, "B10", 3, 1 },
                    { 97, true, "C01", 3, 1 },
                    { 98, true, "C02", 3, 1 },
                    { 99, true, "C03", 3, 1 },
                    { 100, true, "C04", 3, 1 },
                    { 101, true, "C05", 3, 1 },
                    { 102, true, "C06", 3, 1 },
                    { 103, true, "C07", 3, 1 },
                    { 104, true, "C08", 3, 2 },
                    { 105, true, "C09", 3, 3 },
                    { 106, true, "C10", 3, 3 },
                    { 107, true, "A01", 4, 1 },
                    { 108, true, "A02", 4, 1 },
                    { 109, true, "A03", 4, 1 },
                    { 110, true, "A04", 4, 1 },
                    { 111, true, "A05", 4, 1 },
                    { 112, true, "A06", 4, 1 },
                    { 113, true, "A07", 4, 1 },
                    { 114, true, "A08", 4, 1 },
                    { 115, true, "A09", 4, 1 },
                    { 116, true, "A10", 4, 1 },
                    { 117, true, "B01", 4, 1 },
                    { 118, true, "B02", 4, 1 },
                    { 119, true, "B03", 4, 1 },
                    { 120, true, "B04", 4, 1 },
                    { 121, true, "B05", 4, 1 },
                    { 122, true, "B06", 4, 1 },
                    { 123, true, "B07", 4, 1 },
                    { 124, true, "B08", 4, 1 },
                    { 125, true, "B09", 4, 1 },
                    { 126, true, "B10", 4, 1 },
                    { 127, true, "C01", 4, 1 },
                    { 128, true, "C02", 4, 2 },
                    { 129, true, "C03", 4, 3 },
                    { 130, true, "C04", 4, 3 },
                    { 131, true, "A01", 5, 1 },
                    { 132, true, "A02", 5, 1 },
                    { 133, true, "A03", 5, 1 },
                    { 134, true, "A04", 5, 1 },
                    { 135, true, "A05", 5, 1 },
                    { 136, true, "A06", 5, 1 },
                    { 137, true, "A07", 5, 1 },
                    { 138, true, "A08", 5, 1 },
                    { 139, true, "A09", 5, 1 },
                    { 140, true, "A10", 5, 1 },
                    { 141, true, "B01", 5, 1 },
                    { 142, true, "B02", 5, 1 },
                    { 143, true, "B03", 5, 1 },
                    { 144, true, "B04", 5, 1 },
                    { 145, true, "B05", 5, 1 },
                    { 146, true, "B06", 5, 1 },
                    { 147, true, "B07", 5, 1 },
                    { 148, true, "B08", 5, 1 },
                    { 149, true, "B09", 5, 1 },
                    { 150, true, "B10", 5, 1 },
                    { 151, true, "C01", 5, 1 },
                    { 152, true, "C02", 5, 1 },
                    { 153, true, "C03", 5, 1 },
                    { 154, true, "C04", 5, 1 },
                    { 155, true, "C05", 5, 1 },
                    { 156, true, "C06", 5, 1 },
                    { 157, true, "C07", 5, 1 },
                    { 158, true, "C08", 5, 2 },
                    { 159, true, "C09", 5, 3 },
                    { 160, true, "C10", 5, 3 },
                    { 161, true, "A01", 6, 1 },
                    { 162, true, "A02", 6, 1 },
                    { 163, true, "A03", 6, 1 },
                    { 164, true, "A04", 6, 1 },
                    { 165, true, "A05", 6, 1 },
                    { 166, true, "A06", 6, 1 },
                    { 167, true, "A07", 6, 1 },
                    { 168, true, "A08", 6, 1 },
                    { 169, true, "A09", 6, 1 },
                    { 170, true, "A10", 6, 1 },
                    { 171, true, "B01", 6, 1 },
                    { 172, true, "B02", 6, 1 },
                    { 173, true, "B03", 6, 1 },
                    { 174, true, "B04", 6, 1 },
                    { 175, true, "B05", 6, 1 },
                    { 176, true, "B06", 6, 1 },
                    { 177, true, "B07", 6, 1 },
                    { 178, true, "B08", 6, 1 },
                    { 179, true, "B09", 6, 1 },
                    { 180, true, "B10", 6, 1 },
                    { 181, true, "C01", 6, 1 },
                    { 182, true, "C02", 6, 1 },
                    { 183, true, "C03", 6, 1 },
                    { 184, true, "C04", 6, 1 },
                    { 185, true, "C05", 6, 1 },
                    { 186, true, "C06", 6, 2 },
                    { 187, true, "C07", 6, 3 },
                    { 188, true, "C08", 6, 3 },
                    { 189, true, "A01", 7, 1 },
                    { 190, true, "A02", 7, 1 },
                    { 191, true, "A03", 7, 1 },
                    { 192, true, "A04", 7, 1 },
                    { 193, true, "A05", 7, 1 },
                    { 194, true, "A06", 7, 1 },
                    { 195, true, "A07", 7, 1 },
                    { 196, true, "A08", 7, 1 },
                    { 197, true, "A09", 7, 1 },
                    { 198, true, "A10", 7, 1 },
                    { 199, true, "B01", 7, 1 },
                    { 200, true, "B02", 7, 1 },
                    { 201, true, "B03", 7, 1 },
                    { 202, true, "B04", 7, 1 },
                    { 203, true, "B05", 7, 1 },
                    { 204, true, "B06", 7, 1 },
                    { 205, true, "B07", 7, 1 },
                    { 206, true, "B08", 7, 1 },
                    { 207, true, "B09", 7, 1 },
                    { 208, true, "B10", 7, 1 },
                    { 209, true, "C01", 7, 1 },
                    { 210, true, "C02", 7, 2 },
                    { 211, true, "C03", 7, 3 },
                    { 212, true, "C04", 7, 3 },
                    { 213, true, "A01", 8, 1 },
                    { 214, true, "A02", 8, 1 },
                    { 215, true, "A03", 8, 1 },
                    { 216, true, "A04", 8, 1 },
                    { 217, true, "A05", 8, 1 },
                    { 218, true, "A06", 8, 1 },
                    { 219, true, "A07", 8, 1 },
                    { 220, true, "A08", 8, 1 },
                    { 221, true, "A09", 8, 1 },
                    { 222, true, "A10", 8, 1 },
                    { 223, true, "B01", 8, 1 },
                    { 224, true, "B02", 8, 1 },
                    { 225, true, "B03", 8, 1 },
                    { 226, true, "B04", 8, 1 },
                    { 227, true, "B05", 8, 1 },
                    { 228, true, "B06", 8, 1 },
                    { 229, true, "B07", 8, 1 },
                    { 230, true, "B08", 8, 1 },
                    { 231, true, "B09", 8, 1 },
                    { 232, true, "B10", 8, 1 },
                    { 233, true, "C01", 8, 1 },
                    { 234, true, "C02", 8, 1 },
                    { 235, true, "C03", 8, 1 },
                    { 236, true, "C04", 8, 1 },
                    { 237, true, "C05", 8, 1 },
                    { 238, true, "C06", 8, 1 },
                    { 239, true, "C07", 8, 1 },
                    { 240, true, "C08", 8, 1 },
                    { 241, true, "C09", 8, 1 },
                    { 242, true, "C10", 8, 2 },
                    { 243, true, "D01", 8, 3 },
                    { 244, true, "D02", 8, 3 },
                    { 245, true, "A01", 9, 1 },
                    { 246, true, "A02", 9, 1 },
                    { 247, true, "A03", 9, 1 },
                    { 248, true, "A04", 9, 1 },
                    { 249, true, "A05", 9, 1 },
                    { 250, true, "A06", 9, 1 },
                    { 251, true, "A07", 9, 1 },
                    { 252, true, "A08", 9, 1 },
                    { 253, true, "A09", 9, 1 },
                    { 254, true, "A10", 9, 1 },
                    { 255, true, "B01", 9, 1 },
                    { 256, true, "B02", 9, 1 },
                    { 257, true, "B03", 9, 1 },
                    { 258, true, "B04", 9, 1 },
                    { 259, true, "B05", 9, 1 },
                    { 260, true, "B06", 9, 1 },
                    { 261, true, "B07", 9, 1 },
                    { 262, true, "B08", 9, 1 },
                    { 263, true, "B09", 9, 1 },
                    { 264, true, "B10", 9, 1 },
                    { 265, true, "C01", 9, 1 },
                    { 266, true, "C02", 9, 1 },
                    { 267, true, "C03", 9, 1 },
                    { 268, true, "C04", 9, 1 },
                    { 269, true, "C05", 9, 1 },
                    { 270, true, "C06", 9, 1 },
                    { 271, true, "C07", 9, 1 },
                    { 272, true, "C08", 9, 2 },
                    { 273, true, "C09", 9, 3 },
                    { 274, true, "C10", 9, 3 },
                    { 275, true, "A01", 10, 1 },
                    { 276, true, "A02", 10, 1 },
                    { 277, true, "A03", 10, 1 },
                    { 278, true, "A04", 10, 1 },
                    { 279, true, "A05", 10, 1 },
                    { 280, true, "A06", 10, 1 },
                    { 281, true, "A07", 10, 1 },
                    { 282, true, "A08", 10, 1 },
                    { 283, true, "A09", 10, 1 },
                    { 284, true, "A10", 10, 1 },
                    { 285, true, "B01", 10, 1 },
                    { 286, true, "B02", 10, 1 },
                    { 287, true, "B03", 10, 1 },
                    { 288, true, "B04", 10, 1 },
                    { 289, true, "B05", 10, 1 },
                    { 290, true, "B06", 10, 1 },
                    { 291, true, "B07", 10, 1 },
                    { 292, true, "B08", 10, 1 },
                    { 293, true, "B09", 10, 1 },
                    { 294, true, "B10", 10, 1 },
                    { 295, true, "C01", 10, 1 },
                    { 296, true, "C02", 10, 1 },
                    { 297, true, "C03", 10, 1 },
                    { 298, true, "C04", 10, 1 },
                    { 299, true, "C05", 10, 1 },
                    { 300, true, "C06", 10, 1 },
                    { 301, true, "C07", 10, 1 },
                    { 302, true, "C08", 10, 1 },
                    { 303, true, "C09", 10, 1 },
                    { 304, true, "C10", 10, 1 },
                    { 305, true, "D01", 10, 1 },
                    { 306, true, "D02", 10, 1 },
                    { 307, true, "D03", 10, 1 },
                    { 308, true, "D04", 10, 1 },
                    { 309, true, "D05", 10, 1 },
                    { 310, true, "D06", 10, 1 },
                    { 311, true, "D07", 10, 1 },
                    { 312, true, "D08", 10, 2 },
                    { 313, true, "D09", 10, 3 },
                    { 314, true, "D10", 10, 3 },
                    { 315, true, "A01", 11, 1 },
                    { 316, true, "A02", 11, 1 },
                    { 317, true, "A03", 11, 1 },
                    { 318, true, "A04", 11, 1 },
                    { 319, true, "A05", 11, 1 },
                    { 320, true, "A06", 11, 1 },
                    { 321, true, "A07", 11, 1 },
                    { 322, true, "A08", 11, 1 },
                    { 323, true, "A09", 11, 1 },
                    { 324, true, "A10", 11, 1 },
                    { 325, true, "B01", 11, 1 },
                    { 326, true, "B02", 11, 1 },
                    { 327, true, "B03", 11, 1 },
                    { 328, true, "B04", 11, 1 },
                    { 329, true, "B05", 11, 1 },
                    { 330, true, "B06", 11, 1 },
                    { 331, true, "B07", 11, 1 },
                    { 332, true, "B08", 11, 1 },
                    { 333, true, "B09", 11, 1 },
                    { 334, true, "B10", 11, 1 },
                    { 335, true, "C01", 11, 1 },
                    { 336, true, "C02", 11, 1 },
                    { 337, true, "C03", 11, 1 },
                    { 338, true, "C04", 11, 2 },
                    { 339, true, "C05", 11, 3 },
                    { 340, true, "C06", 11, 3 },
                    { 341, true, "A01", 12, 1 },
                    { 342, true, "A02", 12, 1 },
                    { 343, true, "A03", 12, 1 },
                    { 344, true, "A04", 12, 1 },
                    { 345, true, "A05", 12, 1 },
                    { 346, true, "A06", 12, 1 },
                    { 347, true, "A07", 12, 1 },
                    { 348, true, "A08", 12, 1 },
                    { 349, true, "A09", 12, 1 },
                    { 350, true, "A10", 12, 1 },
                    { 351, true, "B01", 12, 1 },
                    { 352, true, "B02", 12, 1 },
                    { 353, true, "B03", 12, 1 },
                    { 354, true, "B04", 12, 1 },
                    { 355, true, "B05", 12, 1 },
                    { 356, true, "B06", 12, 1 },
                    { 357, true, "B07", 12, 1 },
                    { 358, true, "B08", 12, 1 },
                    { 359, true, "B09", 12, 1 },
                    { 360, true, "B10", 12, 1 },
                    { 361, true, "C01", 12, 1 },
                    { 362, true, "C02", 12, 1 },
                    { 363, true, "C03", 12, 1 },
                    { 364, true, "C04", 12, 1 },
                    { 365, true, "C05", 12, 1 },
                    { 366, true, "C06", 12, 1 },
                    { 367, true, "C07", 12, 1 },
                    { 368, true, "C08", 12, 2 },
                    { 369, true, "C09", 12, 3 },
                    { 370, true, "C10", 12, 3 },
                    { 371, true, "A01", 13, 1 },
                    { 372, true, "A02", 13, 1 },
                    { 373, true, "A03", 13, 1 },
                    { 374, true, "A04", 13, 1 },
                    { 375, true, "A05", 13, 1 },
                    { 376, true, "A06", 13, 1 },
                    { 377, true, "A07", 13, 1 },
                    { 378, true, "A08", 13, 1 },
                    { 379, true, "A09", 13, 1 },
                    { 380, true, "A10", 13, 1 },
                    { 381, true, "B01", 13, 1 },
                    { 382, true, "B02", 13, 1 },
                    { 383, true, "B03", 13, 1 },
                    { 384, true, "B04", 13, 1 },
                    { 385, true, "B05", 13, 1 },
                    { 386, true, "B06", 13, 1 },
                    { 387, true, "B07", 13, 1 },
                    { 388, true, "B08", 13, 1 },
                    { 389, true, "B09", 13, 1 },
                    { 390, true, "B10", 13, 1 },
                    { 391, true, "C01", 13, 1 },
                    { 392, true, "C02", 13, 1 },
                    { 393, true, "C03", 13, 1 },
                    { 394, true, "C04", 13, 1 },
                    { 395, true, "C05", 13, 1 },
                    { 396, true, "C06", 13, 2 },
                    { 397, true, "C07", 13, 3 },
                    { 398, true, "C08", 13, 3 },
                    { 399, true, "A01", 14, 1 },
                    { 400, true, "A02", 14, 1 },
                    { 401, true, "A03", 14, 1 },
                    { 402, true, "A04", 14, 1 },
                    { 403, true, "A05", 14, 1 },
                    { 404, true, "A06", 14, 1 },
                    { 405, true, "A07", 14, 1 },
                    { 406, true, "A08", 14, 1 },
                    { 407, true, "A09", 14, 1 },
                    { 408, true, "A10", 14, 1 },
                    { 409, true, "B01", 14, 1 },
                    { 410, true, "B02", 14, 1 },
                    { 411, true, "B03", 14, 1 },
                    { 412, true, "B04", 14, 1 },
                    { 413, true, "B05", 14, 1 },
                    { 414, true, "B06", 14, 1 },
                    { 415, true, "B07", 14, 1 },
                    { 416, true, "B08", 14, 1 },
                    { 417, true, "B09", 14, 1 },
                    { 418, true, "B10", 14, 1 },
                    { 419, true, "C01", 14, 1 },
                    { 420, true, "C02", 14, 2 },
                    { 421, true, "C03", 14, 3 },
                    { 422, true, "C04", 14, 3 },
                    { 423, true, "A01", 15, 1 },
                    { 424, true, "A02", 15, 1 },
                    { 425, true, "A03", 15, 1 },
                    { 426, true, "A04", 15, 1 },
                    { 427, true, "A05", 15, 1 },
                    { 428, true, "A06", 15, 1 },
                    { 429, true, "A07", 15, 1 },
                    { 430, true, "A08", 15, 1 },
                    { 431, true, "A09", 15, 1 },
                    { 432, true, "A10", 15, 1 },
                    { 433, true, "B01", 15, 1 },
                    { 434, true, "B02", 15, 1 },
                    { 435, true, "B03", 15, 1 },
                    { 436, true, "B04", 15, 1 },
                    { 437, true, "B05", 15, 1 },
                    { 438, true, "B06", 15, 1 },
                    { 439, true, "B07", 15, 1 },
                    { 440, true, "B08", 15, 1 },
                    { 441, true, "B09", 15, 1 },
                    { 442, true, "B10", 15, 1 },
                    { 443, true, "C01", 15, 1 },
                    { 444, true, "C02", 15, 1 },
                    { 445, true, "C03", 15, 1 },
                    { 446, true, "C04", 15, 1 },
                    { 447, true, "C05", 15, 1 },
                    { 448, true, "C06", 15, 1 },
                    { 449, true, "C07", 15, 1 },
                    { 450, true, "C08", 15, 1 },
                    { 451, true, "C09", 15, 1 },
                    { 452, true, "C10", 15, 1 },
                    { 453, true, "D01", 15, 1 },
                    { 454, true, "D02", 15, 2 },
                    { 455, true, "D03", 15, 3 },
                    { 456, true, "D04", 15, 3 },
                    { 457, true, "A01", 16, 1 },
                    { 458, true, "A02", 16, 1 },
                    { 459, true, "A03", 16, 1 },
                    { 460, true, "A04", 16, 1 },
                    { 461, true, "A05", 16, 1 },
                    { 462, true, "A06", 16, 1 },
                    { 463, true, "A07", 16, 1 },
                    { 464, true, "A08", 16, 1 },
                    { 465, true, "A09", 16, 1 },
                    { 466, true, "A10", 16, 1 },
                    { 467, true, "B01", 16, 1 },
                    { 468, true, "B02", 16, 1 },
                    { 469, true, "B03", 16, 1 },
                    { 470, true, "B04", 16, 1 },
                    { 471, true, "B05", 16, 1 },
                    { 472, true, "B06", 16, 1 },
                    { 473, true, "B07", 16, 1 },
                    { 474, true, "B08", 16, 1 },
                    { 475, true, "B09", 16, 1 },
                    { 476, true, "B10", 16, 1 },
                    { 477, true, "C01", 16, 1 },
                    { 478, true, "C02", 16, 1 },
                    { 479, true, "C03", 16, 1 },
                    { 480, true, "C04", 16, 1 },
                    { 481, true, "C05", 16, 1 },
                    { 482, true, "C06", 16, 1 },
                    { 483, true, "C07", 16, 1 },
                    { 484, true, "C08", 16, 2 },
                    { 485, true, "C09", 16, 3 },
                    { 486, true, "C10", 16, 3 },
                    { 487, true, "A01", 17, 1 },
                    { 488, true, "A02", 17, 1 },
                    { 489, true, "A03", 17, 1 },
                    { 490, true, "A04", 17, 1 },
                    { 491, true, "A05", 17, 1 },
                    { 492, true, "A06", 17, 1 },
                    { 493, true, "A07", 17, 1 },
                    { 494, true, "A08", 17, 1 },
                    { 495, true, "A09", 17, 1 },
                    { 496, true, "A10", 17, 1 },
                    { 497, true, "B01", 17, 1 },
                    { 498, true, "B02", 17, 1 },
                    { 499, true, "B03", 17, 1 },
                    { 500, true, "B04", 17, 1 },
                    { 501, true, "B05", 17, 1 },
                    { 502, true, "B06", 17, 1 },
                    { 503, true, "B07", 17, 1 },
                    { 504, true, "B08", 17, 1 },
                    { 505, true, "B09", 17, 1 },
                    { 506, true, "B10", 17, 1 },
                    { 507, true, "C01", 17, 1 },
                    { 508, true, "C02", 17, 2 },
                    { 509, true, "C03", 17, 3 },
                    { 510, true, "C04", 17, 3 },
                    { 511, true, "A01", 18, 1 },
                    { 512, true, "A02", 18, 1 },
                    { 513, true, "A03", 18, 1 },
                    { 514, true, "A04", 18, 1 },
                    { 515, true, "A05", 18, 1 },
                    { 516, true, "A06", 18, 1 },
                    { 517, true, "A07", 18, 1 },
                    { 518, true, "A08", 18, 1 },
                    { 519, true, "A09", 18, 1 },
                    { 520, true, "A10", 18, 1 },
                    { 521, true, "B01", 18, 1 },
                    { 522, true, "B02", 18, 1 },
                    { 523, true, "B03", 18, 1 },
                    { 524, true, "B04", 18, 1 },
                    { 525, true, "B05", 18, 1 },
                    { 526, true, "B06", 18, 1 },
                    { 527, true, "B07", 18, 1 },
                    { 528, true, "B08", 18, 1 },
                    { 529, true, "B09", 18, 1 },
                    { 530, true, "B10", 18, 2 },
                    { 531, true, "C01", 18, 3 },
                    { 532, true, "C02", 18, 3 },
                    { 533, true, "A01", 19, 1 },
                    { 534, true, "A02", 19, 1 },
                    { 535, true, "A03", 19, 1 },
                    { 536, true, "A04", 19, 1 },
                    { 537, true, "A05", 19, 1 },
                    { 538, true, "A06", 19, 1 },
                    { 539, true, "A07", 19, 1 },
                    { 540, true, "A08", 19, 1 },
                    { 541, true, "A09", 19, 1 },
                    { 542, true, "A10", 19, 1 },
                    { 543, true, "B01", 19, 1 },
                    { 544, true, "B02", 19, 1 },
                    { 545, true, "B03", 19, 1 },
                    { 546, true, "B04", 19, 1 },
                    { 547, true, "B05", 19, 1 },
                    { 548, true, "B06", 19, 1 },
                    { 549, true, "B07", 19, 1 },
                    { 550, true, "B08", 19, 1 },
                    { 551, true, "B09", 19, 1 },
                    { 552, true, "B10", 19, 1 },
                    { 553, true, "C01", 19, 1 },
                    { 554, true, "C02", 19, 1 },
                    { 555, true, "C03", 19, 1 },
                    { 556, true, "C04", 19, 2 },
                    { 557, true, "C05", 19, 3 },
                    { 558, true, "C06", 19, 3 },
                    { 559, true, "A01", 20, 1 },
                    { 560, true, "A02", 20, 1 },
                    { 561, true, "A03", 20, 1 },
                    { 562, true, "A04", 20, 1 },
                    { 563, true, "A05", 20, 1 },
                    { 564, true, "A06", 20, 1 },
                    { 565, true, "A07", 20, 1 },
                    { 566, true, "A08", 20, 1 },
                    { 567, true, "A09", 20, 1 },
                    { 568, true, "A10", 20, 1 },
                    { 569, true, "B01", 20, 1 },
                    { 570, true, "B02", 20, 1 },
                    { 571, true, "B03", 20, 1 },
                    { 572, true, "B04", 20, 1 },
                    { 573, true, "B05", 20, 1 },
                    { 574, true, "B06", 20, 1 },
                    { 575, true, "B07", 20, 1 },
                    { 576, true, "B08", 20, 1 },
                    { 577, true, "B09", 20, 1 },
                    { 578, true, "B10", 20, 1 },
                    { 579, true, "C01", 20, 1 },
                    { 580, true, "C02", 20, 1 },
                    { 581, true, "C03", 20, 1 },
                    { 582, true, "C04", 20, 1 },
                    { 583, true, "C05", 20, 1 },
                    { 584, true, "C06", 20, 1 },
                    { 585, true, "C07", 20, 1 },
                    { 586, true, "C08", 20, 1 },
                    { 587, true, "C09", 20, 1 },
                    { 588, true, "C10", 20, 1 },
                    { 589, true, "D01", 20, 1 },
                    { 590, true, "D02", 20, 1 },
                    { 591, true, "D03", 20, 1 },
                    { 592, true, "D04", 20, 1 },
                    { 593, true, "D05", 20, 1 },
                    { 594, true, "D06", 20, 1 },
                    { 595, true, "D07", 20, 1 },
                    { 596, true, "D08", 20, 2 },
                    { 597, true, "D09", 20, 3 },
                    { 598, true, "D10", 20, 3 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "AmountReceived", "CreatedAt", "Currency", "FailureMessage", "PaidAt", "Purpose", "ReservationId", "Status", "StripeChargeId", "StripePaymentIntentId", "SubscriptionId", "UserId" },
                values: new object[,]
                {
                    { 142, 60.00m, 60.00m, new DateTime(2026, 11, 20, 7, 55, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 20, 8, 0, 0, 0, DateTimeKind.Utc), 2, null, 2, "ch_seed_000142", "pi_seed_000142", 1, 2 },
                    { 144, 60.00m, 60.00m, new DateTime(2026, 8, 1, 7, 55, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2, null, 2, "ch_seed_000144", "pi_seed_000144", 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "Subscriptions",
                columns: new[] { "Id", "CreatedAt", "DiscountPercent", "EndDate", "ParkingId", "PricePaid", "StartDate", "Status", "SubscriptionPlanId", "UserId", "ZoneId" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 3, 1, 6, 55, 0, 0, DateTimeKind.Utc), 30, new DateTime(2027, 3, 1, 7, 0, 0, 0, DateTimeKind.Utc), 8, 600.00m, new DateTime(2026, 3, 1, 7, 0, 0, 0, DateTimeKind.Utc), 2, 2, 5, null },
                    { 4, new DateTime(2026, 11, 2, 10, 55, 0, 0, DateTimeKind.Utc), 20, new DateTime(2026, 12, 2, 11, 0, 0, 0, DateTimeKind.Utc), 14, 60.00m, new DateTime(2026, 11, 2, 11, 0, 0, 0, DateTimeKind.Utc), 2, 1, 9, null }
                });

            migrationBuilder.InsertData(
                table: "Tariffs",
                columns: new[] { "Id", "DayType", "HourlyRate", "IsActive", "Name", "ParkingId", "TimeFrom", "TimeTo", "ValidFrom", "ValidTo", "ZoneId" },
                values: new object[,]
                {
                    { 91, 1, 1.50m, true, "Aerodrom radni dan", 20, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, null },
                    { 92, 2, 1.20m, true, "Aerodrom vikend", 20, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, null },
                    { 93, 1, 2.50m, true, "BBI večernja", 2, new TimeOnly(18, 0, 0), new TimeOnly(23, 0, 0), new DateTime(2025, 12, 31, 23, 0, 0, 0, DateTimeKind.Utc), null, null }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "AmountReceived", "CreatedAt", "Currency", "FailureMessage", "PaidAt", "Purpose", "ReservationId", "Status", "StripeChargeId", "StripePaymentIntentId", "SubscriptionId", "UserId" },
                values: new object[,]
                {
                    { 143, 600.00m, 600.00m, new DateTime(2026, 3, 1, 6, 55, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 3, 1, 7, 0, 0, 0, DateTimeKind.Utc), 2, null, 2, "ch_seed_000143", "pi_seed_000143", 2, 5 },
                    { 145, 60.00m, 60.00m, new DateTime(2026, 11, 2, 10, 55, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 2, 11, 0, 0, 0, DateTimeKind.Utc), 2, null, 2, "ch_seed_000145", "pi_seed_000145", 4, 9 }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "AppliedTariffSummary", "BasePrice", "Code", "CreatedAt", "EndTime", "EventId", "ParkingSpotId", "PaymentDeadline", "PromoCodeId", "PromoDiscount", "StartTime", "StatusId", "SubscriptionDiscount", "SubscriptionId", "TotalPrice", "UpdatedAt", "UserId", "VehicleId" },
                values: new object[,]
                {
                    { 1, "Dnevna 5 h × 1,60 KM", 8.00m, "PN-QE85WK", new DateTime(2026, 5, 25, 1, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 2, 16, 0, 0, 0, DateTimeKind.Utc), null, 472, new DateTime(2026, 5, 25, 1, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 2, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 8.00m, new DateTime(2026, 6, 2, 16, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 2, "Dnevna 2 h × 3,00 KM, BBI večernja 5 h × 2,50 KM, Noćna 1 h × 1,50 KM", 20.00m, "PN-TSXPEG", new DateTime(2026, 5, 25, 8, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 22, 0, 0, 0, DateTimeKind.Utc), null, 51, new DateTime(2026, 5, 25, 8, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 3, 14, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 20.00m, new DateTime(2026, 6, 3, 22, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 3, "Dnevna 2 h × 2,00 KM, Noćna 1 h × 1,00 KM", 5.00m, "PN-Z994CY", new DateTime(2026, 5, 27, 14, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 3, 19, 0, 0, 0, DateTimeKind.Utc), null, 78, new DateTime(2026, 5, 27, 15, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 3, 16, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 5.00m, new DateTime(2026, 6, 3, 19, 0, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 4, "Dnevna 8 h × 1,60 KM", 12.80m, "PN-V8HMQC", new DateTime(2026, 6, 3, 3, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 17, 0, 0, 0, DateTimeKind.Utc), null, 462, new DateTime(2026, 6, 3, 3, 50, 0, 0, DateTimeKind.Utc), 1, 1.28m, new DateTime(2026, 6, 4, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 11.52m, new DateTime(2026, 6, 4, 17, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 5, "Dnevna 1 h × 1,00 KM", 1.00m, "PN-6R9BMJ", new DateTime(2026, 6, 1, 1, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 4, 13, 0, 0, 0, DateTimeKind.Utc), null, 165, new DateTime(2026, 6, 1, 1, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 4, 12, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.00m, new DateTime(2026, 6, 4, 13, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 6, "Jutarnja 2 h × 0,80 KM, Dnevna 3 h × 1,00 KM", 4.60m, "PN-C8XQU7", new DateTime(2026, 5, 31, 0, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 5, 11, 0, 0, 0, DateTimeKind.Utc), null, 303, new DateTime(2026, 5, 31, 0, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 5, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.60m, new DateTime(2026, 6, 5, 11, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 7, "Vikend 4 h × 1,12 KM", 4.48m, "PN-5FVPWS", new DateTime(2026, 6, 4, 4, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 7, 16, 0, 0, 0, DateTimeKind.Utc), null, 405, new DateTime(2026, 6, 4, 4, 15, 0, 0, DateTimeKind.Utc), 1, 0.45m, new DateTime(2026, 6, 7, 12, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.03m, new DateTime(2026, 6, 7, 16, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 8, "Jutarnja 2 h × 2,40 KM, Dnevna 1 h × 3,00 KM", 7.80m, "PN-FVAXFD", new DateTime(2026, 6, 3, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 8, 9, 0, 0, 0, DateTimeKind.Utc), null, 57, new DateTime(2026, 6, 3, 4, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 8, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 7.80m, new DateTime(2026, 6, 8, 9, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 9, "Dnevna 2 h × 2,00 KM", 4.00m, "PN-AHDNVA", new DateTime(2026, 6, 3, 0, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 9, 13, 0, 0, 0, DateTimeKind.Utc), null, 92, new DateTime(2026, 6, 3, 0, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 9, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.00m, new DateTime(2026, 6, 9, 13, 0, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 10, "Dnevna 2 h × 1,00 KM", 2.00m, "PN-394YZD", new DateTime(2026, 6, 7, 4, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, 177, new DateTime(2026, 6, 7, 4, 15, 0, 0, DateTimeKind.Utc), 3, 0.40m, new DateTime(2026, 6, 10, 8, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 1.60m, new DateTime(2026, 6, 7, 22, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 11, "Dnevna 8 h × 2,00 KM", 16.00m, "PN-QXJT69", new DateTime(2026, 6, 3, 0, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 11, 17, 0, 0, 0, DateTimeKind.Utc), null, 120, new DateTime(2026, 6, 3, 0, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 11, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 16.00m, new DateTime(2026, 6, 11, 17, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 12, "Jutarnja 3 h × 1,60 KM", 4.80m, "PN-3UYEAR", new DateTime(2026, 6, 9, 3, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 12, 8, 0, 0, 0, DateTimeKind.Utc), null, 15, new DateTime(2026, 6, 9, 3, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 12, 5, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 4.80m, new DateTime(2026, 6, 9, 3, 15, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 13, "Jutarnja 3 h × 1,60 KM, Dnevna 2 h × 2,00 KM", 8.80m, "PN-5YWJRY", new DateTime(2026, 6, 12, 3, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, 82, new DateTime(2026, 6, 12, 3, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 12, 5, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 8.80m, new DateTime(2026, 6, 12, 10, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 14, "Dnevna 2 h × 2,00 KM", 4.00m, "PN-3FMXQW", new DateTime(2026, 6, 4, 5, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 12, 17, 0, 0, 0, DateTimeKind.Utc), null, 34, new DateTime(2026, 6, 4, 5, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 12, 15, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 4.00m, new DateTime(2026, 6, 4, 5, 15, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 15, "Dnevna 2 h × 1,00 KM", 2.00m, "PN-TXCWX7", new DateTime(2026, 6, 7, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 15, 14, 0, 0, 0, DateTimeKind.Utc), null, 180, new DateTime(2026, 6, 7, 4, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 15, 12, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.00m, new DateTime(2026, 6, 15, 14, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 16, "Dnevna 2 h × 2,00 KM", 4.00m, "PN-F89K4X", new DateTime(2026, 6, 21, 6, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, 195, new DateTime(2026, 6, 21, 6, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 22, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.00m, new DateTime(2026, 6, 22, 10, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 17, "Dnevna 4 h × 2,00 KM", 8.00m, "PN-359CFS", new DateTime(2026, 6, 16, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 22, 17, 0, 0, 0, DateTimeKind.Utc), null, 77, new DateTime(2026, 6, 16, 9, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 22, 13, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 8.00m, new DateTime(2026, 6, 22, 17, 0, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 18, "Dnevna 2 h × 3,00 KM", 6.00m, "PN-7ZMXVH", new DateTime(2026, 6, 17, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 25, 14, 0, 0, 0, DateTimeKind.Utc), null, 71, new DateTime(2026, 6, 17, 11, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 25, 12, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 6.00m, new DateTime(2026, 6, 25, 14, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 19, "Dnevna 2 h × 2,00 KM", 4.00m, "PN-76X72Y", new DateTime(2026, 6, 26, 7, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 26, 17, 0, 0, 0, DateTimeKind.Utc), null, 190, new DateTime(2026, 6, 26, 7, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 26, 15, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.00m, new DateTime(2026, 6, 26, 17, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 20, "Aerodrom vikend 8 h × 1,20 KM", 9.60m, "PN-EG2HC5", new DateTime(2026, 6, 18, 19, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 28, 13, 0, 0, 0, DateTimeKind.Utc), null, 580, new DateTime(2026, 6, 18, 19, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 28, 5, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 9.60m, new DateTime(2026, 6, 28, 13, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 21, "Jutarnja 1 h × 2,40 KM, Dnevna 4 h × 3,00 KM", 14.40m, "PN-JZVD8F", new DateTime(2026, 6, 24, 2, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 29, 12, 0, 0, 0, DateTimeKind.Utc), null, 59, new DateTime(2026, 6, 24, 2, 50, 0, 0, DateTimeKind.Utc), 2, 5.00m, new DateTime(2026, 6, 29, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 9.40m, new DateTime(2026, 6, 29, 12, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 22, "Dnevna 3 h × 1,00 KM", 3.00m, "PN-5739BX", new DateTime(2026, 6, 30, 6, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 30, 12, 0, 0, 0, DateTimeKind.Utc), null, 266, new DateTime(2026, 6, 30, 6, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 6, 30, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 3.00m, new DateTime(2026, 6, 30, 12, 0, 0, 0, DateTimeKind.Utc), 6, 7 },
                    { 23, "Dnevna 5 h × 2,00 KM", 10.00m, "PN-5Q8N98", new DateTime(2026, 6, 27, 6, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 1, 15, 0, 0, 0, DateTimeKind.Utc), null, 207, new DateTime(2026, 6, 27, 6, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 1, 10, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 10.00m, new DateTime(2026, 7, 1, 15, 0, 0, 0, DateTimeKind.Utc), 6, 7 },
                    { 24, "Dnevna 2 h × 3,00 KM", 6.00m, "PN-P4967E", new DateTime(2026, 6, 22, 7, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 1, 14, 0, 0, 0, DateTimeKind.Utc), null, 238, new DateTime(2026, 6, 22, 7, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 1, 12, 0, 0, 0, DateTimeKind.Utc), 3, 1.80m, 2, 4.20m, new DateTime(2026, 7, 1, 14, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 25, "Aerodrom vikend 4 h × 1,20 KM", 4.80m, "PN-QCMQG8", new DateTime(2026, 6, 28, 8, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 4, 18, 0, 0, 0, DateTimeKind.Utc), null, 586, new DateTime(2026, 6, 28, 8, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 4, 14, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.80m, new DateTime(2026, 7, 4, 18, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 26, "Vikend 2 h × 1,40 KM", 2.80m, "PN-ZFQR73", new DateTime(2026, 7, 4, 4, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 5, 11, 0, 0, 0, DateTimeKind.Utc), null, 123, new DateTime(2026, 7, 4, 4, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 5, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.80m, new DateTime(2026, 7, 5, 11, 0, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 27, "Vikend 5 h × 1,40 KM", 7.00m, "PN-CPAKHW", new DateTime(2026, 6, 30, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 5, 19, 0, 0, 0, DateTimeKind.Utc), null, 116, new DateTime(2026, 6, 30, 4, 50, 0, 0, DateTimeKind.Utc), 1, 0.70m, new DateTime(2026, 7, 5, 14, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 6.30m, new DateTime(2026, 7, 5, 19, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 28, "Jutarnja 2 h × 0,80 KM, Dnevna 6 h × 1,00 KM", 7.60m, "PN-BR3UNA", new DateTime(2026, 7, 2, 2, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 6, 14, 0, 0, 0, DateTimeKind.Utc), null, 139, new DateTime(2026, 7, 2, 2, 38, 0, 0, DateTimeKind.Utc), 3, 1.52m, new DateTime(2026, 7, 6, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 6.08m, new DateTime(2026, 7, 6, 14, 0, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 29, "Dnevna 2 h × 2,00 KM", 4.00m, "PN-EL3AA7", new DateTime(2026, 7, 1, 9, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 6, 18, 0, 0, 0, DateTimeKind.Utc), null, 196, new DateTime(2026, 7, 1, 9, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 6, 16, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 4.00m, new DateTime(2026, 7, 5, 14, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 30, "Jutarnja 2 h × 0,80 KM, Dnevna 6 h × 1,00 KM", 7.60m, "PN-UN499B", new DateTime(2026, 6, 29, 0, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 7, 14, 0, 0, 0, DateTimeKind.Utc), null, 184, new DateTime(2026, 6, 29, 0, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 7, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 7.60m, new DateTime(2026, 7, 7, 14, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 31, "Dnevna 1 h × 1,00 KM", 1.00m, "PN-XHQ2U9", new DateTime(2026, 7, 5, 4, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 10, 9, 0, 0, 0, DateTimeKind.Utc), null, 146, new DateTime(2026, 7, 5, 5, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 10, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.00m, new DateTime(2026, 7, 10, 9, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 32, "Vikend 1 h × 0,70 KM", 0.70m, "PN-UHLA6R", new DateTime(2026, 7, 8, 6, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 12, 13, 0, 0, 0, DateTimeKind.Utc), null, 271, new DateTime(2026, 7, 8, 6, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 12, 12, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 0.70m, new DateTime(2026, 7, 11, 19, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 33, "Dnevna 7 h × 1,00 KM, Noćna 1 h × 0,50 KM", 7.50m, "PN-FP5V7E", new DateTime(2026, 7, 13, 3, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 13, 19, 0, 0, 0, DateTimeKind.Utc), null, 372, new DateTime(2026, 7, 13, 3, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 13, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 7.50m, new DateTime(2026, 7, 13, 19, 0, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 34, "Dnevna 2 h × 2,00 KM", 4.00m, "PN-4GKE7E", new DateTime(2026, 7, 9, 6, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 14, 18, 0, 0, 0, DateTimeKind.Utc), null, 124, new DateTime(2026, 7, 9, 6, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 14, 16, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 4.00m, new DateTime(2026, 7, 14, 10, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 35, "Jutarnja 2 h × 1,60 KM, Dnevna 2 h × 2,00 KM", 7.20m, "PN-XQNPU6", new DateTime(2026, 7, 15, 3, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, 31, new DateTime(2026, 7, 15, 3, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 17, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 7.20m, new DateTime(2026, 7, 17, 10, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 36, "Dnevna 4 h × 3,00 KM, Noćna 1 h × 1,50 KM", 13.50m, "PN-PNG579", new DateTime(2026, 7, 8, 10, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 17, 19, 0, 0, 0, DateTimeKind.Utc), null, 231, new DateTime(2026, 7, 8, 10, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 17, 14, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 13.50m, new DateTime(2026, 7, 17, 19, 0, 0, 0, DateTimeKind.Utc), 6, 7 },
                    { 37, "Vikend 2 h × 1,40 KM", 2.80m, "PN-FD9RK5", new DateTime(2026, 7, 15, 0, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 18, 8, 0, 0, 0, DateTimeKind.Utc), null, 29, new DateTime(2026, 7, 15, 0, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 18, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.80m, new DateTime(2026, 7, 18, 8, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 38, "Vikend 1 h × 1,12 KM", 1.12m, "PN-AADKYW", new DateTime(2026, 7, 18, 8, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 19, 18, 0, 0, 0, DateTimeKind.Utc), null, 474, new DateTime(2026, 7, 18, 9, 3, 0, 0, DateTimeKind.Utc), 3, 0.22m, new DateTime(2026, 7, 19, 17, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 0.90m, new DateTime(2026, 7, 19, 18, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 39, "Aerodrom radni dan 8 h × 1,50 KM", 12.00m, "PN-SGMBAF", new DateTime(2026, 7, 16, 22, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 20, 16, 0, 0, 0, DateTimeKind.Utc), null, 577, new DateTime(2026, 7, 16, 22, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 20, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 12.00m, new DateTime(2026, 7, 20, 16, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 40, "Jutarnja 2 h × 0,80 KM, Dnevna 2 h × 1,00 KM", 3.60m, "PN-HGDEUP", new DateTime(2026, 7, 14, 23, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, 274, new DateTime(2026, 7, 14, 23, 50, 0, 0, DateTimeKind.Utc), 1, 0.36m, new DateTime(2026, 7, 22, 6, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 3.24m, new DateTime(2026, 7, 21, 4, 0, 0, 0, DateTimeKind.Utc), 6, 8 },
                    { 41, "Vikend 1 h × 1,40 KM", 1.40m, "PN-FSJXKV", new DateTime(2026, 7, 17, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 25, 17, 0, 0, 0, DateTimeKind.Utc), null, 117, new DateTime(2026, 7, 17, 12, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 25, 16, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.40m, new DateTime(2026, 7, 25, 17, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 42, "Vikend 4 h × 1,40 KM", 5.60m, "PN-W4KEF5", new DateTime(2026, 7, 25, 23, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 26, 13, 0, 0, 0, DateTimeKind.Utc), null, 353, new DateTime(2026, 7, 25, 23, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 26, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 5.60m, new DateTime(2026, 7, 26, 13, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 43, "Dnevna 1 h × 1,40 KM", 1.40m, "PN-S9HHXV", new DateTime(2026, 7, 24, 5, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 30, 12, 0, 0, 0, DateTimeKind.Utc), null, 522, new DateTime(2026, 7, 24, 5, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 30, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.40m, new DateTime(2026, 7, 30, 12, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 44, "Dnevna 3 h × 3,00 KM", 9.00m, "PN-5J7TRJ", new DateTime(2026, 7, 30, 8, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 30, 18, 0, 0, 0, DateTimeKind.Utc), null, 238, new DateTime(2026, 7, 30, 8, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 7, 30, 15, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 9.00m, new DateTime(2026, 7, 30, 18, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 45, "Vikend 2 h × 1,40 KM", 2.80m, "PN-2ENZEV", new DateTime(2026, 7, 24, 8, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 1, 17, 0, 0, 0, DateTimeKind.Utc), null, 325, new DateTime(2026, 7, 24, 8, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 1, 15, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.80m, new DateTime(2026, 8, 1, 17, 0, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 46, "Vikend 3 h × 2,10 KM", 6.30m, "PN-JRTKJR", new DateTime(2026, 7, 25, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 2, 13, 0, 0, 0, DateTimeKind.Utc), null, 49, new DateTime(2026, 7, 25, 8, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 2, 10, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 6.30m, new DateTime(2026, 8, 2, 13, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 47, "Jutarnja 2 h × 0,64 KM", 1.28m, "PN-NSYB6D", new DateTime(2026, 7, 30, 3, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 3, 8, 0, 0, 0, DateTimeKind.Utc), null, 432, new DateTime(2026, 7, 30, 4, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 3, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.28m, new DateTime(2026, 8, 3, 8, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 48, "Dnevna 1 h × 1,00 KM", 1.00m, "PN-B7X9VN", new DateTime(2026, 7, 27, 7, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 3, 14, 0, 0, 0, DateTimeKind.Utc), null, 255, new DateTime(2026, 7, 27, 7, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 3, 13, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.00m, new DateTime(2026, 8, 3, 14, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 49, "Dnevna 2 h × 1,60 KM", 3.20m, "PN-2V6PYB", new DateTime(2026, 8, 2, 3, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 3, 16, 0, 0, 0, DateTimeKind.Utc), null, 470, new DateTime(2026, 8, 2, 3, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 3, 14, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 3.20m, new DateTime(2026, 8, 3, 16, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 50, "BBI večernja 2 h × 2,50 KM", 5.00m, "PN-KEJDSZ", new DateTime(2026, 7, 26, 14, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 3, 19, 0, 0, 0, DateTimeKind.Utc), null, 67, new DateTime(2026, 7, 26, 14, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 3, 17, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 5.00m, new DateTime(2026, 8, 3, 19, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 51, "Dnevna 1 h × 1,00 KM, Noćna 3 h × 0,50 KM", 2.50m, "PN-XJ5UQL", new DateTime(2026, 7, 29, 10, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 4, 21, 0, 0, 0, DateTimeKind.Utc), null, 169, new DateTime(2026, 7, 29, 10, 38, 0, 0, DateTimeKind.Utc), 1, 0.25m, new DateTime(2026, 8, 4, 17, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.25m, new DateTime(2026, 8, 4, 21, 0, 0, 0, DateTimeKind.Utc), 2, 2 },
                    { 52, "Jutarnja 2 h × 0,80 KM", 1.60m, "PN-HYM5SW", new DateTime(2026, 7, 27, 19, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 5, 8, 0, 0, 0, DateTimeKind.Utc), null, 296, new DateTime(2026, 7, 27, 19, 38, 0, 0, DateTimeKind.Utc), 3, 0.32m, new DateTime(2026, 8, 5, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.28m, new DateTime(2026, 8, 5, 8, 0, 0, 0, DateTimeKind.Utc), 6, 7 },
                    { 53, "Jutarnja 1 h × 1,60 KM", 1.60m, "PN-EQFGFN", new DateTime(2026, 7, 28, 22, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 6, 7, 0, 0, 0, DateTimeKind.Utc), null, 2, new DateTime(2026, 7, 28, 22, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 6, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.32m, 3, 1.28m, new DateTime(2026, 8, 6, 7, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 54, "Aerodrom radni dan 24 h × 1,50 KM", 25.00m, "PN-U6GFMT", new DateTime(2026, 8, 5, 23, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 7, 6, 0, 0, 0, DateTimeKind.Utc), null, 561, new DateTime(2026, 8, 5, 23, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 6, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 25.00m, new DateTime(2026, 8, 7, 6, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 55, "Dnevna 2 h × 1,40 KM", 2.80m, "PN-DJR7LY", new DateTime(2026, 8, 1, 5, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 7, 13, 0, 0, 0, DateTimeKind.Utc), null, 521, new DateTime(2026, 8, 1, 5, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 7, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.80m, new DateTime(2026, 8, 7, 13, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 56, "Dnevna 3 h × 2,00 KM", 6.00m, "PN-8ZFT54", new DateTime(2026, 7, 31, 8, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 7, 18, 0, 0, 0, DateTimeKind.Utc), null, 118, new DateTime(2026, 7, 31, 8, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 7, 15, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 6.00m, new DateTime(2026, 8, 7, 6, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 57, "Vikend 5 h × 1,12 KM", 5.60m, "PN-5VUJW2", new DateTime(2026, 8, 6, 2, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 8, 15, 0, 0, 0, DateTimeKind.Utc), null, 477, new DateTime(2026, 8, 6, 2, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 8, 10, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 5.60m, new DateTime(2026, 8, 8, 15, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 58, "Vikend 3 h × 0,56 KM", 1.68m, "PN-UHJJ26", new DateTime(2026, 8, 5, 5, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 8, 14, 0, 0, 0, DateTimeKind.Utc), null, 425, new DateTime(2026, 8, 5, 6, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 8, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.68m, new DateTime(2026, 8, 8, 14, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 59, "Vikend 1 h × 1,40 KM", 1.40m, "PN-R79CJF", new DateTime(2026, 7, 30, 12, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 8, 17, 0, 0, 0, DateTimeKind.Utc), null, 107, new DateTime(2026, 7, 30, 12, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 8, 16, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.40m, new DateTime(2026, 8, 8, 17, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 60, "Vikend 1 h × 1,40 KM", 1.40m, "PN-DZVGNN", new DateTime(2026, 8, 5, 7, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 9, 17, 0, 0, 0, DateTimeKind.Utc), null, 202, new DateTime(2026, 8, 5, 7, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 9, 16, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.40m, new DateTime(2026, 8, 9, 17, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 61, "Dnevna 3 h × 2,00 KM", 6.00m, "PN-FCCBW8", new DateTime(2026, 8, 4, 5, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 10, 14, 0, 0, 0, DateTimeKind.Utc), null, 81, new DateTime(2026, 8, 4, 5, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 10, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 6.00m, new DateTime(2026, 8, 10, 14, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 62, "Dnevna 1 h × 1,60 KM", 1.60m, "PN-6JXEMQ", new DateTime(2026, 8, 8, 21, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 11, 9, 0, 0, 0, DateTimeKind.Utc), null, 418, new DateTime(2026, 8, 8, 21, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 11, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.60m, new DateTime(2026, 8, 11, 9, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 63, "Jutarnja 3 h × 1,28 KM, Dnevna 1 h × 1,60 KM", 5.44m, "PN-X83K8P", new DateTime(2026, 8, 2, 21, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 12, 9, 0, 0, 0, DateTimeKind.Utc), null, 404, new DateTime(2026, 8, 2, 21, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 12, 5, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 5.44m, new DateTime(2026, 8, 12, 9, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 64, "Aerodrom radni dan 24 h × 1,50 KM", 25.00m, "PN-55KV4Q", new DateTime(2026, 8, 6, 20, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 14, 7, 0, 0, 0, DateTimeKind.Utc), null, 573, new DateTime(2026, 8, 6, 20, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 13, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 25.00m, new DateTime(2026, 8, 14, 7, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 65, "Dnevna 1 h × 1,40 KM", 1.40m, "PN-WJBQ96", new DateTime(2026, 8, 11, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 13, 15, 0, 0, 0, DateTimeKind.Utc), null, 520, new DateTime(2026, 8, 11, 11, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 13, 14, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.40m, new DateTime(2026, 8, 13, 15, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 66, "Dnevna 1 h × 2,00 KM, Noćna 2 h × 1,00 KM", 4.00m, "PN-DGK3KG", new DateTime(2026, 8, 5, 7, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 14, 20, 0, 0, 0, DateTimeKind.Utc), null, 202, new DateTime(2026, 8, 5, 7, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 14, 17, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.00m, new DateTime(2026, 8, 14, 20, 0, 0, 0, DateTimeKind.Utc), 6, 7 },
                    { 67, "Vikend 3 h × 1,40 KM", 4.20m, "PN-KSGMXK", new DateTime(2026, 8, 5, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 15, 8, 0, 0, 0, DateTimeKind.Utc), null, 366, new DateTime(2026, 8, 5, 20, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 15, 5, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.20m, new DateTime(2026, 8, 15, 8, 0, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 68, "Jutarnja 1 h × 2,40 KM", 2.40m, "PN-37HT8J", new DateTime(2026, 8, 14, 1, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 17, 7, 0, 0, 0, DateTimeKind.Utc), null, 41, new DateTime(2026, 8, 14, 1, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 17, 6, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 2.40m, new DateTime(2026, 8, 14, 1, 27, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 69, "Jutarnja 2 h × 1,60 KM", 3.20m, "PN-RNYG9E", new DateTime(2026, 8, 13, 2, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 17, 8, 0, 0, 0, DateTimeKind.Utc), null, 127, new DateTime(2026, 8, 13, 2, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 17, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.64m, 3, 2.56m, new DateTime(2026, 8, 17, 8, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 70, "Dnevna 3 h × 2,00 KM", 6.00m, "PN-X3YBEY", new DateTime(2026, 8, 11, 8, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 17, 15, 0, 0, 0, DateTimeKind.Utc), null, 191, new DateTime(2026, 8, 11, 8, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 17, 12, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 6.00m, new DateTime(2026, 8, 11, 8, 38, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 71, "Jutarnja 2 h × 0,80 KM, Dnevna 3 h × 1,00 KM", 4.60m, "PN-ALTNH2", new DateTime(2026, 8, 14, 23, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 19, 11, 0, 0, 0, DateTimeKind.Utc), null, 287, new DateTime(2026, 8, 15, 0, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 19, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.60m, new DateTime(2026, 8, 19, 11, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 72, "Dnevna 3 h × 1,00 KM", 3.00m, "PN-JFJCFG", new DateTime(2026, 8, 14, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 19, 14, 0, 0, 0, DateTimeKind.Utc), null, 314, new DateTime(2026, 8, 14, 4, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 19, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 3.00m, new DateTime(2026, 8, 19, 14, 0, 0, 0, DateTimeKind.Utc), 6, 8 },
                    { 73, "Dnevna 2 h × 1,00 KM", 2.00m, "PN-JT4SN4", new DateTime(2026, 8, 15, 8, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 21, 12, 0, 0, 0, DateTimeKind.Utc), null, 308, new DateTime(2026, 8, 15, 8, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 21, 10, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.00m, new DateTime(2026, 8, 21, 12, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 74, "Dnevna 2 h × 2,00 KM", 4.00m, "PN-XHARFK", new DateTime(2026, 8, 20, 4, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 21, 15, 0, 0, 0, DateTimeKind.Utc), null, 200, new DateTime(2026, 8, 20, 4, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 21, 13, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 4.00m, new DateTime(2026, 8, 20, 21, 0, 0, 0, DateTimeKind.Utc), 6, 7 },
                    { 75, "Vikend 1 h × 2,10 KM", 2.10m, "PN-4TXZCD", new DateTime(2026, 8, 21, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 22, 7, 0, 0, 0, DateTimeKind.Utc), null, 235, new DateTime(2026, 8, 21, 1, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 22, 6, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 2.10m, new DateTime(2026, 8, 21, 17, 0, 0, 0, DateTimeKind.Utc), 6, 7 },
                    { 76, "Vikend 2 h × 1,40 KM", 2.80m, "PN-M3GSR9", new DateTime(2026, 8, 19, 9, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 23, 18, 0, 0, 0, DateTimeKind.Utc), null, 346, new DateTime(2026, 8, 19, 9, 38, 0, 0, DateTimeKind.Utc), 1, 0.28m, new DateTime(2026, 8, 23, 16, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.52m, new DateTime(2026, 8, 23, 18, 0, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 77, "Dnevna 4 h × 2,00 KM", 8.00m, "PN-6FU2AB", new DateTime(2026, 8, 21, 1, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 25, 13, 0, 0, 0, DateTimeKind.Utc), null, 19, new DateTime(2026, 8, 21, 1, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 25, 9, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 8.00m, new DateTime(2026, 8, 21, 1, 50, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 78, "Jutarnja 3 h × 2,40 KM, Dnevna 5 h × 3,00 KM", 22.20m, "PN-V6LG9N", new DateTime(2026, 8, 25, 22, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 26, 13, 0, 0, 0, DateTimeKind.Utc), null, 213, new DateTime(2026, 8, 25, 23, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 26, 5, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 22.20m, new DateTime(2026, 8, 26, 13, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 79, "Jutarnja 3 h × 2,40 KM, Dnevna 2 h × 3,00 KM", 13.20m, "PN-PPM7WZ", new DateTime(2026, 8, 21, 22, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, 214, new DateTime(2026, 8, 21, 22, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 26, 5, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 13.20m, new DateTime(2026, 8, 26, 10, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 80, "Dnevna 1 h × 1,60 KM", 1.60m, "PN-2T64A3", new DateTime(2026, 8, 23, 12, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 26, 18, 0, 0, 0, DateTimeKind.Utc), null, 471, new DateTime(2026, 8, 23, 12, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 26, 17, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.60m, new DateTime(2026, 8, 26, 18, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 81, "Jutarnja 3 h × 1,28 KM", 3.84m, "PN-NANLYD", new DateTime(2026, 8, 18, 23, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 27, 8, 0, 0, 0, DateTimeKind.Utc), null, 410, new DateTime(2026, 8, 18, 23, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 27, 5, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 3.84m, new DateTime(2026, 8, 27, 8, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 82, "Aerodrom radni dan 16 h × 1,50 KM, Aerodrom vikend 32 h × 1,20 KM", 25.00m, "PN-4PSPNH", new DateTime(2026, 8, 19, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 30, 6, 0, 0, 0, DateTimeKind.Utc), null, 563, new DateTime(2026, 8, 19, 21, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 8, 28, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 25.00m, new DateTime(2026, 8, 30, 6, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 83, "Dnevna 1 h × 2,00 KM", 2.00m, "PN-ENSPQZ", new DateTime(2026, 8, 26, 3, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, 202, new DateTime(2026, 8, 26, 4, 3, 0, 0, DateTimeKind.Utc), 1, 0.20m, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.80m, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 84, "Jutarnja 1 h × 0,80 KM, Dnevna 3 h × 1,00 KM", 3.80m, "PN-E8BJL7", new DateTime(2026, 8, 28, 23, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 2, 11, 0, 0, 0, DateTimeKind.Utc), null, 133, new DateTime(2026, 8, 28, 23, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 2, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 3.80m, new DateTime(2026, 9, 2, 11, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 85, "Jutarnja 2 h × 1,60 KM, Dnevna 6 h × 2,00 KM", 15.20m, "PN-LT5WR6", new DateTime(2026, 8, 30, 0, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 4, 14, 0, 0, 0, DateTimeKind.Utc), null, 118, new DateTime(2026, 8, 30, 0, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 4, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 15.20m, new DateTime(2026, 9, 4, 14, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 86, "Dnevna 5 h × 2,00 KM", 10.00m, "PN-VKNVW3", new DateTime(2026, 8, 30, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 4, 14, 0, 0, 0, DateTimeKind.Utc), null, 198, new DateTime(2026, 8, 30, 4, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 4, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 10.00m, new DateTime(2026, 9, 4, 14, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 87, "Dnevna 2 h × 2,00 KM", 4.00m, "PN-QYF332", new DateTime(2026, 9, 8, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 10, 15, 0, 0, 0, DateTimeKind.Utc), null, 332, new DateTime(2026, 9, 8, 4, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 10, 13, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 4.00m, new DateTime(2026, 9, 8, 4, 50, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 88, "Dnevna 3 h × 3,00 KM", 9.00m, "PN-SPZYT8", new DateTime(2026, 9, 8, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 10, 17, 0, 0, 0, DateTimeKind.Utc), null, 230, new DateTime(2026, 9, 8, 13, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 10, 14, 0, 0, 0, DateTimeKind.Utc), 3, 2.70m, 2, 6.30m, new DateTime(2026, 9, 10, 17, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 89, "Aerodrom vikend 8 h × 1,20 KM", 9.60m, "PN-ZNA9TK", new DateTime(2026, 9, 4, 3, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 13, 14, 0, 0, 0, DateTimeKind.Utc), null, 577, new DateTime(2026, 9, 4, 3, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 13, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 9.60m, new DateTime(2026, 9, 13, 14, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 90, "Vikend 1 h × 1,40 KM", 1.40m, "PN-K9PZQR", new DateTime(2026, 9, 4, 3, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, 119, new DateTime(2026, 9, 4, 3, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 13, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.40m, new DateTime(2026, 9, 13, 10, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 91, "Jutarnja 3 h × 1,60 KM, Dnevna 1 h × 2,00 KM", 6.80m, "PN-EZ6GUZ", new DateTime(2026, 9, 5, 1, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 14, 9, 0, 0, 0, DateTimeKind.Utc), null, 101, new DateTime(2026, 9, 5, 1, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 14, 5, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 6.80m, new DateTime(2026, 9, 14, 9, 0, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 92, "Dnevna 1 h × 3,00 KM", 3.00m, "PN-2MUBSL", new DateTime(2026, 9, 8, 5, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 15, 12, 0, 0, 0, DateTimeKind.Utc), null, 219, new DateTime(2026, 9, 8, 6, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 15, 11, 0, 0, 0, DateTimeKind.Utc), 4, 0.90m, 2, 2.10m, new DateTime(2026, 9, 14, 9, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 93, "Dnevna 1 h × 1,00 KM", 1.00m, "PN-4KFT4W", new DateTime(2026, 9, 10, 8, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 17, 17, 0, 0, 0, DateTimeKind.Utc), null, 302, new DateTime(2026, 9, 10, 8, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 17, 16, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.00m, new DateTime(2026, 9, 17, 17, 0, 0, 0, DateTimeKind.Utc), 6, 7 },
                    { 94, "Dnevna 1 h × 2,00 KM, Noćna 4 h × 1,00 KM", 6.00m, "PN-7DC6YS", new DateTime(2026, 9, 14, 13, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 17, 22, 0, 0, 0, DateTimeKind.Utc), null, 205, new DateTime(2026, 9, 14, 14, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 17, 17, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 6.00m, new DateTime(2026, 9, 17, 22, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 95, "Vikend 3 h × 0,70 KM", 2.10m, "PN-U8CFBJ", new DateTime(2026, 9, 17, 9, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 20, 20, 0, 0, 0, DateTimeKind.Utc), null, 288, new DateTime(2026, 9, 17, 9, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 20, 17, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.10m, new DateTime(2026, 9, 20, 20, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 96, "Jutarnja 1 h × 1,28 KM", 1.28m, "PN-HXYWFU", new DateTime(2026, 9, 17, 23, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 21, 8, 0, 0, 0, DateTimeKind.Utc), null, 417, new DateTime(2026, 9, 17, 23, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 21, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.28m, new DateTime(2026, 9, 21, 8, 0, 0, 0, DateTimeKind.Utc), 2, 2 },
                    { 97, "Dnevna 1 h × 3,00 KM", 3.00m, "PN-RATY7K", new DateTime(2026, 9, 17, 0, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 22, 9, 0, 0, 0, DateTimeKind.Utc), null, 61, new DateTime(2026, 9, 17, 1, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 22, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 3.00m, new DateTime(2026, 9, 22, 9, 0, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 98, "Dnevna 2 h × 1,40 KM", 2.80m, "PN-Z9MCUU", new DateTime(2026, 9, 14, 3, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 22, 11, 0, 0, 0, DateTimeKind.Utc), null, 524, new DateTime(2026, 9, 14, 3, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 22, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.80m, new DateTime(2026, 9, 22, 11, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 99, "Jutarnja 2 h × 0,64 KM", 1.28m, "PN-N8NWX9", new DateTime(2026, 9, 17, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 23, 8, 0, 0, 0, DateTimeKind.Utc), null, 453, new DateTime(2026, 9, 17, 21, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 23, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.28m, new DateTime(2026, 9, 23, 8, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 100, "Dnevna 1 h × 2,00 KM", 2.00m, "PN-8AL6QX", new DateTime(2026, 9, 14, 6, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 23, 9, 0, 0, 0, DateTimeKind.Utc), null, 6, new DateTime(2026, 9, 14, 7, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 23, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.00m, new DateTime(2026, 9, 23, 9, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 101, "Dnevna 2 h × 1,40 KM, Noćna 2 h × 0,70 KM", 4.20m, "PN-JS6HZN", new DateTime(2026, 9, 16, 6, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 24, 20, 0, 0, 0, DateTimeKind.Utc), null, 521, new DateTime(2026, 9, 16, 7, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 24, 16, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 4.20m, new DateTime(2026, 9, 23, 8, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 102, "Aerodrom vikend 8 h × 1,20 KM", 9.60m, "PN-HNMA9F", new DateTime(2026, 9, 22, 3, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 27, 15, 0, 0, 0, DateTimeKind.Utc), null, 585, new DateTime(2026, 9, 22, 3, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 27, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 9.60m, new DateTime(2026, 9, 27, 15, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 103, "Vikend 2 h × 1,40 KM", 2.80m, "PN-MJM6SM", new DateTime(2026, 9, 23, 1, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 27, 14, 0, 0, 0, DateTimeKind.Utc), null, 97, new DateTime(2026, 9, 23, 1, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 27, 12, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.80m, new DateTime(2026, 9, 27, 14, 0, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 104, "Dnevna 2 h × 1,00 KM", 2.00m, "PN-N4JHMV", new DateTime(2026, 9, 27, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 28, 11, 0, 0, 0, DateTimeKind.Utc), null, 141, new DateTime(2026, 9, 27, 4, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 28, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.00m, new DateTime(2026, 9, 28, 11, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 105, "Dnevna 8 h × 3,00 KM", 24.00m, "PN-FJ8BQD", new DateTime(2026, 9, 24, 6, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 29, 16, 0, 0, 0, DateTimeKind.Utc), null, 228, new DateTime(2026, 9, 24, 6, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 29, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 24.00m, new DateTime(2026, 9, 29, 16, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 106, "Dnevna 3 h × 1,60 KM", 4.80m, "PN-HPN5EJ", new DateTime(2026, 9, 24, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 30, 13, 0, 0, 0, DateTimeKind.Utc), null, 478, new DateTime(2026, 9, 24, 4, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 9, 30, 10, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.80m, new DateTime(2026, 9, 30, 13, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 107, "Dnevna 2 h × 1,00 KM", 2.00m, "PN-U87BNT", new DateTime(2026, 9, 28, 23, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 2, 11, 0, 0, 0, DateTimeKind.Utc), null, 166, new DateTime(2026, 9, 28, 23, 50, 0, 0, DateTimeKind.Utc), 1, 0.20m, new DateTime(2026, 10, 2, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.80m, new DateTime(2026, 10, 2, 11, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 108, "Dnevna 3 h × 2,00 KM", 6.00m, "PN-JSKETP", new DateTime(2026, 10, 2, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 2, 14, 0, 0, 0, DateTimeKind.Utc), null, 108, new DateTime(2026, 10, 2, 10, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 2, 11, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 6.00m, new DateTime(2026, 10, 2, 10, 15, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 109, "Vikend 4 h × 0,70 KM", 2.80m, "PN-7LFPJS", new DateTime(2026, 9, 26, 5, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 3, 11, 0, 0, 0, DateTimeKind.Utc), null, 252, new DateTime(2026, 9, 26, 6, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 3, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.80m, new DateTime(2026, 10, 3, 11, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 110, "Vikend 5 h × 1,12 KM", 5.60m, "PN-MKDZRF", new DateTime(2026, 10, 1, 20, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 4, 11, 0, 0, 0, DateTimeKind.Utc), null, 477, new DateTime(2026, 10, 1, 20, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 4, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 5.60m, new DateTime(2026, 10, 4, 11, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 111, "Vikend 8 h × 1,40 KM", 11.20m, "PN-DFKSZX", new DateTime(2026, 9, 30, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 4, 14, 0, 0, 0, DateTimeKind.Utc), null, 109, new DateTime(2026, 9, 30, 1, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 4, 6, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 11.20m, new DateTime(2026, 10, 3, 14, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 112, "Jutarnja 1 h × 1,60 KM", 1.60m, "PN-FMDLZN", new DateTime(2026, 10, 5, 0, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 6, 7, 0, 0, 0, DateTimeKind.Utc), null, 37, new DateTime(2026, 10, 5, 0, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 6, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.60m, new DateTime(2026, 10, 6, 7, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 113, "Dnevna 2 h × 3,00 KM", 6.00m, "PN-WQV7GV", new DateTime(2026, 10, 3, 2, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 7, 12, 0, 0, 0, DateTimeKind.Utc), null, 244, new DateTime(2026, 10, 3, 3, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 7, 10, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 6.00m, new DateTime(2026, 10, 7, 12, 0, 0, 0, DateTimeKind.Utc), 6, 8 },
                    { 114, "Jutarnja 3 h × 0,80 KM, Dnevna 2 h × 1,00 KM", 4.40m, "PN-RUGWLZ", new DateTime(2026, 10, 3, 18, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, 178, new DateTime(2026, 10, 3, 18, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 9, 5, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.40m, new DateTime(2026, 10, 9, 10, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 115, "Dnevna 2 h × 3,00 KM", 6.00m, "PN-VB6DAY", new DateTime(2026, 10, 6, 3, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 9, 15, 0, 0, 0, DateTimeKind.Utc), null, 216, new DateTime(2026, 10, 6, 4, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 9, 13, 0, 0, 0, DateTimeKind.Utc), 3, 1.80m, 2, 4.20m, new DateTime(2026, 10, 9, 15, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 116, "Dnevna 3 h × 2,00 KM", 6.00m, "PN-Q4DYWG", new DateTime(2026, 10, 11, 23, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, 349, new DateTime(2026, 10, 11, 23, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 13, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 6.00m, new DateTime(2026, 10, 13, 12, 0, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 117, "Dnevna 2 h × 1,60 KM", 3.20m, "PN-U5MM97", new DateTime(2026, 10, 4, 3, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, 407, new DateTime(2026, 10, 4, 3, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 13, 10, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 3.20m, new DateTime(2026, 10, 13, 12, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 118, "Jutarnja 1 h × 1,12 KM, Dnevna 1 h × 1,40 KM", 2.52m, "PN-FRPWVR", new DateTime(2026, 10, 16, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 16, 9, 0, 0, 0, DateTimeKind.Utc), null, 517, new DateTime(2026, 10, 16, 0, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 16, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.52m, new DateTime(2026, 10, 16, 9, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 119, "Vikend 5 h × 2,10 KM", 10.50m, "PN-C5UCJ4", new DateTime(2026, 10, 16, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 17, 11, 0, 0, 0, DateTimeKind.Utc), null, 239, new DateTime(2026, 10, 16, 21, 15, 0, 0, DateTimeKind.Utc), 2, 5.00m, new DateTime(2026, 10, 17, 6, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 5.50m, new DateTime(2026, 10, 17, 11, 0, 0, 0, DateTimeKind.Utc), 6, 7 },
                    { 120, "Vikend 5 h × 1,40 KM", 7.00m, "PN-SRV4AM", new DateTime(2026, 10, 11, 2, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 17, 13, 0, 0, 0, DateTimeKind.Utc), null, 110, new DateTime(2026, 10, 11, 2, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 17, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 7.00m, new DateTime(2026, 10, 17, 13, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 121, "Dnevna 3 h × 3,00 KM", 9.00m, "PN-PMBY44", new DateTime(2026, 10, 13, 3, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 19, 14, 0, 0, 0, DateTimeKind.Utc), null, 215, new DateTime(2026, 10, 13, 3, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 19, 11, 0, 0, 0, DateTimeKind.Utc), 3, 2.70m, 2, 6.30m, new DateTime(2026, 10, 19, 14, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 122, "Dnevna 2 h × 1,40 KM", 2.80m, "PN-6FC8QL", new DateTime(2026, 10, 18, 2, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 19, 14, 0, 0, 0, DateTimeKind.Utc), null, 517, new DateTime(2026, 10, 18, 2, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 19, 12, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.80m, new DateTime(2026, 10, 19, 14, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 123, "Dnevna 2 h × 0,80 KM", 1.60m, "PN-9RXT56", new DateTime(2026, 10, 20, 4, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 20, 13, 0, 0, 0, DateTimeKind.Utc), null, 430, new DateTime(2026, 10, 20, 4, 15, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 20, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.60m, new DateTime(2026, 10, 20, 13, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 124, "Jutarnja 1 h × 2,40 KM, Dnevna 1 h × 3,00 KM", 5.40m, "PN-EN6RUE", new DateTime(2026, 10, 14, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 22, 9, 0, 0, 0, DateTimeKind.Utc), null, 220, new DateTime(2026, 10, 14, 4, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 22, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 5.40m, new DateTime(2026, 10, 22, 9, 0, 0, 0, DateTimeKind.Utc), 7, 9 },
                    { 125, "Dnevna 1 h × 2,00 KM", 2.00m, "PN-MECX4T", new DateTime(2026, 10, 15, 6, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 22, 9, 0, 0, 0, DateTimeKind.Utc), null, 356, new DateTime(2026, 10, 15, 7, 3, 0, 0, DateTimeKind.Utc), 1, 0.20m, new DateTime(2026, 10, 22, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.80m, new DateTime(2026, 10, 22, 9, 0, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 126, "Dnevna 1 h × 2,00 KM", 2.00m, "PN-FLU3CT", new DateTime(2026, 10, 20, 5, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 22, 17, 0, 0, 0, DateTimeKind.Utc), null, 4, new DateTime(2026, 10, 20, 5, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 22, 16, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 2.00m, new DateTime(2026, 10, 20, 5, 27, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 127, "Dnevna 8 h × 1,00 KM", 8.00m, "PN-Q5UJ4C", new DateTime(2026, 10, 22, 23, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 27, 19, 0, 0, 0, DateTimeKind.Utc), null, 185, new DateTime(2026, 10, 22, 23, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 27, 11, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 8.00m, new DateTime(2026, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 128, "Dnevna 1 h × 2,00 KM, Noćna 1 h × 1,00 KM", 3.00m, "PN-WQN66E", new DateTime(2026, 10, 27, 8, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 27, 20, 0, 0, 0, DateTimeKind.Utc), null, 10, new DateTime(2026, 10, 27, 9, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 10, 27, 18, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 3.00m, new DateTime(2026, 10, 27, 9, 3, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 129, "Aerodrom vikend 8 h × 1,20 KM", 9.60m, "PN-X3URQE", new DateTime(2026, 10, 31, 21, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc), null, 577, new DateTime(2026, 10, 31, 21, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 1, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 9.60m, new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 130, "Aerodrom radni dan 24 h × 1,50 KM", 25.00m, "PN-R7CG9N", new DateTime(2026, 10, 25, 9, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 3, 16, 0, 0, 0, DateTimeKind.Utc), null, 563, new DateTime(2026, 10, 25, 9, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 2, 16, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 25.00m, new DateTime(2026, 11, 3, 16, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 131, "Dnevna 8 h × 2,00 KM", 16.00m, "PN-8HVRYZ", new DateTime(2026, 11, 1, 1, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 4, 17, 0, 0, 0, DateTimeKind.Utc), null, 92, new DateTime(2026, 11, 1, 1, 38, 0, 0, DateTimeKind.Utc), 1, 1.60m, new DateTime(2026, 11, 4, 9, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 14.40m, new DateTime(2026, 11, 1, 1, 38, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 132, "Dnevna 5 h × 1,60 KM", 8.00m, "PN-KHRSN4", new DateTime(2026, 10, 26, 3, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 4, 19, 0, 0, 0, DateTimeKind.Utc), null, 410, new DateTime(2026, 10, 26, 3, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 4, 14, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 8.00m, new DateTime(2026, 11, 4, 19, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 133, "Dnevna 4 h × 1,40 KM", 5.60m, "PN-TWJ2CW", new DateTime(2026, 10, 30, 0, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 6, 15, 0, 0, 0, DateTimeKind.Utc), null, 533, new DateTime(2026, 10, 30, 1, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 6, 11, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 5.60m, new DateTime(2026, 11, 4, 14, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 134, "Dnevna 1 h × 1,60 KM", 1.60m, "PN-UU7VY6", new DateTime(2026, 11, 1, 4, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 6, 15, 0, 0, 0, DateTimeKind.Utc), null, 463, new DateTime(2026, 11, 1, 4, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 6, 14, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.60m, new DateTime(2026, 11, 6, 15, 0, 0, 0, DateTimeKind.Utc), 10, 12 },
                    { 135, "Vikend 1 h × 1,40 KM", 1.40m, "PN-Z9KBDY", new DateTime(2026, 11, 7, 2, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 7, 9, 0, 0, 0, DateTimeKind.Utc), null, 360, new DateTime(2026, 11, 7, 2, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 7, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 1.40m, new DateTime(2026, 11, 7, 9, 0, 0, 0, DateTimeKind.Utc), 8, 10 },
                    { 136, "Vikend 4 h × 2,10 KM", 8.40m, "PN-ZCZ3VZ", new DateTime(2026, 10, 30, 7, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 7, 22, 0, 0, 0, DateTimeKind.Utc), null, 223, new DateTime(2026, 10, 30, 7, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 7, 18, 0, 0, 0, DateTimeKind.Utc), 3, 2.52m, 2, 5.88m, new DateTime(2026, 11, 7, 22, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 137, "Jutarnja 1 h × 1,60 KM, Dnevna 1 h × 2,00 KM", 3.60m, "PN-3PZ7LY", new DateTime(2026, 11, 10, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, 125, new DateTime(2026, 11, 10, 6, 15, 0, 0, DateTimeKind.Utc), 1, 0.36m, new DateTime(2026, 11, 19, 8, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 3.24m, new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 138, "Jutarnja 2 h × 1,60 KM", 3.20m, "PN-ZN7XR9", new DateTime(2026, 11, 22, 23, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 24, 9, 0, 0, 0, DateTimeKind.Utc), null, 125, new DateTime(2026, 11, 22, 23, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 24, 7, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 3.20m, new DateTime(2026, 11, 22, 23, 54, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 139, "Praznik 8 h × 1,00 KM", 8.00m, "PN-EXR9UD", new DateTime(2026, 11, 25, 8, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 25, 19, 0, 0, 0, DateTimeKind.Utc), null, 110, new DateTime(2026, 11, 25, 9, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 25, 11, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 8.00m, new DateTime(2026, 11, 25, 19, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 140, "Praznik 4 h × 1,00 KM", 4.00m, "PN-773V5J", new DateTime(2026, 11, 19, 10, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 25, 22, 0, 0, 0, DateTimeKind.Utc), null, 127, new DateTime(2026, 11, 19, 11, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 25, 18, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.00m, new DateTime(2026, 11, 25, 22, 0, 0, 0, DateTimeKind.Utc), 3, 3 },
                    { 141, "Aerodrom radni dan 24 h × 1,50 KM", 25.00m, "PN-L4SEN6", new DateTime(2026, 11, 26, 5, 48, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Utc), null, 592, new DateTime(2026, 11, 26, 6, 3, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 26, 8, 0, 0, 0, DateTimeKind.Utc), 4, 0.00m, null, 25.00m, new DateTime(2026, 11, 26, 6, 24, 0, 0, DateTimeKind.Utc), 12, 14 },
                    { 142, "Dnevna 2 h × 1,00 KM", 2.00m, "PN-NT69AK", new DateTime(2026, 11, 22, 4, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 26, 11, 0, 0, 0, DateTimeKind.Utc), null, 280, new DateTime(2026, 11, 22, 4, 38, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 26, 9, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.00m, new DateTime(2026, 11, 26, 11, 0, 0, 0, DateTimeKind.Utc), 5, 6 },
                    { 143, "Vikend 2 h × 2,10 KM", 4.20m, "PN-MA8UHJ", new DateTime(2026, 11, 27, 10, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Utc), null, 41, new DateTime(2026, 11, 27, 10, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 28, 12, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.20m, new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Utc), 4, 4 },
                    { 144, "Aerodrom vikend 4 h × 1,20 KM", 4.80m, "PN-5QH9FL", new DateTime(2026, 11, 26, 5, 23, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 29, 17, 0, 0, 0, DateTimeKind.Utc), null, 561, new DateTime(2026, 11, 26, 5, 38, 0, 0, DateTimeKind.Utc), 1, 0.48m, new DateTime(2026, 11, 29, 13, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.32m, new DateTime(2026, 11, 29, 17, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 145, "Dnevna 1 h × 1,60 KM, Noćna 1 h × 0,80 KM", 2.40m, "PN-R49UDC", new DateTime(2026, 11, 26, 11, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 30, 20, 0, 0, 0, DateTimeKind.Utc), null, 416, new DateTime(2026, 11, 26, 11, 27, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 11, 30, 18, 0, 0, 0, DateTimeKind.Utc), 3, 0.48m, 4, 1.92m, new DateTime(2026, 11, 30, 20, 0, 0, 0, DateTimeKind.Utc), 9, 11 },
                    { 146, "Dnevna 2 h × 1,40 KM", 2.80m, "PN-RZCBAJ", new DateTime(2026, 11, 30, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 1, 16, 0, 0, 0, DateTimeKind.Utc), null, 511, new DateTime(2026, 11, 30, 6, 15, 0, 0, DateTimeKind.Utc), 1, 0.28m, new DateTime(2026, 12, 1, 14, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 2.52m, new DateTime(2026, 12, 1, 16, 0, 0, 0, DateTimeKind.Utc), 11, 13 },
                    { 147, "Dnevna 1 h × 1,00 KM, Noćna 7 h × 0,50 KM", 4.50m, "PN-L32XRE", new DateTime(2026, 11, 25, 10, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 4, 2, 0, 0, 0, DateTimeKind.Utc), null, 170, new DateTime(2026, 11, 25, 10, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 12, 3, 18, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 4.50m, new DateTime(2026, 12, 4, 2, 0, 0, 0, DateTimeKind.Utc), 2, 1 },
                    { 148, "Vikend 4 h × 1,40 KM", 5.60m, "PN-M4BDMY", new DateTime(2026, 12, 4, 2, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Utc), null, 330, new DateTime(2026, 12, 4, 2, 50, 0, 0, DateTimeKind.Utc), null, 0.00m, new DateTime(2026, 12, 5, 7, 0, 0, 0, DateTimeKind.Utc), 3, 0.00m, null, 5.60m, new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Utc), 2, 2 }
                });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "Body", "CreatedAt", "IsRead", "ReadAt", "ReservationId", "Title", "Type", "UserId" },
                values: new object[,]
                {
                    { 2, "Rezervacija PN-R7CG9N na parkingu Aerodrom je plaćena i potvrđena.", new DateTime(2026, 10, 25, 9, 43, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 10, 25, 11, 38, 0, 0, DateTimeKind.Utc), 130, "Rezervacija potvrđena", 2, 2 },
                    { 3, "Rezervacija PN-KHRSN4 na parkingu Trg slobode je plaćena i potvrđena.", new DateTime(2026, 10, 26, 3, 20, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 10, 26, 4, 1, 0, 0, DateTimeKind.Utc), 132, "Rezervacija potvrđena", 2, 11 },
                    { 4, "Rezervacija PN-ZCZ3VZ na parkingu Garaža Rondo je plaćena i potvrđena.", new DateTime(2026, 10, 30, 7, 43, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 10, 30, 10, 28, 0, 0, DateTimeKind.Utc), 136, "Rezervacija potvrđena", 2, 5 },
                    { 5, "Rezervacija PN-X3URQE na parkingu Aerodrom je plaćena i potvrđena.", new DateTime(2026, 10, 31, 21, 43, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 10, 31, 21, 55, 0, 0, DateTimeKind.Utc), 129, "Rezervacija potvrđena", 2, 12 },
                    { 6, "Rezervacija PN-8HVRYZ je otkazana jer plaćanje nije završeno na vrijeme.", new DateTime(2026, 11, 1, 1, 38, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 1, 6, 34, 0, 0, DateTimeKind.Utc), 131, "Rezervacija istekla", 4, 3 },
                    { 7, "Rezervacija PN-UU7VY6 na parkingu Kamberovića polje je plaćena i potvrđena.", new DateTime(2026, 11, 1, 4, 43, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 1, 7, 35, 0, 0, DateTimeKind.Utc), 134, "Rezervacija potvrđena", 2, 10 },
                    { 8, "Rezervacija PN-X3URQE je završena. Ocijenite parking Aerodrom.", new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 1, 15, 38, 0, 0, DateTimeKind.Utc), 129, "Rezervacija završena", 5, 12 },
                    { 10, "Rezervacija PN-R7CG9N je završena. Ocijenite parking Aerodrom.", new DateTime(2026, 11, 3, 16, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 3, 17, 10, 0, 0, DateTimeKind.Utc), 130, "Rezervacija završena", 5, 2 },
                    { 11, "Za rezervaciju PN-TWJ2CW vraćeno je 5,60 KM (100%).", new DateTime(2026, 11, 4, 14, 0, 40, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 4, 18, 17, 40, 0, DateTimeKind.Utc), 133, "Povrat novca", 8, 2 },
                    { 12, "Rezervacija PN-KHRSN4 je završena. Ocijenite parking Trg slobode.", new DateTime(2026, 11, 4, 19, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 4, 22, 11, 0, 0, DateTimeKind.Utc), 132, "Rezervacija završena", 5, 11 },
                    { 13, "Rezervacija PN-UU7VY6 je završena. Ocijenite parking Kamberovića polje.", new DateTime(2026, 11, 6, 15, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 6, 19, 59, 0, 0, DateTimeKind.Utc), 134, "Rezervacija završena", 5, 10 },
                    { 14, "Rezervacija PN-Z9KBDY na parkingu Kastel je plaćena i potvrđena.", new DateTime(2026, 11, 7, 2, 20, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 7, 2, 59, 0, 0, DateTimeKind.Utc), 135, "Rezervacija potvrđena", 2, 8 },
                    { 15, "Rezervacija PN-Z9KBDY je završena. Ocijenite parking Kastel.", new DateTime(2026, 11, 7, 9, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 7, 13, 26, 0, 0, DateTimeKind.Utc), 135, "Rezervacija završena", 5, 8 },
                    { 16, "Rezervacija PN-ZCZ3VZ je završena. Ocijenite parking Garaža Rondo.", new DateTime(2026, 11, 7, 22, 0, 0, 0, DateTimeKind.Utc), false, null, 136, "Rezervacija završena", 5, 5 },
                    { 17, "Rezervacija PN-3PZ7LY na parkingu Baščaršija je plaćena i potvrđena.", new DateTime(2026, 11, 10, 6, 8, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 10, 8, 29, 0, 0, DateTimeKind.Utc), 137, "Rezervacija potvrđena", 2, 12 },
                    { 18, "Rezervacija PN-3PZ7LY je završena. Ocijenite parking Baščaršija.", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), false, null, 137, "Rezervacija završena", 5, 12 },
                    { 19, "Rezervacija PN-773V5J na parkingu Baščaršija je plaćena i potvrđena.", new DateTime(2026, 11, 19, 10, 56, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 19, 15, 14, 0, 0, DateTimeKind.Utc), 140, "Rezervacija potvrđena", 2, 3 },
                    { 21, "Rezervacija PN-NT69AK na parkingu Stadion Bijeli Brijeg je plaćena i potvrđena.", new DateTime(2026, 11, 22, 4, 31, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 22, 4, 53, 0, 0, DateTimeKind.Utc), 142, "Rezervacija potvrđena", 2, 5 },
                    { 22, "Za rezervaciju PN-ZN7XR9 vraćeno je 3,20 KM (100%).", new DateTime(2026, 11, 22, 23, 54, 40, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 23, 3, 17, 40, 0, DateTimeKind.Utc), 138, "Povrat novca", 8, 3 },
                    { 23, "Rezervacija PN-EXR9UD na parkingu Baščaršija je plaćena i potvrđena.", new DateTime(2026, 11, 25, 8, 56, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 25, 12, 10, 0, 0, DateTimeKind.Utc), 139, "Rezervacija potvrđena", 2, 4 },
                    { 24, "Rezervacija PN-L32XRE na parkingu Otoka je plaćena i potvrđena.", new DateTime(2026, 11, 25, 10, 43, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 25, 12, 46, 0, 0, DateTimeKind.Utc), 147, "Rezervacija potvrđena", 2, 2 },
                    { 25, "Rezervacija PN-EXR9UD je završena. Ocijenite parking Baščaršija.", new DateTime(2026, 11, 25, 19, 0, 0, 0, DateTimeKind.Utc), false, null, 139, "Rezervacija završena", 5, 4 },
                    { 26, "Rezervacija PN-773V5J je završena. Ocijenite parking Baščaršija.", new DateTime(2026, 11, 25, 22, 0, 0, 0, DateTimeKind.Utc), false, null, 140, "Rezervacija završena", 5, 3 },
                    { 27, "Rezervacija PN-5QH9FL na parkingu Aerodrom je plaćena i potvrđena.", new DateTime(2026, 11, 26, 5, 31, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 26, 6, 59, 0, 0, DateTimeKind.Utc), 144, "Rezervacija potvrđena", 2, 2 },
                    { 28, "Za rezervaciju PN-L4SEN6 vraćeno je 12,50 KM (50%).", new DateTime(2026, 11, 26, 6, 24, 40, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 26, 8, 51, 40, 0, DateTimeKind.Utc), 141, "Povrat novca", 8, 12 },
                    { 29, "Rezervacija PN-NT69AK je završena. Ocijenite parking Stadion Bijeli Brijeg.", new DateTime(2026, 11, 26, 11, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 26, 13, 49, 0, 0, DateTimeKind.Utc), 142, "Rezervacija završena", 5, 5 },
                    { 30, "Rezervacija PN-R49UDC na parkingu Trg slobode je plaćena i potvrđena.", new DateTime(2026, 11, 26, 11, 20, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 26, 12, 9, 0, 0, DateTimeKind.Utc), 145, "Rezervacija potvrđena", 2, 9 },
                    { 31, "Rezervacija PN-MA8UHJ na parkingu Garaža BBI je plaćena i potvrđena.", new DateTime(2026, 11, 27, 10, 20, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 27, 14, 5, 0, 0, DateTimeKind.Utc), 143, "Rezervacija potvrđena", 2, 4 },
                    { 32, "Rezervacija PN-MA8UHJ je završena. Ocijenite parking Garaža BBI.", new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 28, 18, 48, 0, 0, DateTimeKind.Utc), 143, "Rezervacija završena", 5, 4 },
                    { 33, "Rezervacija PN-5QH9FL je završena. Ocijenite parking Aerodrom.", new DateTime(2026, 11, 29, 17, 0, 0, 0, DateTimeKind.Utc), false, null, 144, "Rezervacija završena", 5, 2 },
                    { 34, "Rezervacija PN-RZCBAJ na parkingu Platani je plaćena i potvrđena.", new DateTime(2026, 11, 30, 6, 8, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 11, 30, 9, 23, 0, 0, DateTimeKind.Utc), 146, "Rezervacija potvrđena", 2, 11 },
                    { 35, "Rezervacija PN-R49UDC je završena. Ocijenite parking Trg slobode.", new DateTime(2026, 11, 30, 20, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 1, 0, 32, 0, 0, DateTimeKind.Utc), 145, "Rezervacija završena", 5, 9 },
                    { 47, "Rezervacija PN-RZCBAJ je završena. Ocijenite parking Platani.", new DateTime(2026, 12, 1, 16, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 1, 17, 32, 0, 0, DateTimeKind.Utc), 146, "Rezervacija završena", 5, 11 },
                    { 48, "Rezervacija PN-L32XRE je završena. Ocijenite parking Otoka.", new DateTime(2026, 12, 4, 2, 0, 0, 0, DateTimeKind.Utc), true, new DateTime(2026, 12, 4, 5, 5, 0, 0, DateTimeKind.Utc), 147, "Rezervacija završena", 5, 2 },
                    { 49, "Rezervacija PN-M4BDMY na parkingu Gospodska je plaćena i potvrđena.", new DateTime(2026, 12, 4, 2, 43, 0, 0, DateTimeKind.Utc), false, null, 148, "Rezervacija potvrđena", 2, 2 },
                    { 54, "Rezervacija PN-M4BDMY je završena. Ocijenite parking Gospodska.", new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Utc), false, null, 148, "Rezervacija završena", 5, 2 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "AmountReceived", "CreatedAt", "Currency", "FailureMessage", "PaidAt", "Purpose", "ReservationId", "Status", "StripeChargeId", "StripePaymentIntentId", "SubscriptionId", "UserId" },
                values: new object[,]
                {
                    { 1, 8.00m, 8.00m, new DateTime(2026, 5, 25, 1, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 5, 25, 1, 39, 0, 0, DateTimeKind.Utc), 1, 1, 2, "ch_seed_000001", "pi_seed_000001", null, 10 },
                    { 2, 20.00m, 20.00m, new DateTime(2026, 5, 25, 8, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 5, 25, 8, 43, 0, 0, DateTimeKind.Utc), 1, 2, 2, "ch_seed_000002", "pi_seed_000002", null, 2 },
                    { 3, 5.00m, 5.00m, new DateTime(2026, 5, 27, 14, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 5, 27, 14, 53, 0, 0, DateTimeKind.Utc), 1, 3, 2, "ch_seed_000003", "pi_seed_000003", null, 8 },
                    { 4, 11.52m, 11.52m, new DateTime(2026, 6, 3, 3, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 3, 3, 41, 0, 0, DateTimeKind.Utc), 1, 4, 2, "ch_seed_000004", "pi_seed_000004", null, 10 },
                    { 5, 1.00m, 1.00m, new DateTime(2026, 6, 1, 1, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 1, 1, 21, 0, 0, DateTimeKind.Utc), 1, 5, 2, "ch_seed_000005", "pi_seed_000005", null, 2 },
                    { 6, 4.60m, 4.60m, new DateTime(2026, 5, 31, 0, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 5, 31, 0, 17, 0, 0, DateTimeKind.Utc), 1, 6, 2, "ch_seed_000006", "pi_seed_000006", null, 5 },
                    { 7, 4.03m, 4.03m, new DateTime(2026, 6, 4, 4, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 4, 4, 5, 0, 0, DateTimeKind.Utc), 1, 7, 2, "ch_seed_000007", "pi_seed_000007", null, 9 },
                    { 8, 7.80m, 7.80m, new DateTime(2026, 6, 3, 4, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 3, 4, 37, 0, 0, DateTimeKind.Utc), 1, 8, 2, "ch_seed_000008", "pi_seed_000008", null, 4 },
                    { 9, 4.00m, 4.00m, new DateTime(2026, 6, 3, 0, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 3, 0, 36, 0, 0, DateTimeKind.Utc), 1, 9, 2, "ch_seed_000009", "pi_seed_000009", null, 12 },
                    { 10, 1.60m, 1.60m, new DateTime(2026, 6, 7, 4, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 7, 4, 8, 0, 0, DateTimeKind.Utc), 1, 10, 4, "ch_seed_000010", "pi_seed_000010", null, 4 },
                    { 11, 16.00m, 16.00m, new DateTime(2026, 6, 3, 0, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 3, 0, 32, 0, 0, DateTimeKind.Utc), 1, 11, 2, "ch_seed_000011", "pi_seed_000011", null, 4 },
                    { 12, 8.80m, 8.80m, new DateTime(2026, 6, 12, 3, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 12, 3, 39, 0, 0, DateTimeKind.Utc), 1, 13, 2, "ch_seed_000012", "pi_seed_000012", null, 7 },
                    { 13, 4.00m, null, new DateTime(2026, 6, 4, 5, 2, 0, 0, DateTimeKind.Utc), "bam", "Kartica je odbijena (card_declined).", null, 1, 14, 3, null, "pi_seed_000013", null, 3 },
                    { 14, 2.00m, 2.00m, new DateTime(2026, 6, 7, 4, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 7, 4, 38, 0, 0, DateTimeKind.Utc), 1, 15, 2, "ch_seed_000014", "pi_seed_000014", null, 4 },
                    { 15, 4.00m, 4.00m, new DateTime(2026, 6, 21, 6, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 21, 6, 13, 0, 0, DateTimeKind.Utc), 1, 16, 2, "ch_seed_000015", "pi_seed_000015", null, 7 },
                    { 16, 8.00m, 8.00m, new DateTime(2026, 6, 16, 9, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 16, 9, 8, 0, 0, DateTimeKind.Utc), 1, 17, 2, "ch_seed_000016", "pi_seed_000016", null, 12 },
                    { 17, 6.00m, 6.00m, new DateTime(2026, 6, 17, 11, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 17, 11, 4, 0, 0, DateTimeKind.Utc), 1, 18, 2, "ch_seed_000017", "pi_seed_000017", null, 3 },
                    { 18, 4.00m, 4.00m, new DateTime(2026, 6, 26, 7, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 26, 7, 20, 0, 0, DateTimeKind.Utc), 1, 19, 2, "ch_seed_000018", "pi_seed_000018", null, 7 },
                    { 19, 9.60m, 9.60m, new DateTime(2026, 6, 18, 19, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 18, 19, 24, 0, 0, DateTimeKind.Utc), 1, 20, 2, "ch_seed_000019", "pi_seed_000019", null, 2 },
                    { 20, 9.40m, 9.40m, new DateTime(2026, 6, 24, 2, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 24, 2, 37, 0, 0, DateTimeKind.Utc), 1, 21, 2, "ch_seed_000020", "pi_seed_000020", null, 3 },
                    { 21, 3.00m, 3.00m, new DateTime(2026, 6, 30, 6, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 30, 6, 31, 0, 0, DateTimeKind.Utc), 1, 22, 2, "ch_seed_000021", "pi_seed_000021", null, 6 },
                    { 22, 10.00m, 10.00m, new DateTime(2026, 6, 27, 6, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 27, 6, 41, 0, 0, DateTimeKind.Utc), 1, 23, 2, "ch_seed_000022", "pi_seed_000022", null, 6 },
                    { 23, 4.20m, 4.20m, new DateTime(2026, 6, 22, 7, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 22, 7, 9, 0, 0, DateTimeKind.Utc), 1, 24, 2, "ch_seed_000023", "pi_seed_000023", null, 5 },
                    { 24, 4.80m, 4.80m, new DateTime(2026, 6, 28, 8, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 28, 8, 24, 0, 0, DateTimeKind.Utc), 1, 25, 2, "ch_seed_000024", "pi_seed_000024", null, 2 },
                    { 25, 2.80m, 2.80m, new DateTime(2026, 7, 4, 4, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 4, 4, 19, 0, 0, DateTimeKind.Utc), 1, 26, 2, "ch_seed_000025", "pi_seed_000025", null, 12 },
                    { 26, 6.30m, 6.30m, new DateTime(2026, 6, 30, 4, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 30, 4, 38, 0, 0, DateTimeKind.Utc), 1, 27, 2, "ch_seed_000026", "pi_seed_000026", null, 10 },
                    { 27, 6.08m, 6.08m, new DateTime(2026, 7, 2, 2, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 2, 2, 29, 0, 0, DateTimeKind.Utc), 1, 28, 2, "ch_seed_000027", "pi_seed_000027", null, 12 },
                    { 28, 4.00m, 4.00m, new DateTime(2026, 7, 1, 9, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 1, 9, 17, 0, 0, DateTimeKind.Utc), 1, 29, 4, "ch_seed_000028", "pi_seed_000028", null, 2 },
                    { 29, 7.60m, 7.60m, new DateTime(2026, 6, 29, 0, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 6, 29, 0, 26, 0, 0, DateTimeKind.Utc), 1, 30, 2, "ch_seed_000029", "pi_seed_000029", null, 3 },
                    { 30, 1.00m, 1.00m, new DateTime(2026, 7, 5, 4, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 5, 4, 52, 0, 0, DateTimeKind.Utc), 1, 31, 2, "ch_seed_000030", "pi_seed_000030", null, 2 },
                    { 31, 0.70m, 0.70m, new DateTime(2026, 7, 8, 6, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 8, 6, 30, 0, 0, DateTimeKind.Utc), 1, 32, 5, "ch_seed_000031", "pi_seed_000031", null, 7 },
                    { 32, 7.50m, 7.50m, new DateTime(2026, 7, 13, 3, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 13, 3, 43, 0, 0, DateTimeKind.Utc), 1, 33, 2, "ch_seed_000032", "pi_seed_000032", null, 8 },
                    { 33, 4.00m, 4.00m, new DateTime(2026, 7, 9, 6, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 9, 6, 15, 0, 0, DateTimeKind.Utc), 1, 34, 5, "ch_seed_000033", "pi_seed_000033", null, 4 },
                    { 34, 7.20m, 7.20m, new DateTime(2026, 7, 15, 3, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 15, 3, 8, 0, 0, DateTimeKind.Utc), 1, 35, 2, "ch_seed_000034", "pi_seed_000034", null, 2 },
                    { 35, 13.50m, 13.50m, new DateTime(2026, 7, 8, 10, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 8, 10, 32, 0, 0, DateTimeKind.Utc), 1, 36, 2, "ch_seed_000035", "pi_seed_000035", null, 6 },
                    { 36, 2.80m, 2.80m, new DateTime(2026, 7, 15, 0, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 15, 0, 20, 0, 0, DateTimeKind.Utc), 1, 37, 2, "ch_seed_000036", "pi_seed_000036", null, 2 },
                    { 37, 0.90m, 0.90m, new DateTime(2026, 7, 18, 8, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 18, 8, 51, 0, 0, DateTimeKind.Utc), 1, 38, 2, "ch_seed_000037", "pi_seed_000037", null, 4 },
                    { 38, 12.00m, 12.00m, new DateTime(2026, 7, 16, 22, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 16, 22, 44, 0, 0, DateTimeKind.Utc), 1, 39, 2, "ch_seed_000038", "pi_seed_000038", null, 2 },
                    { 39, 3.24m, 3.24m, new DateTime(2026, 7, 14, 23, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 14, 23, 44, 0, 0, DateTimeKind.Utc), 1, 40, 4, "ch_seed_000039", "pi_seed_000039", null, 6 },
                    { 40, 1.40m, 1.40m, new DateTime(2026, 7, 17, 12, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 17, 12, 2, 0, 0, DateTimeKind.Utc), 1, 41, 2, "ch_seed_000040", "pi_seed_000040", null, 4 },
                    { 41, 5.60m, 5.60m, new DateTime(2026, 7, 25, 23, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 25, 23, 25, 0, 0, DateTimeKind.Utc), 1, 42, 2, "ch_seed_000041", "pi_seed_000041", null, 4 },
                    { 42, 1.40m, 1.40m, new DateTime(2026, 7, 24, 5, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 24, 5, 4, 0, 0, DateTimeKind.Utc), 1, 43, 2, "ch_seed_000042", "pi_seed_000042", null, 11 },
                    { 43, 9.00m, 9.00m, new DateTime(2026, 7, 30, 8, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 30, 8, 25, 0, 0, DateTimeKind.Utc), 1, 44, 2, "ch_seed_000043", "pi_seed_000043", null, 7 },
                    { 44, 2.80m, 2.80m, new DateTime(2026, 7, 24, 8, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 24, 8, 31, 0, 0, DateTimeKind.Utc), 1, 45, 2, "ch_seed_000044", "pi_seed_000044", null, 8 },
                    { 45, 6.30m, 6.30m, new DateTime(2026, 7, 25, 8, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 25, 8, 3, 0, 0, DateTimeKind.Utc), 1, 46, 2, "ch_seed_000045", "pi_seed_000045", null, 4 },
                    { 46, 1.28m, 1.28m, new DateTime(2026, 7, 30, 3, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 30, 3, 54, 0, 0, DateTimeKind.Utc), 1, 47, 2, "ch_seed_000046", "pi_seed_000046", null, 9 },
                    { 47, 1.00m, 1.00m, new DateTime(2026, 7, 27, 7, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 27, 7, 38, 0, 0, DateTimeKind.Utc), 1, 48, 2, "ch_seed_000047", "pi_seed_000047", null, 5 },
                    { 48, 3.20m, 3.20m, new DateTime(2026, 8, 2, 3, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 2, 3, 15, 0, 0, DateTimeKind.Utc), 1, 49, 2, "ch_seed_000048", "pi_seed_000048", null, 10 },
                    { 49, 5.00m, 5.00m, new DateTime(2026, 7, 26, 14, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 26, 14, 2, 0, 0, DateTimeKind.Utc), 1, 50, 2, "ch_seed_000049", "pi_seed_000049", null, 2 },
                    { 50, 2.25m, 2.25m, new DateTime(2026, 7, 29, 10, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 29, 10, 29, 0, 0, DateTimeKind.Utc), 1, 51, 2, "ch_seed_000050", "pi_seed_000050", null, 2 },
                    { 51, 1.28m, 1.28m, new DateTime(2026, 7, 27, 19, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 27, 19, 27, 0, 0, DateTimeKind.Utc), 1, 52, 2, "ch_seed_000051", "pi_seed_000051", null, 6 },
                    { 52, 1.28m, 1.28m, new DateTime(2026, 7, 28, 22, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 28, 22, 39, 0, 0, DateTimeKind.Utc), 1, 53, 2, "ch_seed_000052", "pi_seed_000052", null, 3 },
                    { 53, 25.00m, 25.00m, new DateTime(2026, 8, 5, 23, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 5, 23, 37, 0, 0, DateTimeKind.Utc), 1, 54, 2, "ch_seed_000053", "pi_seed_000053", null, 3 },
                    { 54, 2.80m, 2.80m, new DateTime(2026, 8, 1, 5, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 1, 5, 13, 0, 0, DateTimeKind.Utc), 1, 55, 2, "ch_seed_000054", "pi_seed_000054", null, 11 },
                    { 55, 6.00m, 6.00m, new DateTime(2026, 7, 31, 8, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 31, 8, 43, 0, 0, DateTimeKind.Utc), 1, 56, 5, "ch_seed_000055", "pi_seed_000055", null, 2 },
                    { 56, 5.60m, 5.60m, new DateTime(2026, 8, 6, 2, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 6, 2, 9, 0, 0, DateTimeKind.Utc), 1, 57, 2, "ch_seed_000056", "pi_seed_000056", null, 10 },
                    { 57, 1.68m, 1.68m, new DateTime(2026, 8, 5, 5, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 5, 5, 57, 0, 0, DateTimeKind.Utc), 1, 58, 2, "ch_seed_000057", "pi_seed_000057", null, 9 },
                    { 58, 1.40m, 1.40m, new DateTime(2026, 7, 30, 12, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 7, 30, 12, 39, 0, 0, DateTimeKind.Utc), 1, 59, 2, "ch_seed_000058", "pi_seed_000058", null, 4 },
                    { 59, 1.40m, 1.40m, new DateTime(2026, 8, 5, 7, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 5, 7, 31, 0, 0, DateTimeKind.Utc), 1, 60, 2, "ch_seed_000059", "pi_seed_000059", null, 7 },
                    { 60, 6.00m, 6.00m, new DateTime(2026, 8, 4, 5, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 4, 5, 20, 0, 0, DateTimeKind.Utc), 1, 61, 2, "ch_seed_000060", "pi_seed_000060", null, 2 },
                    { 61, 1.60m, 1.60m, new DateTime(2026, 8, 8, 21, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 8, 21, 38, 0, 0, DateTimeKind.Utc), 1, 62, 2, "ch_seed_000061", "pi_seed_000061", null, 9 },
                    { 62, 5.44m, 5.44m, new DateTime(2026, 8, 2, 21, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 2, 21, 18, 0, 0, DateTimeKind.Utc), 1, 63, 2, "ch_seed_000062", "pi_seed_000062", null, 9 },
                    { 63, 25.00m, 25.00m, new DateTime(2026, 8, 6, 20, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 6, 20, 29, 0, 0, DateTimeKind.Utc), 1, 64, 2, "ch_seed_000063", "pi_seed_000063", null, 3 },
                    { 64, 1.40m, 1.40m, new DateTime(2026, 8, 11, 11, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 11, 11, 9, 0, 0, DateTimeKind.Utc), 1, 65, 2, "ch_seed_000064", "pi_seed_000064", null, 11 },
                    { 65, 4.00m, 4.00m, new DateTime(2026, 8, 5, 7, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 5, 7, 25, 0, 0, DateTimeKind.Utc), 1, 66, 2, "ch_seed_000065", "pi_seed_000065", null, 6 },
                    { 66, 4.20m, 4.20m, new DateTime(2026, 8, 5, 20, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 5, 20, 2, 0, 0, DateTimeKind.Utc), 1, 67, 2, "ch_seed_000066", "pi_seed_000066", null, 8 },
                    { 67, 2.56m, 2.56m, new DateTime(2026, 8, 13, 2, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 13, 2, 36, 0, 0, DateTimeKind.Utc), 1, 69, 2, "ch_seed_000067", "pi_seed_000067", null, 3 },
                    { 68, 6.00m, null, new DateTime(2026, 8, 11, 8, 25, 0, 0, DateTimeKind.Utc), "bam", "Kartica je odbijena (card_declined).", null, 1, 70, 3, null, "pi_seed_000068", null, 5 },
                    { 69, 4.60m, 4.60m, new DateTime(2026, 8, 14, 23, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 14, 23, 50, 0, 0, DateTimeKind.Utc), 1, 71, 2, "ch_seed_000069", "pi_seed_000069", null, 5 },
                    { 70, 3.00m, 3.00m, new DateTime(2026, 8, 14, 4, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 14, 4, 44, 0, 0, DateTimeKind.Utc), 1, 72, 2, "ch_seed_000070", "pi_seed_000070", null, 6 },
                    { 71, 2.00m, 2.00m, new DateTime(2026, 8, 15, 8, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 15, 8, 21, 0, 0, DateTimeKind.Utc), 1, 73, 2, "ch_seed_000071", "pi_seed_000071", null, 5 },
                    { 72, 4.00m, 4.00m, new DateTime(2026, 8, 20, 4, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 20, 4, 21, 0, 0, DateTimeKind.Utc), 1, 74, 5, "ch_seed_000072", "pi_seed_000072", null, 6 },
                    { 73, 2.10m, 2.10m, new DateTime(2026, 8, 21, 1, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 21, 1, 5, 0, 0, DateTimeKind.Utc), 1, 75, 5, "ch_seed_000073", "pi_seed_000073", null, 6 },
                    { 74, 2.52m, 2.52m, new DateTime(2026, 8, 19, 9, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 19, 9, 29, 0, 0, DateTimeKind.Utc), 1, 76, 2, "ch_seed_000074", "pi_seed_000074", null, 8 },
                    { 75, 8.00m, null, new DateTime(2026, 8, 21, 1, 37, 0, 0, DateTimeKind.Utc), "bam", "Kartica je odbijena (card_declined).", null, 1, 77, 3, null, "pi_seed_000075", null, 12 },
                    { 76, 22.20m, 22.20m, new DateTime(2026, 8, 25, 22, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 25, 22, 49, 0, 0, DateTimeKind.Utc), 1, 78, 2, "ch_seed_000076", "pi_seed_000076", null, 2 },
                    { 77, 13.20m, 13.20m, new DateTime(2026, 8, 21, 22, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 21, 22, 17, 0, 0, DateTimeKind.Utc), 1, 79, 2, "ch_seed_000077", "pi_seed_000077", null, 7 },
                    { 78, 1.60m, 1.60m, new DateTime(2026, 8, 23, 12, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 23, 12, 37, 0, 0, DateTimeKind.Utc), 1, 80, 2, "ch_seed_000078", "pi_seed_000078", null, 10 },
                    { 79, 3.84m, 3.84m, new DateTime(2026, 8, 18, 23, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 18, 23, 21, 0, 0, DateTimeKind.Utc), 1, 81, 2, "ch_seed_000079", "pi_seed_000079", null, 9 },
                    { 80, 25.00m, 25.00m, new DateTime(2026, 8, 19, 21, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 19, 21, 7, 0, 0, DateTimeKind.Utc), 1, 82, 2, "ch_seed_000080", "pi_seed_000080", null, 3 },
                    { 81, 1.80m, 1.80m, new DateTime(2026, 8, 26, 3, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 26, 3, 50, 0, 0, DateTimeKind.Utc), 1, 83, 2, "ch_seed_000081", "pi_seed_000081", null, 5 },
                    { 82, 3.80m, 3.80m, new DateTime(2026, 8, 28, 23, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 28, 23, 16, 0, 0, DateTimeKind.Utc), 1, 84, 2, "ch_seed_000082", "pi_seed_000082", null, 4 },
                    { 83, 15.20m, 15.20m, new DateTime(2026, 8, 30, 0, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 30, 0, 41, 0, 0, DateTimeKind.Utc), 1, 85, 2, "ch_seed_000083", "pi_seed_000083", null, 3 },
                    { 84, 10.00m, 10.00m, new DateTime(2026, 8, 30, 4, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 8, 30, 4, 40, 0, 0, DateTimeKind.Utc), 1, 86, 2, "ch_seed_000084", "pi_seed_000084", null, 5 },
                    { 85, 6.30m, 6.30m, new DateTime(2026, 9, 8, 13, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 8, 13, 3, 0, 0, DateTimeKind.Utc), 1, 88, 2, "ch_seed_000085", "pi_seed_000085", null, 5 },
                    { 86, 9.60m, 9.60m, new DateTime(2026, 9, 4, 3, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 4, 3, 36, 0, 0, DateTimeKind.Utc), 1, 89, 2, "ch_seed_000086", "pi_seed_000086", null, 3 },
                    { 87, 1.40m, 1.40m, new DateTime(2026, 9, 4, 3, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 4, 3, 38, 0, 0, DateTimeKind.Utc), 1, 90, 2, "ch_seed_000087", "pi_seed_000087", null, 2 },
                    { 88, 6.80m, 6.80m, new DateTime(2026, 9, 5, 1, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 5, 1, 39, 0, 0, DateTimeKind.Utc), 1, 91, 2, "ch_seed_000088", "pi_seed_000088", null, 12 },
                    { 89, 2.10m, 2.10m, new DateTime(2026, 9, 8, 5, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 8, 5, 52, 0, 0, DateTimeKind.Utc), 1, 92, 4, "ch_seed_000089", "pi_seed_000089", null, 5 },
                    { 90, 1.00m, 1.00m, new DateTime(2026, 9, 10, 8, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 10, 8, 30, 0, 0, DateTimeKind.Utc), 1, 93, 2, "ch_seed_000090", "pi_seed_000090", null, 6 },
                    { 91, 6.00m, 6.00m, new DateTime(2026, 9, 14, 13, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 14, 13, 56, 0, 0, DateTimeKind.Utc), 1, 94, 2, "ch_seed_000091", "pi_seed_000091", null, 7 },
                    { 92, 2.10m, 2.10m, new DateTime(2026, 9, 17, 9, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 17, 9, 20, 0, 0, DateTimeKind.Utc), 1, 95, 2, "ch_seed_000092", "pi_seed_000092", null, 7 },
                    { 93, 1.28m, 1.28m, new DateTime(2026, 9, 17, 23, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 17, 23, 1, 0, 0, DateTimeKind.Utc), 1, 96, 2, "ch_seed_000093", "pi_seed_000093", null, 2 },
                    { 94, 3.00m, 3.00m, new DateTime(2026, 9, 17, 0, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 17, 0, 49, 0, 0, DateTimeKind.Utc), 1, 97, 2, "ch_seed_000094", "pi_seed_000094", null, 12 },
                    { 95, 2.80m, 2.80m, new DateTime(2026, 9, 14, 3, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 14, 3, 21, 0, 0, DateTimeKind.Utc), 1, 98, 2, "ch_seed_000095", "pi_seed_000095", null, 11 },
                    { 96, 1.28m, 1.28m, new DateTime(2026, 9, 17, 21, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 17, 21, 4, 0, 0, DateTimeKind.Utc), 1, 99, 2, "ch_seed_000096", "pi_seed_000096", null, 9 },
                    { 97, 2.00m, 2.00m, new DateTime(2026, 9, 14, 6, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 14, 6, 49, 0, 0, DateTimeKind.Utc), 1, 100, 2, "ch_seed_000097", "pi_seed_000097", null, 2 },
                    { 98, 4.20m, 4.20m, new DateTime(2026, 9, 16, 6, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 16, 6, 56, 0, 0, DateTimeKind.Utc), 1, 101, 4, "ch_seed_000098", "pi_seed_000098", null, 11 },
                    { 99, 9.60m, 9.60m, new DateTime(2026, 9, 22, 3, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 22, 3, 16, 0, 0, DateTimeKind.Utc), 1, 102, 2, "ch_seed_000099", "pi_seed_000099", null, 2 },
                    { 100, 2.80m, 2.80m, new DateTime(2026, 9, 23, 1, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 23, 1, 31, 0, 0, DateTimeKind.Utc), 1, 103, 2, "ch_seed_000100", "pi_seed_000100", null, 12 },
                    { 101, 2.00m, 2.00m, new DateTime(2026, 9, 27, 4, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 27, 4, 43, 0, 0, DateTimeKind.Utc), 1, 104, 2, "ch_seed_000101", "pi_seed_000101", null, 4 },
                    { 102, 24.00m, 24.00m, new DateTime(2026, 9, 24, 6, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 24, 6, 36, 0, 0, DateTimeKind.Utc), 1, 105, 2, "ch_seed_000102", "pi_seed_000102", null, 7 },
                    { 103, 4.80m, 4.80m, new DateTime(2026, 9, 24, 4, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 24, 4, 39, 0, 0, DateTimeKind.Utc), 1, 106, 2, "ch_seed_000103", "pi_seed_000103", null, 10 },
                    { 104, 1.80m, 1.80m, new DateTime(2026, 9, 28, 23, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 28, 23, 40, 0, 0, DateTimeKind.Utc), 1, 107, 2, "ch_seed_000104", "pi_seed_000104", null, 2 },
                    { 105, 2.80m, 2.80m, new DateTime(2026, 9, 26, 5, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 26, 5, 57, 0, 0, DateTimeKind.Utc), 1, 109, 2, "ch_seed_000105", "pi_seed_000105", null, 7 },
                    { 106, 5.60m, 5.60m, new DateTime(2026, 10, 1, 20, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 1, 20, 18, 0, 0, DateTimeKind.Utc), 1, 110, 2, "ch_seed_000106", "pi_seed_000106", null, 10 },
                    { 107, 11.20m, 11.20m, new DateTime(2026, 9, 30, 1, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 9, 30, 1, 8, 0, 0, DateTimeKind.Utc), 1, 111, 5, "ch_seed_000107", "pi_seed_000107", null, 11 },
                    { 108, 1.60m, 1.60m, new DateTime(2026, 10, 5, 0, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 5, 0, 19, 0, 0, DateTimeKind.Utc), 1, 112, 2, "ch_seed_000108", "pi_seed_000108", null, 10 },
                    { 109, 6.00m, 6.00m, new DateTime(2026, 10, 3, 2, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 3, 2, 54, 0, 0, DateTimeKind.Utc), 1, 113, 2, "ch_seed_000109", "pi_seed_000109", null, 6 },
                    { 110, 4.40m, 4.40m, new DateTime(2026, 10, 3, 18, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 3, 18, 37, 0, 0, DateTimeKind.Utc), 1, 114, 2, "ch_seed_000110", "pi_seed_000110", null, 3 },
                    { 111, 4.20m, 4.20m, new DateTime(2026, 10, 6, 3, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 6, 3, 55, 0, 0, DateTimeKind.Utc), 1, 115, 2, "ch_seed_000111", "pi_seed_000111", null, 5 },
                    { 112, 6.00m, 6.00m, new DateTime(2026, 10, 11, 23, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 11, 23, 39, 0, 0, DateTimeKind.Utc), 1, 116, 2, "ch_seed_000112", "pi_seed_000112", null, 8 },
                    { 113, 3.20m, 3.20m, new DateTime(2026, 10, 4, 3, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 4, 3, 42, 0, 0, DateTimeKind.Utc), 1, 117, 2, "ch_seed_000113", "pi_seed_000113", null, 9 },
                    { 114, 2.52m, 2.52m, new DateTime(2026, 10, 16, 0, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 16, 0, 2, 0, 0, DateTimeKind.Utc), 1, 118, 2, "ch_seed_000114", "pi_seed_000114", null, 11 },
                    { 115, 5.50m, 5.50m, new DateTime(2026, 10, 16, 21, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 16, 21, 7, 0, 0, DateTimeKind.Utc), 1, 119, 2, "ch_seed_000115", "pi_seed_000115", null, 6 },
                    { 116, 7.00m, 7.00m, new DateTime(2026, 10, 11, 2, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 11, 2, 42, 0, 0, DateTimeKind.Utc), 1, 120, 2, "ch_seed_000116", "pi_seed_000116", null, 2 },
                    { 117, 6.30m, 6.30m, new DateTime(2026, 10, 13, 3, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 13, 3, 6, 0, 0, DateTimeKind.Utc), 1, 121, 2, "ch_seed_000117", "pi_seed_000117", null, 5 },
                    { 118, 2.80m, 2.80m, new DateTime(2026, 10, 18, 2, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 18, 2, 29, 0, 0, DateTimeKind.Utc), 1, 122, 2, "ch_seed_000118", "pi_seed_000118", null, 11 },
                    { 119, 1.60m, 1.60m, new DateTime(2026, 10, 20, 4, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 20, 4, 4, 0, 0, DateTimeKind.Utc), 1, 123, 2, "ch_seed_000119", "pi_seed_000119", null, 9 },
                    { 120, 5.40m, 5.40m, new DateTime(2026, 10, 14, 4, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 14, 4, 39, 0, 0, DateTimeKind.Utc), 1, 124, 2, "ch_seed_000120", "pi_seed_000120", null, 7 },
                    { 121, 1.80m, 1.80m, new DateTime(2026, 10, 15, 6, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 15, 6, 49, 0, 0, DateTimeKind.Utc), 1, 125, 2, "ch_seed_000121", "pi_seed_000121", null, 8 },
                    { 122, 8.00m, 8.00m, new DateTime(2026, 10, 22, 23, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 22, 23, 25, 0, 0, DateTimeKind.Utc), 1, 127, 4, "ch_seed_000122", "pi_seed_000122", null, 2 },
                    { 123, 9.60m, 9.60m, new DateTime(2026, 10, 31, 21, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 31, 21, 43, 0, 0, DateTimeKind.Utc), 1, 129, 2, "ch_seed_000123", "pi_seed_000123", null, 12 },
                    { 124, 25.00m, 25.00m, new DateTime(2026, 10, 25, 9, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 25, 9, 42, 0, 0, DateTimeKind.Utc), 1, 130, 2, "ch_seed_000124", "pi_seed_000124", null, 2 },
                    { 125, 8.00m, 8.00m, new DateTime(2026, 10, 26, 3, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 26, 3, 16, 0, 0, DateTimeKind.Utc), 1, 132, 2, "ch_seed_000125", "pi_seed_000125", null, 11 },
                    { 126, 5.60m, 5.60m, new DateTime(2026, 10, 30, 0, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 30, 0, 54, 0, 0, DateTimeKind.Utc), 1, 133, 4, "ch_seed_000126", "pi_seed_000126", null, 2 },
                    { 127, 1.60m, 1.60m, new DateTime(2026, 11, 1, 4, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 1, 4, 37, 0, 0, DateTimeKind.Utc), 1, 134, 2, "ch_seed_000127", "pi_seed_000127", null, 10 },
                    { 128, 1.40m, 1.40m, new DateTime(2026, 11, 7, 2, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 7, 2, 13, 0, 0, DateTimeKind.Utc), 1, 135, 2, "ch_seed_000128", "pi_seed_000128", null, 8 },
                    { 129, 5.88m, 5.88m, new DateTime(2026, 10, 30, 7, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 10, 30, 7, 39, 0, 0, DateTimeKind.Utc), 1, 136, 2, "ch_seed_000129", "pi_seed_000129", null, 5 },
                    { 130, 3.24m, 3.24m, new DateTime(2026, 11, 10, 6, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 10, 6, 2, 0, 0, DateTimeKind.Utc), 1, 137, 2, "ch_seed_000130", "pi_seed_000130", null, 12 },
                    { 131, 3.20m, 3.20m, new DateTime(2026, 11, 22, 23, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 22, 23, 24, 0, 0, DateTimeKind.Utc), 1, 138, 4, "ch_seed_000131", "pi_seed_000131", null, 3 },
                    { 132, 8.00m, 8.00m, new DateTime(2026, 11, 25, 8, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 25, 8, 50, 0, 0, DateTimeKind.Utc), 1, 139, 2, "ch_seed_000132", "pi_seed_000132", null, 4 },
                    { 133, 4.00m, 4.00m, new DateTime(2026, 11, 19, 10, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 19, 10, 55, 0, 0, DateTimeKind.Utc), 1, 140, 2, "ch_seed_000133", "pi_seed_000133", null, 3 },
                    { 134, 25.00m, 25.00m, new DateTime(2026, 11, 26, 5, 49, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 26, 5, 54, 0, 0, DateTimeKind.Utc), 1, 141, 5, "ch_seed_000134", "pi_seed_000134", null, 12 },
                    { 135, 2.00m, 2.00m, new DateTime(2026, 11, 22, 4, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 22, 4, 26, 0, 0, DateTimeKind.Utc), 1, 142, 2, "ch_seed_000135", "pi_seed_000135", null, 5 },
                    { 136, 4.20m, 4.20m, new DateTime(2026, 11, 27, 10, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 27, 10, 17, 0, 0, DateTimeKind.Utc), 1, 143, 2, "ch_seed_000136", "pi_seed_000136", null, 4 },
                    { 137, 4.32m, 4.32m, new DateTime(2026, 11, 26, 5, 24, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 26, 5, 26, 0, 0, DateTimeKind.Utc), 1, 144, 2, "ch_seed_000137", "pi_seed_000137", null, 2 },
                    { 138, 1.92m, 1.92m, new DateTime(2026, 11, 26, 11, 13, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 26, 11, 19, 0, 0, DateTimeKind.Utc), 1, 145, 2, "ch_seed_000138", "pi_seed_000138", null, 9 },
                    { 139, 2.52m, 2.52m, new DateTime(2026, 11, 30, 6, 1, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 30, 6, 6, 0, 0, DateTimeKind.Utc), 1, 146, 2, "ch_seed_000139", "pi_seed_000139", null, 11 },
                    { 140, 4.50m, 4.50m, new DateTime(2026, 11, 25, 10, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 11, 25, 10, 41, 0, 0, DateTimeKind.Utc), 1, 147, 2, "ch_seed_000140", "pi_seed_000140", null, 2 },
                    { 141, 5.60m, 5.60m, new DateTime(2026, 12, 4, 2, 36, 0, 0, DateTimeKind.Utc), "bam", null, new DateTime(2026, 12, 4, 2, 39, 0, 0, DateTimeKind.Utc), 1, 148, 2, "ch_seed_000141", "pi_seed_000141", null, 2 }
                });

            migrationBuilder.InsertData(
                table: "ReservationAuditLogs",
                columns: new[] { "Id", "ChangedAt", "ChangedByUserId", "FromStatusId", "Reason", "ReservationId", "ToStatusId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 25, 1, 35, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 1, 1 },
                    { 2, new DateTime(2026, 5, 25, 1, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 1, 2 },
                    { 3, new DateTime(2026, 5, 25, 8, 35, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 2, 1 },
                    { 4, new DateTime(2026, 5, 25, 8, 43, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 2, 2 },
                    { 5, new DateTime(2026, 5, 27, 14, 48, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 3, 1 },
                    { 6, new DateTime(2026, 5, 27, 14, 53, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 3, 2 },
                    { 7, new DateTime(2026, 5, 31, 0, 12, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 6, 1 },
                    { 8, new DateTime(2026, 5, 31, 0, 17, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 6, 2 },
                    { 9, new DateTime(2026, 6, 1, 1, 12, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 5, 1 },
                    { 10, new DateTime(2026, 6, 1, 1, 21, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 5, 2 },
                    { 11, new DateTime(2026, 6, 2, 16, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 1, 3 },
                    { 12, new DateTime(2026, 6, 3, 0, 23, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 11, 1 },
                    { 13, new DateTime(2026, 6, 3, 0, 32, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 11, 2 },
                    { 14, new DateTime(2026, 6, 3, 0, 35, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 9, 1 },
                    { 15, new DateTime(2026, 6, 3, 0, 36, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 9, 2 },
                    { 16, new DateTime(2026, 6, 3, 3, 35, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 4, 1 },
                    { 17, new DateTime(2026, 6, 3, 3, 41, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 4, 2 },
                    { 18, new DateTime(2026, 6, 3, 4, 35, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 8, 1 },
                    { 19, new DateTime(2026, 6, 3, 4, 37, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 8, 2 },
                    { 20, new DateTime(2026, 6, 3, 19, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 3, 3 },
                    { 21, new DateTime(2026, 6, 3, 22, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 2, 3 },
                    { 22, new DateTime(2026, 6, 4, 4, 0, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 7, 1 },
                    { 23, new DateTime(2026, 6, 4, 4, 5, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 7, 2 },
                    { 24, new DateTime(2026, 6, 4, 5, 0, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 14, 1 },
                    { 25, new DateTime(2026, 6, 4, 5, 15, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 14, 4 },
                    { 26, new DateTime(2026, 6, 4, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 5, 3 },
                    { 27, new DateTime(2026, 6, 4, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 4, 3 },
                    { 28, new DateTime(2026, 6, 5, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 6, 3 },
                    { 29, new DateTime(2026, 6, 7, 4, 0, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 10, 1 },
                    { 30, new DateTime(2026, 6, 7, 4, 8, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 10, 2 },
                    { 31, new DateTime(2026, 6, 7, 4, 35, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 15, 1 },
                    { 32, new DateTime(2026, 6, 7, 4, 38, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 15, 2 },
                    { 33, new DateTime(2026, 6, 7, 16, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 7, 3 },
                    { 34, new DateTime(2026, 6, 7, 22, 0, 0, 0, DateTimeKind.Utc), 4, 2, "Korisnik otkazao rezervaciju, povrat 100%", 10, 4 },
                    { 35, new DateTime(2026, 6, 8, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 8, 3 },
                    { 36, new DateTime(2026, 6, 9, 3, 0, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 12, 1 },
                    { 37, new DateTime(2026, 6, 9, 3, 15, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 12, 4 },
                    { 38, new DateTime(2026, 6, 9, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 9, 3 },
                    { 39, new DateTime(2026, 6, 11, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 11, 3 },
                    { 40, new DateTime(2026, 6, 12, 3, 35, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 13, 1 },
                    { 41, new DateTime(2026, 6, 12, 3, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 13, 2 },
                    { 42, new DateTime(2026, 6, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 13, 3 },
                    { 43, new DateTime(2026, 6, 15, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 15, 3 },
                    { 44, new DateTime(2026, 6, 16, 9, 0, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 17, 1 },
                    { 45, new DateTime(2026, 6, 16, 9, 8, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 17, 2 },
                    { 46, new DateTime(2026, 6, 17, 11, 0, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 18, 1 },
                    { 47, new DateTime(2026, 6, 17, 11, 4, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 18, 2 },
                    { 48, new DateTime(2026, 6, 18, 19, 23, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 20, 1 },
                    { 49, new DateTime(2026, 6, 18, 19, 24, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 20, 2 },
                    { 50, new DateTime(2026, 6, 21, 6, 12, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 16, 1 },
                    { 51, new DateTime(2026, 6, 21, 6, 13, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 16, 2 },
                    { 52, new DateTime(2026, 6, 22, 7, 0, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 24, 1 },
                    { 53, new DateTime(2026, 6, 22, 7, 9, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 24, 2 },
                    { 54, new DateTime(2026, 6, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 16, 3 },
                    { 55, new DateTime(2026, 6, 22, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 17, 3 },
                    { 56, new DateTime(2026, 6, 24, 2, 35, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 21, 1 },
                    { 57, new DateTime(2026, 6, 24, 2, 37, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 21, 2 },
                    { 58, new DateTime(2026, 6, 25, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 18, 3 },
                    { 59, new DateTime(2026, 6, 26, 7, 12, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 19, 1 },
                    { 60, new DateTime(2026, 6, 26, 7, 20, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 19, 2 },
                    { 61, new DateTime(2026, 6, 26, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 19, 3 },
                    { 62, new DateTime(2026, 6, 27, 6, 35, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 23, 1 },
                    { 63, new DateTime(2026, 6, 27, 6, 41, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 23, 2 },
                    { 64, new DateTime(2026, 6, 28, 8, 23, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 25, 1 },
                    { 65, new DateTime(2026, 6, 28, 8, 24, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 25, 2 },
                    { 66, new DateTime(2026, 6, 28, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 20, 3 },
                    { 67, new DateTime(2026, 6, 29, 0, 23, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 30, 1 },
                    { 68, new DateTime(2026, 6, 29, 0, 26, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 30, 2 },
                    { 69, new DateTime(2026, 6, 29, 12, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 21, 3 },
                    { 70, new DateTime(2026, 6, 30, 4, 35, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 27, 1 },
                    { 71, new DateTime(2026, 6, 30, 4, 38, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 27, 2 },
                    { 72, new DateTime(2026, 6, 30, 6, 23, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 22, 1 },
                    { 73, new DateTime(2026, 6, 30, 6, 31, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 22, 2 },
                    { 74, new DateTime(2026, 6, 30, 12, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 22, 3 },
                    { 75, new DateTime(2026, 7, 1, 9, 12, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 29, 1 },
                    { 76, new DateTime(2026, 7, 1, 9, 17, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 29, 2 },
                    { 77, new DateTime(2026, 7, 1, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 24, 3 },
                    { 78, new DateTime(2026, 7, 1, 15, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 23, 3 },
                    { 79, new DateTime(2026, 7, 2, 2, 23, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 28, 1 },
                    { 80, new DateTime(2026, 7, 2, 2, 29, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 28, 2 },
                    { 81, new DateTime(2026, 7, 4, 4, 12, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 26, 1 },
                    { 82, new DateTime(2026, 7, 4, 4, 19, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 26, 2 },
                    { 83, new DateTime(2026, 7, 4, 18, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 25, 3 },
                    { 84, new DateTime(2026, 7, 5, 4, 48, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 31, 1 },
                    { 85, new DateTime(2026, 7, 5, 4, 52, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 31, 2 },
                    { 86, new DateTime(2026, 7, 5, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 26, 3 },
                    { 87, new DateTime(2026, 7, 5, 14, 0, 0, 0, DateTimeKind.Utc), 2, 2, "Korisnik otkazao rezervaciju, povrat 100%", 29, 4 },
                    { 88, new DateTime(2026, 7, 5, 19, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 27, 3 },
                    { 89, new DateTime(2026, 7, 6, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 28, 3 },
                    { 90, new DateTime(2026, 7, 7, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 30, 3 },
                    { 91, new DateTime(2026, 7, 8, 6, 23, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 32, 1 },
                    { 92, new DateTime(2026, 7, 8, 6, 30, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 32, 2 },
                    { 93, new DateTime(2026, 7, 8, 10, 23, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 36, 1 },
                    { 94, new DateTime(2026, 7, 8, 10, 32, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 36, 2 },
                    { 95, new DateTime(2026, 7, 9, 6, 12, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 34, 1 },
                    { 96, new DateTime(2026, 7, 9, 6, 15, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 34, 2 },
                    { 97, new DateTime(2026, 7, 10, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 31, 3 },
                    { 98, new DateTime(2026, 7, 11, 19, 0, 0, 0, DateTimeKind.Utc), 7, 2, "Korisnik otkazao rezervaciju, povrat 50%", 32, 4 },
                    { 99, new DateTime(2026, 7, 13, 3, 35, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 33, 1 },
                    { 100, new DateTime(2026, 7, 13, 3, 43, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 33, 2 },
                    { 101, new DateTime(2026, 7, 13, 19, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 33, 3 },
                    { 102, new DateTime(2026, 7, 14, 10, 0, 0, 0, DateTimeKind.Utc), 4, 2, "Korisnik otkazao rezervaciju, povrat 50%", 34, 4 },
                    { 103, new DateTime(2026, 7, 14, 23, 35, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 40, 1 },
                    { 104, new DateTime(2026, 7, 14, 23, 44, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 40, 2 },
                    { 105, new DateTime(2026, 7, 15, 0, 12, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 37, 1 },
                    { 106, new DateTime(2026, 7, 15, 0, 20, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 37, 2 },
                    { 107, new DateTime(2026, 7, 15, 3, 0, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 35, 1 },
                    { 108, new DateTime(2026, 7, 15, 3, 8, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 35, 2 },
                    { 109, new DateTime(2026, 7, 16, 22, 35, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 39, 1 },
                    { 110, new DateTime(2026, 7, 16, 22, 44, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 39, 2 },
                    { 111, new DateTime(2026, 7, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 35, 3 },
                    { 112, new DateTime(2026, 7, 17, 12, 0, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 41, 1 },
                    { 113, new DateTime(2026, 7, 17, 12, 2, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 41, 2 },
                    { 114, new DateTime(2026, 7, 17, 19, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 36, 3 },
                    { 115, new DateTime(2026, 7, 18, 8, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 37, 3 },
                    { 116, new DateTime(2026, 7, 18, 8, 48, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 38, 1 },
                    { 117, new DateTime(2026, 7, 18, 8, 51, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 38, 2 },
                    { 118, new DateTime(2026, 7, 19, 18, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 38, 3 },
                    { 119, new DateTime(2026, 7, 20, 16, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 39, 3 },
                    { 120, new DateTime(2026, 7, 21, 4, 0, 0, 0, DateTimeKind.Utc), 6, 2, "Korisnik otkazao rezervaciju, povrat 100%", 40, 4 },
                    { 121, new DateTime(2026, 7, 24, 5, 0, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 43, 1 },
                    { 122, new DateTime(2026, 7, 24, 5, 4, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 43, 2 },
                    { 123, new DateTime(2026, 7, 24, 8, 23, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 45, 1 },
                    { 124, new DateTime(2026, 7, 24, 8, 31, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 45, 2 },
                    { 125, new DateTime(2026, 7, 25, 8, 0, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 46, 1 },
                    { 126, new DateTime(2026, 7, 25, 8, 3, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 46, 2 },
                    { 127, new DateTime(2026, 7, 25, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 41, 3 },
                    { 128, new DateTime(2026, 7, 25, 23, 23, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 42, 1 },
                    { 129, new DateTime(2026, 7, 25, 23, 25, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 42, 2 },
                    { 130, new DateTime(2026, 7, 26, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 42, 3 },
                    { 131, new DateTime(2026, 7, 26, 14, 0, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 50, 1 },
                    { 132, new DateTime(2026, 7, 26, 14, 2, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 50, 2 },
                    { 133, new DateTime(2026, 7, 27, 7, 35, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 48, 1 },
                    { 134, new DateTime(2026, 7, 27, 7, 38, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 48, 2 },
                    { 135, new DateTime(2026, 7, 27, 19, 23, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 52, 1 },
                    { 136, new DateTime(2026, 7, 27, 19, 27, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 52, 2 },
                    { 137, new DateTime(2026, 7, 28, 22, 35, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 53, 1 },
                    { 138, new DateTime(2026, 7, 28, 22, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 53, 2 },
                    { 139, new DateTime(2026, 7, 29, 10, 23, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 51, 1 },
                    { 140, new DateTime(2026, 7, 29, 10, 29, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 51, 2 },
                    { 141, new DateTime(2026, 7, 30, 3, 48, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 47, 1 },
                    { 142, new DateTime(2026, 7, 30, 3, 54, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 47, 2 },
                    { 143, new DateTime(2026, 7, 30, 8, 23, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 44, 1 },
                    { 144, new DateTime(2026, 7, 30, 8, 25, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 44, 2 },
                    { 145, new DateTime(2026, 7, 30, 12, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 43, 3 },
                    { 146, new DateTime(2026, 7, 30, 12, 35, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 59, 1 },
                    { 147, new DateTime(2026, 7, 30, 12, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 59, 2 },
                    { 148, new DateTime(2026, 7, 30, 18, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 44, 3 },
                    { 149, new DateTime(2026, 7, 31, 8, 35, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 56, 1 },
                    { 150, new DateTime(2026, 7, 31, 8, 43, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 56, 2 },
                    { 151, new DateTime(2026, 8, 1, 5, 12, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 55, 1 },
                    { 152, new DateTime(2026, 8, 1, 5, 13, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 55, 2 },
                    { 153, new DateTime(2026, 8, 1, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 45, 3 },
                    { 154, new DateTime(2026, 8, 2, 3, 12, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 49, 1 },
                    { 155, new DateTime(2026, 8, 2, 3, 15, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 49, 2 },
                    { 156, new DateTime(2026, 8, 2, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 46, 3 },
                    { 157, new DateTime(2026, 8, 2, 21, 12, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 63, 1 },
                    { 158, new DateTime(2026, 8, 2, 21, 18, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 63, 2 },
                    { 159, new DateTime(2026, 8, 3, 8, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 47, 3 },
                    { 160, new DateTime(2026, 8, 3, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 48, 3 },
                    { 161, new DateTime(2026, 8, 3, 16, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 49, 3 },
                    { 162, new DateTime(2026, 8, 3, 19, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 50, 3 },
                    { 163, new DateTime(2026, 8, 4, 5, 12, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 61, 1 },
                    { 164, new DateTime(2026, 8, 4, 5, 20, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 61, 2 },
                    { 165, new DateTime(2026, 8, 4, 21, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 51, 3 },
                    { 166, new DateTime(2026, 8, 5, 5, 48, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 58, 1 },
                    { 167, new DateTime(2026, 8, 5, 5, 57, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 58, 2 },
                    { 168, new DateTime(2026, 8, 5, 7, 23, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 60, 1 },
                    { 169, new DateTime(2026, 8, 5, 7, 23, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 66, 1 },
                    { 170, new DateTime(2026, 8, 5, 7, 25, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 66, 2 },
                    { 171, new DateTime(2026, 8, 5, 7, 31, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 60, 2 },
                    { 172, new DateTime(2026, 8, 5, 8, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 52, 3 },
                    { 173, new DateTime(2026, 8, 5, 20, 0, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 67, 1 },
                    { 174, new DateTime(2026, 8, 5, 20, 2, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 67, 2 },
                    { 175, new DateTime(2026, 8, 5, 23, 35, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 54, 1 },
                    { 176, new DateTime(2026, 8, 5, 23, 37, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 54, 2 },
                    { 177, new DateTime(2026, 8, 6, 2, 0, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 57, 1 },
                    { 178, new DateTime(2026, 8, 6, 2, 9, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 57, 2 },
                    { 179, new DateTime(2026, 8, 6, 7, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 53, 3 },
                    { 180, new DateTime(2026, 8, 6, 20, 23, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 64, 1 },
                    { 181, new DateTime(2026, 8, 6, 20, 29, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 64, 2 },
                    { 182, new DateTime(2026, 8, 7, 6, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 54, 3 },
                    { 183, new DateTime(2026, 8, 7, 6, 0, 0, 0, DateTimeKind.Utc), 2, 2, "Korisnik otkazao rezervaciju, povrat 50%", 56, 4 },
                    { 184, new DateTime(2026, 8, 7, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 55, 3 },
                    { 185, new DateTime(2026, 8, 8, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 58, 3 },
                    { 186, new DateTime(2026, 8, 8, 15, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 57, 3 },
                    { 187, new DateTime(2026, 8, 8, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 59, 3 },
                    { 188, new DateTime(2026, 8, 8, 21, 35, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 62, 1 },
                    { 189, new DateTime(2026, 8, 8, 21, 38, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 62, 2 },
                    { 190, new DateTime(2026, 8, 9, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 60, 3 },
                    { 191, new DateTime(2026, 8, 10, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 61, 3 },
                    { 192, new DateTime(2026, 8, 11, 8, 23, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 70, 1 },
                    { 193, new DateTime(2026, 8, 11, 8, 38, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 70, 4 },
                    { 194, new DateTime(2026, 8, 11, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 62, 3 },
                    { 195, new DateTime(2026, 8, 11, 11, 0, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 65, 1 },
                    { 196, new DateTime(2026, 8, 11, 11, 9, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 65, 2 },
                    { 197, new DateTime(2026, 8, 12, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 63, 3 },
                    { 198, new DateTime(2026, 8, 13, 2, 35, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 69, 1 },
                    { 199, new DateTime(2026, 8, 13, 2, 36, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 69, 2 },
                    { 200, new DateTime(2026, 8, 13, 15, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 65, 3 },
                    { 201, new DateTime(2026, 8, 14, 1, 12, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 68, 1 },
                    { 202, new DateTime(2026, 8, 14, 1, 27, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 68, 4 },
                    { 203, new DateTime(2026, 8, 14, 4, 35, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 72, 1 },
                    { 204, new DateTime(2026, 8, 14, 4, 44, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 72, 2 },
                    { 205, new DateTime(2026, 8, 14, 7, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 64, 3 },
                    { 206, new DateTime(2026, 8, 14, 20, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 66, 3 },
                    { 207, new DateTime(2026, 8, 14, 23, 48, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 71, 1 },
                    { 208, new DateTime(2026, 8, 14, 23, 50, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 71, 2 },
                    { 209, new DateTime(2026, 8, 15, 8, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 67, 3 },
                    { 210, new DateTime(2026, 8, 15, 8, 12, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 73, 1 },
                    { 211, new DateTime(2026, 8, 15, 8, 21, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 73, 2 },
                    { 212, new DateTime(2026, 8, 17, 8, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 69, 3 },
                    { 213, new DateTime(2026, 8, 18, 23, 12, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 81, 1 },
                    { 214, new DateTime(2026, 8, 18, 23, 21, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 81, 2 },
                    { 215, new DateTime(2026, 8, 19, 9, 23, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 76, 1 },
                    { 216, new DateTime(2026, 8, 19, 9, 29, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 76, 2 },
                    { 217, new DateTime(2026, 8, 19, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 71, 3 },
                    { 218, new DateTime(2026, 8, 19, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 72, 3 },
                    { 219, new DateTime(2026, 8, 19, 21, 0, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 82, 1 },
                    { 220, new DateTime(2026, 8, 19, 21, 7, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 82, 2 },
                    { 221, new DateTime(2026, 8, 20, 4, 12, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 74, 1 },
                    { 222, new DateTime(2026, 8, 20, 4, 21, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 74, 2 },
                    { 223, new DateTime(2026, 8, 20, 21, 0, 0, 0, DateTimeKind.Utc), 6, 2, "Korisnik otkazao rezervaciju, povrat 50%", 74, 4 },
                    { 224, new DateTime(2026, 8, 21, 1, 0, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 75, 1 },
                    { 225, new DateTime(2026, 8, 21, 1, 5, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 75, 2 },
                    { 226, new DateTime(2026, 8, 21, 1, 35, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 77, 1 },
                    { 227, new DateTime(2026, 8, 21, 1, 50, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 77, 4 },
                    { 228, new DateTime(2026, 8, 21, 12, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 73, 3 },
                    { 229, new DateTime(2026, 8, 21, 17, 0, 0, 0, DateTimeKind.Utc), 6, 2, "Korisnik otkazao rezervaciju, povrat 50%", 75, 4 },
                    { 230, new DateTime(2026, 8, 21, 22, 12, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 79, 1 },
                    { 231, new DateTime(2026, 8, 21, 22, 17, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 79, 2 },
                    { 232, new DateTime(2026, 8, 23, 12, 35, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 80, 1 },
                    { 233, new DateTime(2026, 8, 23, 12, 37, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 80, 2 },
                    { 234, new DateTime(2026, 8, 23, 18, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 76, 3 },
                    { 235, new DateTime(2026, 8, 25, 22, 48, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 78, 1 },
                    { 236, new DateTime(2026, 8, 25, 22, 49, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 78, 2 },
                    { 237, new DateTime(2026, 8, 26, 3, 48, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 83, 1 },
                    { 238, new DateTime(2026, 8, 26, 3, 50, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 83, 2 },
                    { 239, new DateTime(2026, 8, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 79, 3 },
                    { 240, new DateTime(2026, 8, 26, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 78, 3 },
                    { 241, new DateTime(2026, 8, 26, 18, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 80, 3 },
                    { 242, new DateTime(2026, 8, 27, 8, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 81, 3 },
                    { 243, new DateTime(2026, 8, 28, 23, 12, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 84, 1 },
                    { 244, new DateTime(2026, 8, 28, 23, 16, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 84, 2 },
                    { 245, new DateTime(2026, 8, 30, 0, 35, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 85, 1 },
                    { 246, new DateTime(2026, 8, 30, 0, 41, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 85, 2 },
                    { 247, new DateTime(2026, 8, 30, 4, 35, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 86, 1 },
                    { 248, new DateTime(2026, 8, 30, 4, 40, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 86, 2 },
                    { 249, new DateTime(2026, 8, 30, 6, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 82, 3 },
                    { 250, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 83, 3 },
                    { 251, new DateTime(2026, 9, 2, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 84, 3 },
                    { 252, new DateTime(2026, 9, 4, 3, 35, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 89, 1 },
                    { 253, new DateTime(2026, 9, 4, 3, 35, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 90, 1 },
                    { 254, new DateTime(2026, 9, 4, 3, 36, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 89, 2 },
                    { 255, new DateTime(2026, 9, 4, 3, 38, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 90, 2 },
                    { 256, new DateTime(2026, 9, 4, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 85, 3 },
                    { 257, new DateTime(2026, 9, 4, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 86, 3 },
                    { 258, new DateTime(2026, 9, 5, 1, 35, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 91, 1 },
                    { 259, new DateTime(2026, 9, 5, 1, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 91, 2 },
                    { 260, new DateTime(2026, 9, 8, 4, 35, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 87, 1 },
                    { 261, new DateTime(2026, 9, 8, 4, 50, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 87, 4 },
                    { 262, new DateTime(2026, 9, 8, 5, 48, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 92, 1 },
                    { 263, new DateTime(2026, 9, 8, 5, 52, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 92, 2 },
                    { 264, new DateTime(2026, 9, 8, 13, 0, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 88, 1 },
                    { 265, new DateTime(2026, 9, 8, 13, 3, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 88, 2 },
                    { 266, new DateTime(2026, 9, 10, 8, 23, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 93, 1 },
                    { 267, new DateTime(2026, 9, 10, 8, 30, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 93, 2 },
                    { 268, new DateTime(2026, 9, 10, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 88, 3 },
                    { 269, new DateTime(2026, 9, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 90, 3 },
                    { 270, new DateTime(2026, 9, 13, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 89, 3 },
                    { 271, new DateTime(2026, 9, 14, 3, 12, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 98, 1 },
                    { 272, new DateTime(2026, 9, 14, 3, 21, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 98, 2 },
                    { 273, new DateTime(2026, 9, 14, 6, 48, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 100, 1 },
                    { 274, new DateTime(2026, 9, 14, 6, 49, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 100, 2 },
                    { 275, new DateTime(2026, 9, 14, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 91, 3 },
                    { 276, new DateTime(2026, 9, 14, 9, 0, 0, 0, DateTimeKind.Utc), 5, 2, "Korisnik otkazao rezervaciju, povrat 100%", 92, 4 },
                    { 277, new DateTime(2026, 9, 14, 13, 48, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 94, 1 },
                    { 278, new DateTime(2026, 9, 14, 13, 56, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 94, 2 },
                    { 279, new DateTime(2026, 9, 16, 6, 48, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 101, 1 },
                    { 280, new DateTime(2026, 9, 16, 6, 56, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 101, 2 },
                    { 281, new DateTime(2026, 9, 17, 0, 48, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 97, 1 },
                    { 282, new DateTime(2026, 9, 17, 0, 49, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 97, 2 },
                    { 283, new DateTime(2026, 9, 17, 9, 12, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 95, 1 },
                    { 284, new DateTime(2026, 9, 17, 9, 20, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 95, 2 },
                    { 285, new DateTime(2026, 9, 17, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 93, 3 },
                    { 286, new DateTime(2026, 9, 17, 21, 0, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 99, 1 },
                    { 287, new DateTime(2026, 9, 17, 21, 4, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 99, 2 },
                    { 288, new DateTime(2026, 9, 17, 22, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 94, 3 },
                    { 289, new DateTime(2026, 9, 17, 23, 0, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 96, 1 },
                    { 290, new DateTime(2026, 9, 17, 23, 1, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 96, 2 },
                    { 291, new DateTime(2026, 9, 20, 20, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 95, 3 },
                    { 292, new DateTime(2026, 9, 21, 8, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 96, 3 },
                    { 293, new DateTime(2026, 9, 22, 3, 12, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 102, 1 },
                    { 294, new DateTime(2026, 9, 22, 3, 16, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 102, 2 },
                    { 295, new DateTime(2026, 9, 22, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 97, 3 },
                    { 296, new DateTime(2026, 9, 22, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 98, 3 },
                    { 297, new DateTime(2026, 9, 23, 1, 23, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 103, 1 },
                    { 298, new DateTime(2026, 9, 23, 1, 31, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 103, 2 },
                    { 299, new DateTime(2026, 9, 23, 8, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 99, 3 },
                    { 300, new DateTime(2026, 9, 23, 8, 0, 0, 0, DateTimeKind.Utc), 11, 2, "Korisnik otkazao rezervaciju, povrat 100%", 101, 4 },
                    { 301, new DateTime(2026, 9, 23, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 100, 3 },
                    { 302, new DateTime(2026, 9, 24, 4, 35, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 106, 1 },
                    { 303, new DateTime(2026, 9, 24, 4, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 106, 2 },
                    { 304, new DateTime(2026, 9, 24, 6, 35, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 105, 1 },
                    { 305, new DateTime(2026, 9, 24, 6, 36, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 105, 2 },
                    { 306, new DateTime(2026, 9, 26, 5, 48, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 109, 1 },
                    { 307, new DateTime(2026, 9, 26, 5, 57, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 109, 2 },
                    { 308, new DateTime(2026, 9, 27, 4, 35, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 104, 1 },
                    { 309, new DateTime(2026, 9, 27, 4, 43, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 104, 2 },
                    { 310, new DateTime(2026, 9, 27, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 103, 3 },
                    { 311, new DateTime(2026, 9, 27, 15, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 102, 3 },
                    { 312, new DateTime(2026, 9, 28, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 104, 3 },
                    { 313, new DateTime(2026, 9, 28, 23, 35, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 107, 1 },
                    { 314, new DateTime(2026, 9, 28, 23, 40, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 107, 2 },
                    { 315, new DateTime(2026, 9, 29, 16, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 105, 3 },
                    { 316, new DateTime(2026, 9, 30, 1, 0, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 111, 1 },
                    { 317, new DateTime(2026, 9, 30, 1, 8, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 111, 2 },
                    { 318, new DateTime(2026, 9, 30, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 106, 3 },
                    { 319, new DateTime(2026, 10, 1, 20, 12, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 110, 1 },
                    { 320, new DateTime(2026, 10, 1, 20, 18, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 110, 2 },
                    { 321, new DateTime(2026, 10, 2, 10, 0, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 108, 1 },
                    { 322, new DateTime(2026, 10, 2, 10, 15, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 108, 4 },
                    { 323, new DateTime(2026, 10, 2, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 107, 3 },
                    { 324, new DateTime(2026, 10, 3, 2, 48, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 113, 1 },
                    { 325, new DateTime(2026, 10, 3, 2, 54, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 113, 2 },
                    { 326, new DateTime(2026, 10, 3, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 109, 3 },
                    { 327, new DateTime(2026, 10, 3, 14, 0, 0, 0, DateTimeKind.Utc), 11, 2, "Korisnik otkazao rezervaciju, povrat 50%", 111, 4 },
                    { 328, new DateTime(2026, 10, 3, 18, 35, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 114, 1 },
                    { 329, new DateTime(2026, 10, 3, 18, 37, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 114, 2 },
                    { 330, new DateTime(2026, 10, 4, 3, 35, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 117, 1 },
                    { 331, new DateTime(2026, 10, 4, 3, 42, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 117, 2 },
                    { 332, new DateTime(2026, 10, 4, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 110, 3 },
                    { 333, new DateTime(2026, 10, 5, 0, 12, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 112, 1 },
                    { 334, new DateTime(2026, 10, 5, 0, 19, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 112, 2 },
                    { 335, new DateTime(2026, 10, 6, 3, 48, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 115, 1 },
                    { 336, new DateTime(2026, 10, 6, 3, 55, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 115, 2 },
                    { 337, new DateTime(2026, 10, 6, 7, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 112, 3 },
                    { 338, new DateTime(2026, 10, 7, 12, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 113, 3 },
                    { 339, new DateTime(2026, 10, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 114, 3 },
                    { 340, new DateTime(2026, 10, 9, 15, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 115, 3 },
                    { 341, new DateTime(2026, 10, 11, 2, 35, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 120, 1 },
                    { 342, new DateTime(2026, 10, 11, 2, 42, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 120, 2 },
                    { 343, new DateTime(2026, 10, 11, 23, 35, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 116, 1 },
                    { 344, new DateTime(2026, 10, 11, 23, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 116, 2 },
                    { 345, new DateTime(2026, 10, 13, 3, 0, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 121, 1 },
                    { 346, new DateTime(2026, 10, 13, 3, 6, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 121, 2 },
                    { 347, new DateTime(2026, 10, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 116, 3 },
                    { 348, new DateTime(2026, 10, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 117, 3 },
                    { 349, new DateTime(2026, 10, 14, 4, 35, 0, 0, DateTimeKind.Utc), 7, null, "Rezervacija kreirana", 124, 1 },
                    { 350, new DateTime(2026, 10, 14, 4, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 124, 2 },
                    { 351, new DateTime(2026, 10, 15, 6, 48, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 125, 1 },
                    { 352, new DateTime(2026, 10, 15, 6, 49, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 125, 2 },
                    { 353, new DateTime(2026, 10, 16, 0, 0, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 118, 1 },
                    { 354, new DateTime(2026, 10, 16, 0, 2, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 118, 2 },
                    { 355, new DateTime(2026, 10, 16, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 118, 3 },
                    { 356, new DateTime(2026, 10, 16, 21, 0, 0, 0, DateTimeKind.Utc), 6, null, "Rezervacija kreirana", 119, 1 },
                    { 357, new DateTime(2026, 10, 16, 21, 7, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 119, 2 },
                    { 358, new DateTime(2026, 10, 17, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 119, 3 },
                    { 359, new DateTime(2026, 10, 17, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 120, 3 },
                    { 360, new DateTime(2026, 10, 18, 2, 23, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 122, 1 },
                    { 361, new DateTime(2026, 10, 18, 2, 29, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 122, 2 },
                    { 362, new DateTime(2026, 10, 19, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 121, 3 },
                    { 363, new DateTime(2026, 10, 19, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 122, 3 },
                    { 364, new DateTime(2026, 10, 20, 4, 0, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 123, 1 },
                    { 365, new DateTime(2026, 10, 20, 4, 4, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 123, 2 },
                    { 366, new DateTime(2026, 10, 20, 5, 12, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 126, 1 },
                    { 367, new DateTime(2026, 10, 20, 5, 27, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 126, 4 },
                    { 368, new DateTime(2026, 10, 20, 13, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 123, 3 },
                    { 369, new DateTime(2026, 10, 22, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 124, 3 },
                    { 370, new DateTime(2026, 10, 22, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 125, 3 },
                    { 371, new DateTime(2026, 10, 22, 23, 23, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 127, 1 },
                    { 372, new DateTime(2026, 10, 22, 23, 25, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 127, 2 },
                    { 373, new DateTime(2026, 10, 25, 9, 35, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 130, 1 },
                    { 374, new DateTime(2026, 10, 25, 9, 42, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 130, 2 },
                    { 375, new DateTime(2026, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), 2, 2, "Korisnik otkazao rezervaciju, povrat 100%", 127, 4 },
                    { 376, new DateTime(2026, 10, 26, 3, 12, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 132, 1 },
                    { 377, new DateTime(2026, 10, 26, 3, 16, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 132, 2 },
                    { 378, new DateTime(2026, 10, 27, 8, 48, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 128, 1 },
                    { 379, new DateTime(2026, 10, 27, 9, 3, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 128, 4 },
                    { 380, new DateTime(2026, 10, 30, 0, 48, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 133, 1 },
                    { 381, new DateTime(2026, 10, 30, 0, 54, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 133, 2 },
                    { 382, new DateTime(2026, 10, 30, 7, 35, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 136, 1 },
                    { 383, new DateTime(2026, 10, 30, 7, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 136, 2 },
                    { 384, new DateTime(2026, 10, 31, 21, 35, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 129, 1 },
                    { 385, new DateTime(2026, 10, 31, 21, 43, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 129, 2 },
                    { 386, new DateTime(2026, 11, 1, 1, 23, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 131, 1 },
                    { 387, new DateTime(2026, 11, 1, 1, 38, 0, 0, DateTimeKind.Utc), null, 1, "Isteklo vrijeme za plaćanje", 131, 4 },
                    { 388, new DateTime(2026, 11, 1, 4, 35, 0, 0, DateTimeKind.Utc), 10, null, "Rezervacija kreirana", 134, 1 },
                    { 389, new DateTime(2026, 11, 1, 4, 37, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 134, 2 },
                    { 390, new DateTime(2026, 11, 1, 15, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 129, 3 },
                    { 391, new DateTime(2026, 11, 3, 16, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 130, 3 },
                    { 392, new DateTime(2026, 11, 4, 14, 0, 0, 0, DateTimeKind.Utc), 2, 2, "Korisnik otkazao rezervaciju, povrat 100%", 133, 4 },
                    { 393, new DateTime(2026, 11, 4, 19, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 132, 3 },
                    { 394, new DateTime(2026, 11, 6, 15, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 134, 3 },
                    { 395, new DateTime(2026, 11, 7, 2, 12, 0, 0, DateTimeKind.Utc), 8, null, "Rezervacija kreirana", 135, 1 },
                    { 396, new DateTime(2026, 11, 7, 2, 13, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 135, 2 },
                    { 397, new DateTime(2026, 11, 7, 9, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 135, 3 },
                    { 398, new DateTime(2026, 11, 7, 22, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 136, 3 },
                    { 399, new DateTime(2026, 11, 10, 6, 0, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 137, 1 },
                    { 400, new DateTime(2026, 11, 10, 6, 2, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 137, 2 },
                    { 401, new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 137, 3 },
                    { 402, new DateTime(2026, 11, 19, 10, 48, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 140, 1 },
                    { 403, new DateTime(2026, 11, 19, 10, 55, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 140, 2 },
                    { 404, new DateTime(2026, 11, 22, 4, 23, 0, 0, DateTimeKind.Utc), 5, null, "Rezervacija kreirana", 142, 1 },
                    { 405, new DateTime(2026, 11, 22, 4, 26, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 142, 2 },
                    { 406, new DateTime(2026, 11, 22, 23, 23, 0, 0, DateTimeKind.Utc), 3, null, "Rezervacija kreirana", 138, 1 },
                    { 407, new DateTime(2026, 11, 22, 23, 24, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 138, 2 },
                    { 408, new DateTime(2026, 11, 22, 23, 54, 0, 0, DateTimeKind.Utc), 3, 2, "Korisnik otkazao rezervaciju, povrat 100%", 138, 4 },
                    { 409, new DateTime(2026, 11, 25, 8, 48, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 139, 1 },
                    { 410, new DateTime(2026, 11, 25, 8, 50, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 139, 2 },
                    { 411, new DateTime(2026, 11, 25, 10, 35, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 147, 1 },
                    { 412, new DateTime(2026, 11, 25, 10, 41, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 147, 2 },
                    { 413, new DateTime(2026, 11, 25, 19, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 139, 3 },
                    { 414, new DateTime(2026, 11, 25, 22, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 140, 3 },
                    { 415, new DateTime(2026, 11, 26, 5, 23, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 144, 1 },
                    { 416, new DateTime(2026, 11, 26, 5, 26, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 144, 2 },
                    { 417, new DateTime(2026, 11, 26, 5, 48, 0, 0, DateTimeKind.Utc), 12, null, "Rezervacija kreirana", 141, 1 },
                    { 418, new DateTime(2026, 11, 26, 5, 54, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 141, 2 },
                    { 419, new DateTime(2026, 11, 26, 6, 24, 0, 0, DateTimeKind.Utc), 12, 2, "Korisnik otkazao rezervaciju, povrat 50%", 141, 4 },
                    { 420, new DateTime(2026, 11, 26, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 142, 3 },
                    { 421, new DateTime(2026, 11, 26, 11, 12, 0, 0, DateTimeKind.Utc), 9, null, "Rezervacija kreirana", 145, 1 },
                    { 422, new DateTime(2026, 11, 26, 11, 19, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 145, 2 },
                    { 423, new DateTime(2026, 11, 27, 10, 12, 0, 0, DateTimeKind.Utc), 4, null, "Rezervacija kreirana", 143, 1 },
                    { 424, new DateTime(2026, 11, 27, 10, 17, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 143, 2 },
                    { 425, new DateTime(2026, 11, 28, 14, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 143, 3 },
                    { 426, new DateTime(2026, 11, 29, 17, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 144, 3 },
                    { 427, new DateTime(2026, 11, 30, 6, 0, 0, 0, DateTimeKind.Utc), 11, null, "Rezervacija kreirana", 146, 1 },
                    { 428, new DateTime(2026, 11, 30, 6, 6, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 146, 2 },
                    { 429, new DateTime(2026, 11, 30, 20, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 145, 3 },
                    { 430, new DateTime(2026, 12, 1, 16, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 146, 3 },
                    { 431, new DateTime(2026, 12, 4, 2, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 147, 3 },
                    { 432, new DateTime(2026, 12, 4, 2, 35, 0, 0, DateTimeKind.Utc), 2, null, "Rezervacija kreirana", 148, 1 },
                    { 433, new DateTime(2026, 12, 4, 2, 39, 0, 0, DateTimeKind.Utc), null, 1, "Plaćanje uspješno (Stripe webhook)", 148, 2 },
                    { 434, new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Utc), null, 2, "Automatski završeno nakon isteka termina", 148, 3 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "CreatedAt", "ParkingId", "Rating", "ReservationId", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, "Dobra lokacija, malo uska mjesta.", new DateTime(2026, 6, 3, 4, 0, 0, 0, DateTimeKind.Utc), 16, 4, 1, null, 10 },
                    { 2, "Najbolji parking u gradu.", new DateTime(2026, 6, 4, 22, 0, 0, 0, DateTimeKind.Utc), 2, 5, 2, null, 2 },
                    { 3, "Prosječno, u špici gužva.", new DateTime(2026, 6, 5, 9, 0, 0, 0, DateTimeKind.Utc), 6, 3, 5, null, 2 },
                    { 4, "Dobro osvijetljeno i sigurno.", new DateTime(2026, 6, 8, 1, 0, 0, 0, DateTimeKind.Utc), 14, 4, 7, null, 9 },
                    { 5, null, new DateTime(2026, 6, 8, 17, 0, 0, 0, DateTimeKind.Utc), 2, 5, 8, null, 4 },
                    { 6, "Dobra lokacija, malo uska mjesta.", new DateTime(2026, 6, 13, 10, 0, 0, 0, DateTimeKind.Utc), 3, 4, 13, null, 7 },
                    { 7, "Dobra lokacija, malo uska mjesta.", new DateTime(2026, 6, 16, 1, 0, 0, 0, DateTimeKind.Utc), 6, 4, 15, null, 4 },
                    { 8, null, new DateTime(2026, 6, 22, 15, 0, 0, 0, DateTimeKind.Utc), 7, 5, 16, null, 7 },
                    { 9, null, new DateTime(2026, 6, 26, 19, 0, 0, 0, DateTimeKind.Utc), 2, 5, 18, null, 3 },
                    { 10, "Ok za kraći boravak.", new DateTime(2026, 6, 29, 2, 0, 0, 0, DateTimeKind.Utc), 20, 3, 20, null, 2 },
                    { 11, "Odlično, lako se nađe mjesto i sve je čisto.", new DateTime(2026, 6, 30, 17, 0, 0, 0, DateTimeKind.Utc), 9, 5, 22, null, 6 },
                    { 12, "Dobra lokacija, malo uska mjesta.", new DateTime(2026, 7, 2, 9, 0, 0, 0, DateTimeKind.Utc), 7, 4, 23, null, 6 },
                    { 13, "Solidno, rado ću ponovo.", new DateTime(2026, 7, 2, 8, 0, 0, 0, DateTimeKind.Utc), 8, 4, 24, null, 5 },
                    { 14, null, new DateTime(2026, 7, 5, 18, 0, 0, 0, DateTimeKind.Utc), 4, 4, 26, null, 12 },
                    { 15, null, new DateTime(2026, 7, 7, 15, 0, 0, 0, DateTimeKind.Utc), 5, 3, 28, null, 12 },
                    { 16, null, new DateTime(2026, 7, 11, 10, 0, 0, 0, DateTimeKind.Utc), 5, 4, 31, null, 2 },
                    { 17, "Prosječno, u špici gužva.", new DateTime(2026, 7, 14, 8, 0, 0, 0, DateTimeKind.Utc), 13, 3, 33, null, 8 },
                    { 18, "Sve u redu, cijena prihvatljiva.", new DateTime(2026, 7, 17, 23, 0, 0, 0, DateTimeKind.Utc), 1, 4, 35, null, 2 },
                    { 19, "Sve preporuke, brzo i jednostavno.", new DateTime(2026, 7, 18, 13, 0, 0, 0, DateTimeKind.Utc), 8, 5, 36, null, 6 },
                    { 20, "Super lokacija, osoblje ljubazno.", new DateTime(2026, 7, 30, 18, 0, 0, 0, DateTimeKind.Utc), 18, 5, 43, null, 11 },
                    { 21, null, new DateTime(2026, 8, 4, 1, 0, 0, 0, DateTimeKind.Utc), 15, 5, 47, null, 9 },
                    { 22, null, new DateTime(2026, 8, 4, 5, 0, 0, 0, DateTimeKind.Utc), 9, 4, 48, null, 5 },
                    { 23, "Prosječno, u špici gužva.", new DateTime(2026, 8, 6, 9, 0, 0, 0, DateTimeKind.Utc), 10, 3, 52, null, 6 },
                    { 24, "Najbolji parking u gradu.", new DateTime(2026, 8, 6, 11, 0, 0, 0, DateTimeKind.Utc), 1, 5, 53, null, 3 },
                    { 25, "Dobro osvijetljeno i sigurno.", new DateTime(2026, 8, 7, 16, 0, 0, 0, DateTimeKind.Utc), 20, 4, 54, null, 3 },
                    { 26, "Odlično, lako se nađe mjesto i sve je čisto.", new DateTime(2026, 8, 15, 23, 0, 0, 0, DateTimeKind.Utc), 12, 5, 67, null, 8 },
                    { 27, null, new DateTime(2026, 8, 17, 22, 0, 0, 0, DateTimeKind.Utc), 4, 4, 69, null, 3 },
                    { 28, "Super lokacija, osoblje ljubazno.", new DateTime(2026, 8, 27, 19, 0, 0, 0, DateTimeKind.Utc), 8, 5, 78, null, 2 },
                    { 29, "Super lokacija, osoblje ljubazno.", new DateTime(2026, 9, 2, 2, 0, 0, 0, DateTimeKind.Utc), 7, 5, 83, null, 5 },
                    { 30, "Moglo bi biti bolje obilježeno.", new DateTime(2026, 9, 3, 6, 0, 0, 0, DateTimeKind.Utc), 5, 3, 84, null, 4 },
                    { 31, "Dobra lokacija, malo uska mjesta.", new DateTime(2026, 9, 13, 22, 0, 0, 0, DateTimeKind.Utc), 4, 4, 90, null, 2 },
                    { 32, "Ok za kraći boravak.", new DateTime(2026, 9, 21, 4, 0, 0, 0, DateTimeKind.Utc), 10, 3, 95, null, 7 },
                    { 33, "Najbolji parking u gradu.", new DateTime(2026, 9, 22, 12, 0, 0, 0, DateTimeKind.Utc), 2, 5, 97, null, 12 },
                    { 34, null, new DateTime(2026, 10, 4, 16, 0, 0, 0, DateTimeKind.Utc), 9, 4, 109, null, 7 },
                    { 35, null, new DateTime(2026, 11, 5, 22, 0, 0, 0, DateTimeKind.Utc), 14, 4, 132, null, 11 },
                    { 36, "Dobra lokacija, malo uska mjesta.", new DateTime(2026, 12, 5, 21, 0, 0, 0, DateTimeKind.Utc), 11, 4, 148, null, 2 }
                });

            migrationBuilder.InsertData(
                table: "Refunds",
                columns: new[] { "Id", "Amount", "CreatedAt", "PaymentId", "Percent", "ProcessedAt", "Reason", "RequestedByUserId", "ReservationId", "Status", "StripeRefundId" },
                values: new object[,]
                {
                    { 1, 1.60m, new DateTime(2026, 6, 7, 22, 0, 0, 0, DateTimeKind.Utc), 10, 100, new DateTime(2026, 6, 7, 22, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 4, 10, 2, "re_seed_000001" },
                    { 2, 4.00m, new DateTime(2026, 7, 5, 14, 0, 0, 0, DateTimeKind.Utc), 28, 100, new DateTime(2026, 7, 5, 14, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 2, 29, 2, "re_seed_000002" },
                    { 3, 0.35m, new DateTime(2026, 7, 11, 19, 0, 0, 0, DateTimeKind.Utc), 31, 50, new DateTime(2026, 7, 11, 19, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 7, 32, 2, "re_seed_000003" },
                    { 4, 2.00m, new DateTime(2026, 7, 14, 10, 0, 0, 0, DateTimeKind.Utc), 33, 50, new DateTime(2026, 7, 14, 10, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 4, 34, 2, "re_seed_000004" },
                    { 5, 3.24m, new DateTime(2026, 7, 21, 4, 0, 0, 0, DateTimeKind.Utc), 39, 100, new DateTime(2026, 7, 21, 4, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 6, 40, 2, "re_seed_000005" },
                    { 6, 3.00m, new DateTime(2026, 8, 7, 6, 0, 0, 0, DateTimeKind.Utc), 55, 50, new DateTime(2026, 8, 7, 6, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 2, 56, 2, "re_seed_000006" },
                    { 7, 2.00m, new DateTime(2026, 8, 20, 21, 0, 0, 0, DateTimeKind.Utc), 72, 50, new DateTime(2026, 8, 20, 21, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 6, 74, 2, "re_seed_000007" },
                    { 8, 1.05m, new DateTime(2026, 8, 21, 17, 0, 0, 0, DateTimeKind.Utc), 73, 50, new DateTime(2026, 8, 21, 17, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 6, 75, 2, "re_seed_000008" },
                    { 9, 2.10m, new DateTime(2026, 9, 14, 9, 0, 0, 0, DateTimeKind.Utc), 89, 100, new DateTime(2026, 9, 14, 9, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 5, 92, 2, "re_seed_000009" },
                    { 10, 4.20m, new DateTime(2026, 9, 23, 8, 0, 0, 0, DateTimeKind.Utc), 98, 100, new DateTime(2026, 9, 23, 8, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 11, 101, 2, "re_seed_000010" },
                    { 11, 5.60m, new DateTime(2026, 10, 3, 14, 0, 0, 0, DateTimeKind.Utc), 107, 50, new DateTime(2026, 10, 3, 14, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 11, 111, 2, "re_seed_000011" },
                    { 12, 8.00m, new DateTime(2026, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), 122, 100, new DateTime(2026, 10, 26, 0, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 2, 127, 2, "re_seed_000012" },
                    { 13, 5.60m, new DateTime(2026, 11, 4, 14, 0, 0, 0, DateTimeKind.Utc), 126, 100, new DateTime(2026, 11, 4, 14, 0, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 2, 133, 2, "re_seed_000013" },
                    { 14, 3.20m, new DateTime(2026, 11, 22, 23, 54, 0, 0, DateTimeKind.Utc), 131, 100, new DateTime(2026, 11, 22, 23, 54, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 3, 138, 2, "re_seed_000014" },
                    { 15, 12.50m, new DateTime(2026, 11, 26, 6, 24, 0, 0, DateTimeKind.Utc), 134, 50, new DateTime(2026, 11, 26, 6, 24, 40, 0, DateTimeKind.Utc), "Otkazano od strane korisnika", 12, 141, 2, "re_seed_000015" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_CityId",
                table: "Announcements",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_CreatedByUserId",
                table: "Announcements",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_PublishedAt",
                table: "Announcements",
                column: "PublishedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_Name",
                table: "Cities",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Events_ParkingId",
                table: "Events",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_ParkingId",
                table: "Favorites",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId_ParkingId",
                table: "Favorites",
                columns: new[] { "UserId", "ParkingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ReservationId",
                table: "Notifications",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId_IsRead_CreatedAt",
                table: "Notifications",
                columns: new[] { "UserId", "IsRead", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ParkingImages_ParkingId",
                table: "ParkingImages",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_Parkings_CityId_Name",
                table: "Parkings",
                columns: new[] { "CityId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parkings_Latitude_Longitude",
                table: "Parkings",
                columns: new[] { "Latitude", "Longitude" });

            migrationBuilder.CreateIndex(
                name: "IX_Parkings_ZoneId",
                table: "Parkings",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSpots_ParkingId_Label",
                table: "ParkingSpots",
                columns: new[] { "ParkingId", "Label" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSpots_VehicleTypeId",
                table: "ParkingSpots",
                column: "VehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PasswordResetTokens_UserId",
                table: "PasswordResetTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_StripePaymentIntentId",
                table: "Payments",
                column: "StripePaymentIntentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_SubscriptionId",
                table: "Payments",
                column: "SubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UserId",
                table: "Payments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UX_Payment_Reservation_Succeeded",
                table: "Payments",
                column: "ReservationId",
                unique: true,
                filter: "[ReservationId] IS NOT NULL AND [Status] = 2");

            migrationBuilder.CreateIndex(
                name: "IX_PromoCodes_Code",
                table: "PromoCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Refunds_PaymentId",
                table: "Refunds",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_Refunds_RequestedByUserId",
                table: "Refunds",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Refunds_ReservationId",
                table: "Refunds",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_Refunds_StripeRefundId",
                table: "Refunds",
                column: "StripeRefundId",
                unique: true,
                filter: "[StripeRefundId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationAuditLogs_ChangedByUserId",
                table: "ReservationAuditLogs",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationAuditLogs_FromStatusId",
                table: "ReservationAuditLogs",
                column: "FromStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationAuditLogs_ReservationId_ChangedAt",
                table: "ReservationAuditLogs",
                columns: new[] { "ReservationId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ReservationAuditLogs_ToStatusId",
                table: "ReservationAuditLogs",
                column: "ToStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Code",
                table: "Reservations",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_EventId",
                table: "Reservations",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ParkingSpotId_StartTime_EndTime",
                table: "Reservations",
                columns: new[] { "ParkingSpotId", "StartTime", "EndTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_PromoCodeId",
                table: "Reservations",
                column: "PromoCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_StatusId",
                table: "Reservations",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_SubscriptionId",
                table: "Reservations",
                column: "SubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_UserId_StartTime",
                table: "Reservations",
                columns: new[] { "UserId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_VehicleId",
                table: "Reservations",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationStatuses_Code",
                table: "ReservationStatuses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ParkingId",
                table: "Reviews",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ReservationId",
                table: "Reviews",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId_ParkingId",
                table: "Reviews",
                columns: new[] { "UserId", "ParkingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RevokedAccessTokens_Jti",
                table: "RevokedAccessTokens",
                column: "Jti",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_Name",
                table: "SubscriptionPlans",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_ParkingId",
                table: "Subscriptions",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_SubscriptionPlanId",
                table: "Subscriptions",
                column: "SubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_UserId",
                table: "Subscriptions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_ZoneId",
                table: "Subscriptions",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Tariffs_ParkingId",
                table: "Tariffs",
                column: "ParkingId");

            migrationBuilder.CreateIndex(
                name: "IX_Tariffs_ZoneId",
                table: "Tariffs",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId_RoleId",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_CityId",
                table: "Users",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_UserId_LicensePlate",
                table: "Vehicles",
                columns: new[] { "UserId", "LicensePlate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_VehicleTypeId",
                table: "Vehicles",
                column: "VehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleTypes_Name",
                table: "VehicleTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Zones_CityId_Name",
                table: "Zones",
                columns: new[] { "CityId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Announcements");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "ParkingImages");

            migrationBuilder.DropTable(
                name: "PasswordResetTokens");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Refunds");

            migrationBuilder.DropTable(
                name: "ReservationAuditLogs");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "RevokedAccessTokens");

            migrationBuilder.DropTable(
                name: "Tariffs");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "ParkingSpots");

            migrationBuilder.DropTable(
                name: "PromoCodes");

            migrationBuilder.DropTable(
                name: "ReservationStatuses");

            migrationBuilder.DropTable(
                name: "Subscriptions");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "Parkings");

            migrationBuilder.DropTable(
                name: "SubscriptionPlans");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "VehicleTypes");

            migrationBuilder.DropTable(
                name: "Zones");

            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
