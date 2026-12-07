using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class Vehicle : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int VehicleTypeId { get; set; }

    public VehicleType VehicleType { get; set; } = null!;

    [Required]
    [MaxLength(12)]
    public string LicensePlate { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Color { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Nickname { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
}
