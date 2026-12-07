using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class ParkingImage : IHasCreatedAt
{
    [Key]
    public int Id { get; set; }

    public int ParkingId { get; set; }

    public Parking Parking { get; set; } = null!;

    public byte[] Content { get; set; } = Array.Empty<byte>();

    [Required]
    [MaxLength(50)]
    public string MimeType { get; set; } = string.Empty;

    public bool IsCover { get; set; }

    public DateTime CreatedAt { get; set; }
}
