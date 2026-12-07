using System.Text;
using System.Text.Encodings.Web;
using System.Threading.RateLimiting;
using DotNetEnv;
using EasyNetQ;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using ParkNow.Common.Services.Crypto;
using ParkNow.Common.Services.Messaging;
using ParkNow.Services;
using ParkNow.Services.Access;
using ParkNow.Services.Availability;
using ParkNow.Services.Geocoding;
using ParkNow.Services.Pricing;
using ParkNow.Services.Database;
using ParkNow.Services.Mapping;
using ParkNow.Services.Messaging;
using ParkNow.Services.Options;
using ParkNow.Services.Recommender;
using ParkNow.Services.Reports;
using ParkNow.Services.Payments;
using ParkNow.Services.Realtime;
using ParkNow.Services.Reservations;
using ParkNow.Services.ReservationStateMachine;
using ParkNow.Services.Validators;
using ParkNow.WebAPI;
using ParkNow.WebAPI.BackgroundServices;
using ParkNow.WebAPI.Hubs;
using Microsoft.AspNetCore.SignalR;
using ParkNow.Model.Constants;
using ParkNow.WebAPI.Extensions;
using ParkNow.WebAPI.Filters;
using ParkNow.WebAPI.Services;
using ParkNow.WebAPI.Services.AccessManager;
using Serilog;
using Serilog.Events;

