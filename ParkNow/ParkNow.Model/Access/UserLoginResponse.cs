using ParkNow.Model.Responses;

namespace ParkNow.Model.Access;

public class UserLoginResponse
{
    public string AccessToken { get; set; } = string.Empty;

    public DateTime AccessTokenExpiresAt { get; set; }

    public string RefreshToken { get; set; } = string.Empty;

    public DateTime RefreshTokenExpiresAt { get; set; }

    public UserResponse User { get; set; } = null!;
}
