using System.ComponentModel.DataAnnotations;
using ParkNow.Model.Enums;

namespace ParkNow.Services.Database;

/// <summary>
/// Reference table for reservation statuses. <see cref="Code"/> is fixed and drives the state machine;
/// the admin can change the display name and color.
/// </summary>
public class ReservationStatus
{
    [Key]
    public int Id { get; set; }

    public ReservationStatusCode Code { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(7)]
    public string ColorHex { get; set; } = "#9E9E9E";
}
