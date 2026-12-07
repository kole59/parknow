using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class ParkingSpot
{
    [Key]
    public int Id { get; set; }

    public int ParkingId { get; set; }

    public Parking Parking { get; set; } = null!;

    [Required]
    [MaxLength(10)]
    public string Label { get; set; } = string.Empty;

    public int VehicleTypeId { get; set; }

    public VehicleType VehicleType { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
