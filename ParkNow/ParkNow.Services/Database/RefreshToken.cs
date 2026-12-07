using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

/// <summary>
/// Refresh token stored only as a hash; revoked on logout.
/// </summary>
public class RefreshToken : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
