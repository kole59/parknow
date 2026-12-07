using Mapster;
using ParkNow.Model.Requests;
using ParkNow.Model.Responses;
using ParkNow.Services.Database;
using ParkNow.Services.Pricing;

namespace ParkNow.Services.Mapping;

/// <summary>
/// All Mapster rules in one place. Called once from Program.cs.
/// </summary>
public static class MappingConfig
{
    public static void Register(TypeAdapterConfig config)
    {
        // Updates are full replacements: a null in the request clears the value (e.g. an optional phone number).
        config.Default.IgnoreNullValues(false);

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
            .Map(d => d.PhoneNumber, s => string.IsNullOrWhiteSpace(s.PhoneNumber) ? null : s.PhoneNumber.Trim());
        config.NewConfig<MyProfileUpdateRequest, User>()
            .Map(d => d.PhoneNumber, s => string.IsNullOrWhiteSpace(s.PhoneNumber) ? null : s.PhoneNumber.Trim());

        // Reference data
        config.NewConfig<Zone, ZoneResponse>()
            .Map(d => d.CityName, s => s.City.Name);
        config.NewConfig<ReservationStatusUpdateRequest, ReservationStatus>()
            .Ignore(d => d.Code);
        config.NewConfig<Favorite, FavoriteResponse>()
            .Map(d => d.ParkingName, s => s.Parking.Name)
            .Map(d => d.ParkingAddress, s => s.Parking.Address)
            .Map(d => d.CityName, s => s.Parking.City.Name);

        // Parkings, spots, tariffs, vehicles
        config.NewConfig<Parking, ParkingResponse>()
            .Map(d => d.CityName, s => s.City.Name)
            .Map(d => d.ZoneName, s => s.Zone.Name)
            .Map(d => d.ZoneColorHex, s => s.Zone.ColorHex)
            .Ignore(d => d.ImageIds);
        config.NewConfig<ParkingSpot, ParkingSpotResponse>()
            .Map(d => d.ParkingName, s => s.Parking.Name)
            .Map(d => d.VehicleTypeName, s => s.VehicleType.Name);
        config.NewConfig<Tariff, TariffResponse>()
            .Map(d => d.ZoneName, s => s.Zone != null ? s.Zone.Name : null)
            .Map(d => d.ParkingName, s => s.Parking != null ? s.Parking.Name : null)
            .Map(d => d.CityId, s => s.Zone != null ? s.Zone.CityId : s.Parking != null ? s.Parking.CityId : 0)
            .Map(d => d.CityName, s => s.Zone != null ? s.Zone.City.Name : s.Parking != null ? s.Parking.City.Name : string.Empty);
        config.NewConfig<Vehicle, VehicleResponse>()
            .Map(d => d.VehicleTypeName, s => s.VehicleType.Name);
        config.NewConfig<VehicleUpsertRequest, Vehicle>()
            .Ignore(d => d.UserId, d => d.IsActive);
        config.NewConfig<ParkingSpotUpdateRequest, ParkingSpot>()
            .Ignore(d => d.ParkingId);
    }
}
