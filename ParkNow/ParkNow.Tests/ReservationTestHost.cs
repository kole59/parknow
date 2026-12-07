using ParkNow.Common.Services.Crypto;
using ParkNow.Services.Access;
using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using ParkNow.Model.Constants;
using ParkNow.Model.Exceptions;
using ParkNow.Services;
using ParkNow.Services.Availability;
using ParkNow.Services.Database;
using ParkNow.Services.Mapping;
using ParkNow.Services.Messaging;
using ParkNow.Services.Options;
using ParkNow.Services.Recommender;
using ParkNow.Services.Reports;
using ParkNow.Services.Payments;
using ParkNow.Services.Pricing;
using ParkNow.Services.Realtime;
using ParkNow.Model.Responses;
using ParkNow.Services.Reservations;
using ParkNow.Services.ReservationStateMachine;
using ParkNow.Services.Validators;

namespace ParkNow.Tests;

/// <summary>
/// Real services over an in-memory database filled with the seed data. Stripe and RabbitMQ are replaced by fakes.
/// </summary>
public sealed class ReservationTestHost : IDisposable
{
    private readonly ServiceProvider _root;
    private readonly IServiceScope _scope;

    public ReservationTestHost()
    {
        var dbName = Guid.NewGuid().ToString();
        var services = new ServiceCollection();
        services.AddDbContext<ParkNowDbContext>(o => o
            .UseInMemoryDatabase(dbName)
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddOptions<ReservationOptions>();
        services.AddOptions<RefundOptions>();

        var mapping = new TypeAdapterConfig();
        MappingConfig.Register(mapping);
        services.AddSingleton(mapping);
        services.AddSingleton<IMapper>(new Mapper(mapping));
        AssemblyScanner.FindValidatorsInAssemblyContaining<UserInsertRequestValidator>()
            .ForEach(r => services.AddScoped(r.InterfaceType, r.ValidatorType));

        services.AddSingleton(User);
        services.AddSingleton<IAuthenticatedUserAccessor>(User);
        services.AddSingleton(Gateway);
        services.AddSingleton<IPaymentGateway>(Gateway);
        services.AddSingleton(Publisher);
        services.AddSingleton<IMessagePublisher>(Publisher);

        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IPricingService, PricingService>();
        services.AddScoped<RefundPolicy>();
        services.AddScoped<IReservationPricingService, ReservationPricingService>();
        ReservationStateFactory.Register(services);
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IPromoCodeService, PromoCodeService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddSingleton(Realtime);
        services.AddSingleton<IRealtimeNotifier>(Realtime);
        services.AddScoped<RealtimeDispatcher>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAnnouncementService, AnnouncementService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddOptions<RecommenderOptions>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IParkingRecommendationService, ParkingRecommendationService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddOptions<JwtOptions>();
        services.AddSingleton<ICryptoService, CryptoService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IUserService, UserService>();

        _root = services.BuildServiceProvider();
        _scope = _root.CreateScope();
        Db.Database.EnsureCreated();
    }

    public TestUser User { get; } = new();

    public FakePaymentGateway Gateway { get; } = new();

    public FakePublisher Publisher { get; } = new();

    public FakeRealtimeNotifier Realtime { get; } = new();

    public INotificationService Notifications => _scope.ServiceProvider.GetRequiredService<INotificationService>();

    public IAnnouncementService Announcements => _scope.ServiceProvider.GetRequiredService<IAnnouncementService>();

    public ParkNowDbContext Db => _scope.ServiceProvider.GetRequiredService<ParkNowDbContext>();

    public IReservationService Reservations => _scope.ServiceProvider.GetRequiredService<IReservationService>();

    public IPaymentService Payments => _scope.ServiceProvider.GetRequiredService<IPaymentService>();

    public ISubscriptionService Subscriptions => _scope.ServiceProvider.GetRequiredService<ISubscriptionService>();

    public IEventService Events => _scope.ServiceProvider.GetRequiredService<IEventService>();

    public IReviewService Reviews => _scope.ServiceProvider.GetRequiredService<IReviewService>();

    public IParkingRecommendationService Recommender => _scope.ServiceProvider.GetRequiredService<IParkingRecommendationService>();

    public IReportService Reports => _scope.ServiceProvider.GetRequiredService<IReportService>();

    public IUserService Users => _scope.ServiceProvider.GetRequiredService<IUserService>();

    public IDashboardService Dashboard => _scope.ServiceProvider.GetRequiredService<IDashboardService>();

    /// <summary>Runs the action in a fresh scope (new DbContext), like a separate HTTP request.</summary>
    public async Task<T> InNewScopeAsync<T>(Func<IServiceProvider, Task<T>> action)
    {
        using var scope = _root.CreateScope();
        return await action(scope.ServiceProvider);
    }

    public void Dispose()
    {
        _scope.Dispose();
        _root.Dispose();
    }
}

public class TestUser : IAuthenticatedUserAccessor
{
    public int? Id { get; set; }

