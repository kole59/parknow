using System.ComponentModel.DataAnnotations;

namespace ParkNow.Services.Database;

public class UserRole
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int RoleId { get; set; }

    public Role Role { get; set; } = null!;

    public DateTime DateAssigned { get; set; }
}
