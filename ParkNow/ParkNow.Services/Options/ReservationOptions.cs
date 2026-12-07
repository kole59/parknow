namespace ParkNow.Services.Options;

/// <summary>
/// Reservation rules, bound from Reservations__* in .env. Defaults match the values documented in the README.
/// </summary>
public class ReservationOptions
{
    public const string SectionName = "Reservations";

    /// <summary>A reservation can start at the earliest this many minutes from now.</summary>
    public int MinLeadMinutes { get; set; } = 5;

    public int MinDurationMinutes { get; set; } = 30;

    public int MaxDurationDays { get; set; } = 7;

    public int MaxAdvanceDays { get; set; } = 90;

    /// <summary>Time to pay a new reservation before it expires and the spot is released.</summary>
    public int PaymentDeadlineMinutes { get; set; } = 15;

    /// <summary>Days after a completed reservation during which the user can write a review.</summary>
    public int ReviewWindowDays { get; set; } = 7;

    /// <summary>The "ending soon" notification is sent this many minutes before the end.</summary>
    public int EndingSoonMinutes { get; set; } = 15;

    /// <summary>How often ReservationLifecycleService looks for expired, finished and ending reservations.</summary>
    public int LifecycleIntervalSeconds { get; set; } = 60;
}
