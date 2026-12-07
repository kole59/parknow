using Microsoft.Extensions.DependencyInjection;
using ParkNow.Model.Enums;

namespace ParkNow.Services.ReservationStateMachine;

/// <summary>Returns the state object for a status code; null means a reservation that does not exist yet.</summary>
public class ReservationStateFactory
{
    private readonly IServiceProvider _serviceProvider;

    public ReservationStateFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public BaseReservationState Get(ReservationStatusCode? code) => code switch
    {
        null => _serviceProvider.GetRequiredService<InitialReservationState>(),
        ReservationStatusCode.Pending => _serviceProvider.GetRequiredService<PendingReservationState>(),
        ReservationStatusCode.Confirmed => _serviceProvider.GetRequiredService<ConfirmedReservationState>(),
        ReservationStatusCode.Completed => _serviceProvider.GetRequiredService<CompletedReservationState>(),
        ReservationStatusCode.Cancelled => _serviceProvider.GetRequiredService<CancelledReservationState>(),
        _ => throw new ArgumentOutOfRangeException(nameof(code), code, null)
    };

    public static void Register(IServiceCollection services)
    {
        services.AddScoped<ReservationStateDependencies>();
        services.AddScoped<ReservationStateFactory>();
        services.AddScoped<InitialReservationState>();
        services.AddScoped<PendingReservationState>();
        services.AddScoped<ConfirmedReservationState>();
        services.AddScoped<CompletedReservationState>();
        services.AddScoped<CancelledReservationState>();
    }
}