// Configuration lives only in ParkNow/.env. Variables already set (e.g. by docker-compose) win.
Env.NoClobber().TraversePath().Load();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/parknow-api-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    var configuration = builder.Configuration;

    builder.Services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
    var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
        ?? throw new InvalidOperationException("JwtToken settings are missing. Check the .env file.");

    builder.Services.AddDbContext<ParkNowDbContext>(options =>
        options.UseSqlServer(configuration.GetSqlConnectionString()));

    var rabbitOptions = configuration.GetSection(RabbitMqOptions.SectionName).Get<RabbitMqOptions>()
        ?? throw new InvalidOperationException("RabbitMQ settings are missing. Check the .env file.");
    builder.Services.RegisterEasyNetQ(rabbitOptions.ToConnectionString(), register => register.EnableSystemTextJson());

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddMemoryCache();

    // Infrastructure
    builder.Services.AddScoped<IAuthenticatedUserAccessor, HttpAuthenticatedUserAccessor>();
    builder.Services.AddSingleton<ICryptoService, CryptoService>();
    builder.Services.AddSingleton<IMessagePublisher, EasyNetQMessagePublisher>();

    // Access
    builder.Services.AddScoped<IAccessManager, AccessManager>();
    builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
    builder.Services.AddScoped<IRevokedAccessTokenService, RevokedAccessTokenService>();
    builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();

    // Domain services
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IRoleService, RoleService>();
    builder.Services.AddScoped<ICityService, CityService>();
    builder.Services.AddScoped<IZoneService, ZoneService>();
    builder.Services.AddScoped<IVehicleTypeService, VehicleTypeService>();
    builder.Services.AddScoped<IReservationStatusService, ReservationStatusService>();
    builder.Services.AddScoped<ISubscriptionPlanService, SubscriptionPlanService>();
    builder.Services.AddScoped<IFavoriteService, FavoriteService>();
    builder.Services.AddScoped<IAvailabilityService, AvailabilityService>();
    builder.Services.AddScoped<IPricingService, PricingService>();
    builder.Services.AddScoped<IParkingService, ParkingService>();
    builder.Services.AddScoped<IParkingImageService, ParkingImageService>();
    builder.Services.AddScoped<IParkingSpotService, ParkingSpotService>();
    builder.Services.AddScoped<ITariffService, TariffService>();
    builder.Services.AddScoped<IVehicleService, VehicleService>();

    // Reservations: state machine, pricing with discounts, refunds, lifecycle job
    builder.Services.Configure<ReservationOptions>(configuration.GetSection(ReservationOptions.SectionName));
    builder.Services.Configure<RefundOptions>(configuration.GetSection(RefundOptions.SectionName));
    builder.Services.Configure<StripeOptions>(configuration.GetSection(StripeOptions.SectionName));
    builder.Services.AddScoped<IPaymentGateway, StripePaymentGateway>();
    builder.Services.AddScoped<RefundPolicy>();
    builder.Services.AddScoped<IReservationPricingService, ReservationPricingService>();
    ReservationStateFactory.Register(builder.Services);
    builder.Services.AddScoped<IReservationService, ReservationService>();
    builder.Services.AddScoped<IPromoCodeService, PromoCodeService>();
    builder.Services.AddScoped<IEventService, EventService>();
    builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
    builder.Services.AddScoped<IPaymentService, PaymentService>();
    builder.Services.AddScoped<INotificationService, NotificationService>();
    builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
    builder.Services.AddScoped<IReviewService, ReviewService>();

    // Recommender
    builder.Services.Configure<RecommenderOptions>(configuration.GetSection(RecommenderOptions.SectionName));
    builder.Services.AddScoped<IParkingRecommendationService, ParkingRecommendationService>();

    // PDF reports (QuestPDF) and the admin dashboard
    builder.Services.AddScoped<IReportService, ReportService>();
    builder.Services.AddScoped<IDashboardService, DashboardService>();
    builder.Services.AddHostedService<ReservationLifecycleService>();

    // Real-time notifications (SignalR)
    builder.Services.AddSignalR();
    builder.Services.AddSingleton<IUserIdProvider, ClaimUserIdProvider>();
    builder.Services.AddSingleton<IRealtimeNotifier, SignalRRealtimeNotifier>();
    builder.Services.AddScoped<RealtimeDispatcher>();

    // Geocoding (Nominatim) through IHttpClientFactory
    builder.Services.Configure<GeocodingOptions>(configuration.GetSection(GeocodingOptions.SectionName));
    var geocodingOptions = configuration.GetSection(GeocodingOptions.SectionName).Get<GeocodingOptions>() ?? new GeocodingOptions();
    builder.Services.AddHttpClient(NominatimGeocodingService.HttpClientName, client =>
    {
        client.BaseAddress = new Uri(geocodingOptions.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(10);
        client.DefaultRequestHeaders.UserAgent.ParseAdd(geocodingOptions.UserAgent);
    });
    builder.Services.AddScoped<IGeocodingService, NominatimGeocodingService>();

    // FluentValidation validators from ParkNow.Services
    builder.Services.AddValidatorsFromAssemblyContaining<UserInsertRequestValidator>();

    MappingConfig.Register(TypeAdapterConfig.GlobalSettings);
    builder.Services.AddMapster();

    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.AddPolicy(RateLimiting.AccessPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
        options.OnRejected = async (context, cancellationToken) =>
        {
            context.HttpContext.Response.ContentType = "application/json";
            await context.HttpContext.Response.WriteAsJsonAsync(new
            {
                message = "Previše pokušaja. Sačekajte minutu pa pokušajte ponovo.",
                errors = new Dictionary<string, string[]> { ["tooManyRequests"] = new[] { "Previše pokušaja. Sačekajte minutu pa pokušajte ponovo." } }
            }, cancellationToken);
        };
    });

    builder.Services
        .AddControllers(options => options.Filters.Add<ExceptionFilter>())
        // Bosnian letters are returned as-is instead of \u escapes.
        .AddJsonOptions(options => options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping);

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                RoleClaimType = ClaimNames.Role,
                NameClaimType = ClaimNames.Username,
                ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                // SignalR cannot send headers on WebSockets: the token comes as access_token, accepted only on the hub path.
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    if (!string.IsNullOrEmpty(accessToken) && context.HttpContext.Request.Path.StartsWithSegments(HubEvents.HubPath))
                    {
                        context.Token = accessToken;
                    }

                    return Task.CompletedTask;
                },

                // Tokens of signed-out sessions are rejected even before they expire.
                OnTokenValidated = async context =>
                {
                    var jti = context.Principal?.FindFirst(ClaimNames.Jti)?.Value;
                    var revokedTokens = context.HttpContext.RequestServices.GetRequiredService<IRevokedAccessTokenService>();
                    if (jti == null || await revokedTokens.IsRevokedAsync(jti, context.HttpContext.RequestAborted))
                    {
                        context.Fail("Token has been revoked.");
                    }
                }
            };
        });
    builder.Services.AddAuthorization();

    var allowedOrigins = configuration.GetRequired("Cors:AllowedOrigins")
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    builder.Services.AddCors(options =>
        options.AddDefaultPolicy(policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

    builder.Services.AddHealthChecks().AddDbContextCheck<ParkNowDbContext>();

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "PARKNOW BIH API",
            Version = "v1",
            Description = "REST API za rezervaciju parking mjesta u BiH"
        });

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "JWT access token"
        });
        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
        });
    });

    var app = builder.Build();

    // Creates database 230104 if needed and applies pending migrations (with seed data).
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ParkNowDbContext>();
        await dbContext.Database.MigrateAsync();
        var seedLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(SeedImageLoader));
        await SeedImageLoader.LoadAsync(dbContext, seedLogger);
    }

    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseCors();
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();
    app.MapHub<NotificationHub>(HubEvents.HubPath);
    app.MapHealthChecks("/health").AllowAnonymous();

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "ParkNow API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
