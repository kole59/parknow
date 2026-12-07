namespace ParkNow.Model.Responses;

/// <summary>
/// User without password data. The profile image is served separately by GET /Users/{id}/ProfileImage.
/// </summary>
public class UserResponse : IDeletableResponse
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public int? CityId { get; set; }

    public string? CityName { get; set; }

    public bool HasProfileImage { get; set; }

    public bool IsActive { get; set; }

    public bool IsBlocked { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public List<RoleResponse> Roles { get; set; } = new();

    public bool CanDelete { get; set; }

    public string? DeleteBlockedReason { get; set; }
}
