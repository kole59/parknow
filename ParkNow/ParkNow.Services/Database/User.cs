using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class User : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string PasswordSalt { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    public byte[]? ProfileImage { get; set; }

    [MaxLength(50)]
    public string? ProfileImageMimeType { get; set; }

    public int? CityId { get; set; }

    public City? City { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsBlocked { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