    public bool IsAdmin { get; set; }

    public void SignIn(int id, bool admin = false)
    {
        Id = id;
        IsAdmin = admin;
    }

    public int? GetUserId() => Id;

    public int GetRequiredUserId() => Id ?? throw new UnauthorizedException("Niste prijavljeni.");

    public bool IsInRole(string role) => role == Roles.Admin ? IsAdmin : role == Roles.User && !IsAdmin;
}

public class FakePaymentGateway : IPaymentGateway
{
    public List<(string PaymentIntentId, decimal Amount, string Key)> Refunds { get; } = new();

    public Dictionary<string, GatewayIntent> Intents { get; } = new();

    public bool Fail { get; set; }

    public string PublishableKey => "pk_test_fake";

    public string Currency => "bam";

    public Task<GatewayIntent> CreatePaymentIntentAsync(decimal amount, IDictionary<string, string> metadata, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var id = "pi_fake_" + (Intents.Count + 1);
        var intent = new GatewayIntent(id, "requires_payment_method", id + "_secret", amount, 0m, null, null);
        Intents[id] = intent;
        return Task.FromResult(intent);
    }

    public Task<GatewayIntent> GetPaymentIntentAsync(string paymentIntentId, CancellationToken cancellationToken = default)
        => Task.FromResult(Intents[paymentIntentId]);

    /// <summary>Simulates the customer paying in the Payment Sheet.</summary>
    public GatewayIntent Pay(string paymentIntentId, decimal? amountReceived = null)
    {
        var intent = Intents[paymentIntentId];
        intent = intent with { Status = GatewayIntent.Succeeded, AmountReceived = amountReceived ?? intent.Amount, ChargeId = "ch_" + paymentIntentId };
        Intents[paymentIntentId] = intent;
        return intent;
    }

    public Task<GatewayRefund> RefundAsync(string paymentIntentId, decimal amount, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        if (Fail)
        {
            throw new ClientException("Povrat novca nije uspio (test).");
        }

        Refunds.Add((paymentIntentId, amount, idempotencyKey));
        return Task.FromResult(new GatewayRefund("re_test_" + Refunds.Count, "pending"));
    }

    /// <summary>Test webhook format: "type|paymentIntentId"; the only valid signature is "valid".</summary>
    public GatewayWebhookEvent ParseWebhook(string json, string? signature)
    {
        if (signature != "valid")
        {
            throw new ClientException("Neispravan Stripe potpis.");
        }

        var parts = json.Split('|');
        return parts[0] is GatewayWebhookEvent.ChargeRefunded
            ? new GatewayWebhookEvent(parts[0], null, parts[1], null, null)
            : new GatewayWebhookEvent(parts[0], Intents[parts[1]], null, null, null);
    }
}

public class FakePublisher : IMessagePublisher
{
    public List<object> Messages { get; } = new();

    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        Messages.Add(message);
        return Task.CompletedTask;
    }
}

public class FakeRealtimeNotifier : IRealtimeNotifier
{
    public List<(int UserId, NotificationResponse Notification)> Notifications { get; } = new();

    public List<ReservationStatusChangedEvent> StatusChanges { get; } = new();

    public List<ParkingAvailabilityChangedEvent> Availability { get; } = new();

    public List<AdminDashboardChangedEvent> Dashboard { get; } = new();

    public Task NotificationAsync(int userId, NotificationResponse notification, CancellationToken cancellationToken = default)
    {
        Notifications.Add((userId, notification));
        return Task.CompletedTask;
    }

    public Task ReservationStatusChangedAsync(ReservationStatusChangedEvent change, CancellationToken cancellationToken = default)
    {
        StatusChanges.Add(change);
        return Task.CompletedTask;
    }

    public Task ParkingAvailabilityChangedAsync(ParkingAvailabilityChangedEvent change, CancellationToken cancellationToken = default)
    {
        Availability.Add(change);
        return Task.CompletedTask;
    }

    public Task AdminDashboardChangedAsync(AdminDashboardChangedEvent change, CancellationToken cancellationToken = default)
    {
        Dashboard.Add(change);
        return Task.CompletedTask;
    }
}
