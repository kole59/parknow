using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

/// <summary>
/// One review per user and parking, allowed only after a completed reservation.
/// </summary>
public class Review : IHasCreatedAt, IHasUpdatedAt
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int ParkingId { get; set; }

    public Parking Parking { get; set; } = null!;

    public int ReservationId { get; set; }

    public Reservation Reservation { get; set; } = null!;

    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
