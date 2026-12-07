using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class Favorite : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int ParkingId { get; set; }

    public Parking Parking { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
