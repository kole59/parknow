using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

/// <summary>
/// Access token id (jti) invalidated on logout, kept until the token would expire anyway.
/// </summary>
public class RevokedAccessToken
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string Jti { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
