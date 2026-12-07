using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

/// <summary>
/// Immutable history of reservation status changes. ChangedByUserId null means the system made the change.
/// </summary>
public class ReservationAuditLog
{
    [Key]
    public int Id { get; set; }

    public int ReservationId { get; set; }

    public Reservation Reservation { get; set; } = null!;

    public int? FromStatusId { get; set; }

    public ReservationStatus? FromStatus { get; set; }

    public int ToStatusId { get; set; }

    public ReservationStatus ToStatus { get; set; } = null!;

    public int? ChangedByUserId { get; set; }

    public User? ChangedByUser { get; set; }

    public DateTime ChangedAt { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }
}
