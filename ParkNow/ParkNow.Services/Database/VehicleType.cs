using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class VehicleType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}
