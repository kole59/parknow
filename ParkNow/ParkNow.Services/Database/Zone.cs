using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class Zone
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public int CityId { get; set; }

    public City City { get; set; } = null!;

    [Required]
    [MaxLength(7)]
    public string ColorHex { get; set; } = "#1565C0";

    public ICollection<Parking> Parkings { get; set; } = new List<Parking>();

    public ICollection<Tariff> Tariffs { get; set; } = new List<Tariff>();
}
