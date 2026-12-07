using Mapster;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Services.Database;

namespace ParkNow.Services.Mapping;

/// <summary>
/// All Mapster rules in one place. Called once from Program.cs.
/// </summary>
public static class MappingConfig
{
    public static void Register(TypeAdapterConfig config)
    {
        config.Default.IgnoreNullValues(true);

        config.NewConfig<User, UserResponse>()
            .Map(d => d.CityName, s => s.City != null ? s.City.Name : null)
            .Map(d => d.HasProfileImage, s => s.ProfileImage != null && s.ProfileImage.Length > 0)
            .Map(d => d.Roles, s => s.UserRoles.Select(ur => ur.Role));

        // Password, roles and image are handled explicitly by UserService, never mapped from a request.
        config.NewConfig<UserRegisterRequest, User>()
            .Ignore(d => d.PasswordHash, d => d.PasswordSalt);
        config.NewConfig<UserInsertRequest, User>()
            .Ignore(d => d.PasswordHash, d => d.PasswordSalt, d => d.UserRoles);
        config.NewConfig<UserUpdateRequest, User>()
            .Ignore(d => d.PasswordHash, d => d.PasswordSalt, d => d.UserRoles, d => d.Username)
            .IgnoreNullValues(false)
            .Map(d => d.PhoneNumber, s => string.IsNullOrWhiteSpace(s.PhoneNumber) ? null : s.PhoneNumber.Trim());
        config.NewConfig<MyProfileUpdateRequest, User>()
            .IgnoreNullValues(false)
            .Map(d => d.PhoneNumber, s => string.IsNullOrWhiteSpace(s.PhoneNumber) ? null : s.PhoneNumber.Trim());
    }
}
