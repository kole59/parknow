using System.ComponentModel.DataAnnotations;
using ParkNow.Model.Enums;

namespace ParkNow.Services.Database;

public class Notification : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Body { get; set; } = string.Empty;

    public NotificationType Type { get; set; }

    public bool IsRead { get; set; }

    public int? ReservationId { get; set; }

    public Reservation? Reservation { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReadAt { get; set; }
}
