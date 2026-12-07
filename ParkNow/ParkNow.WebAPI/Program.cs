using System.Text;
using DotNetEnv;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using ParkNow.Services;
using ParkNow.Services.Database;
using ParkNow.Services.Options;
using ParkNow.WebAPI.Extensions;
using ParkNow.WebAPI.Filters;
using ParkNow.WebAPI.Services;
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

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<IAuthenticatedUserAccessor, HttpAuthenticatedUserAccessor>();

    builder.Services.AddMapster();
    TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);

    builder.Services.AddControllers(options => options.Filters.Add<ExceptionFilter>());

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
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();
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
