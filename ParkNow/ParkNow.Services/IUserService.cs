using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Model.SearchObjects;

namespace ParkNow.Services;

public interface IUserService : IBaseCRUDService<UserResponse, UserSearch, UserInsertRequest, UserUpdateRequest>
{
    /// <summary>Self-registration; the new account always gets the User role.</summary>
    Task<UserResponse> RegisterAsync(UserRegisterRequest request, CancellationToken cancellationToken = default);

    /// <summary>Checks credentials and account state. Throws UnauthorizedException or ForbiddenException.</summary>
    Task<UserResponse> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default);

    /// <summary>Loads a user that may receive tokens (active and not blocked).</summary>
    Task<UserResponse> GetForTokenAsync(int userId, CancellationToken cancellationToken = default);

    Task<UserResponse> GetMeAsync(CancellationToken cancellationToken = default);

    /// <summary>Reservation count, money spent and the most used parking of the signed-in user.</summary>
    Task<UserStatsResponse> GetMyStatsAsync(CancellationToken cancellationToken = default);

    Task<UserResponse> UpdateMeAsync(MyProfileUpdateRequest request, CancellationToken cancellationToken = default);

    Task ChangeMyPasswordAsync(UserPasswordChangeRequest request, CancellationToken cancellationToken = default);

    Task<UserResponse> SetMyProfileImageAsync(byte[] content, CancellationToken cancellationToken = default);

    Task<UserResponse> RemoveMyProfileImageAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the image bytes and MIME type, or null when the user has no image.</summary>
    Task<(byte[] Content, string MimeType)?> GetProfileImageAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>The user closes their own account after confirming the password.</summary>
    Task DeactivateMeAsync(string password, CancellationToken cancellationToken = default);
}
