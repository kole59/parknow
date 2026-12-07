using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class City
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(10)]
    public string? PostalCode { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Zone> Zones { get; set; } = new List<Zone>();

    public ICollection<Parking> Parkings { get; set; } = new List<Parking>();
}
