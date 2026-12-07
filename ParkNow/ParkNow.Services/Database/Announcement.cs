using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

/// <summary>
/// News published by the admin (new parking, price changes), optionally for one city.
/// </summary>
public class Announcement
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string Content { get; set; } = string.Empty;

    public byte[]? Image { get; set; }

    [MaxLength(50)]
    public string? ImageMimeType { get; set; }

    public int? CityId { get; set; }

    public City? City { get; set; }

    public DateTime PublishedAt { get; set; }

    public int CreatedByUserId { get; set; }

    public User CreatedByUser { get; set; } = null!;
}
