using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

/// <summary>
/// Password reset code stored only as a hash, valid for a limited time and usable once.
/// </summary>
public class PasswordResetToken : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string CodeHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime? UsedAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
