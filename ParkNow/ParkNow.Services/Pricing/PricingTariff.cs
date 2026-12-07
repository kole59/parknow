using ParkNow.Model.Enums;

namespace ParkNow.Services.Pricing;

/// <summary>
/// Tariff data the calculator needs, independent of EF entities so the calculation can be unit-tested.
/// </summary>
public record PricingTariff(string Name, DayType DayType, TimeRange Window, decimal HourlyRate, bool IsParkingSpecific);

/// <summary>
/// Everything needed to price a stay on one parking.
/// </summary>
public record PricingContext(
    decimal BaseHourlyRate,
    decimal? DailyMaxPrice,
    IReadOnlyList<PricingTariff> Tariffs,
    decimal? EventHourlyRate = null,
    string? EventName = null);
