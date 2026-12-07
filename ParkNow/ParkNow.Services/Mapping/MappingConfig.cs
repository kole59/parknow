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

        // Reservations, promo codes, events
        config.NewConfig<Reservation, ReservationResponse>()
            .Map(d => d.UserFullName, s => s.User.FirstName + " " + s.User.LastName)
            .Map(d => d.ParkingId, s => s.ParkingSpot.ParkingId)
            .Map(d => d.ParkingName, s => s.ParkingSpot.Parking.Name)
            .Map(d => d.ParkingAddress, s => s.ParkingSpot.Parking.Address)
            .Map(d => d.CityName, s => s.ParkingSpot.Parking.City.Name)
            .Map(d => d.ZoneName, s => s.ParkingSpot.Parking.Zone.Name)
            .Map(d => d.SpotLabel, s => s.ParkingSpot.Label)
            .Map(d => d.LicensePlate, s => s.Vehicle.LicensePlate)
            .Map(d => d.VehicleTypeName, s => s.Vehicle.VehicleType.Name)
            .Map(d => d.StatusCode, s => s.Status.Code)
            .Map(d => d.StatusName, s => s.Status.Name)
            .Map(d => d.StatusColorHex, s => s.Status.ColorHex)
            .Map(d => d.EventName, s => s.Event != null ? s.Event.Name : null)
            .Map(d => d.PromoCode, s => s.PromoCode != null ? s.PromoCode.Code : null)
            .Ignore(d => d.AllowedActions, d => d.AuditLog, d => d.CancelRefundPreview);
        config.NewConfig<PromoCodeUpsertRequest, PromoCode>()
            .Ignore(d => d.UsedCount)
            .Map(d => d.Code, s => s.Code.Trim().ToUpperInvariant());
        config.NewConfig<Event, EventResponse>()
            .Map(d => d.ParkingName, s => s.Parking.Name)
            .Map(d => d.CityName, s => s.Parking.City.Name)
            .Map(d => d.HasImage, s => s.Image != null && s.Image.Length > 0);
        config.NewConfig<EventUpsertRequest, Event>()
            .Ignore(d => d.Image, d => d.ImageMimeType, d => d.CreatedAt);

        // Payments and subscriptions
        config.NewConfig<Payment, PaymentResponse>()
            .Map(d => d.UserFullName, s => s.User.FirstName + " " + s.User.LastName)
            .Map(d => d.ReservationCode, s => s.Reservation != null ? s.Reservation.Code : null)
            .Map(d => d.ReservationStatus, s => s.Reservation != null ? s.Reservation.Status.Code : (ParkNow.Model.Enums.ReservationStatusCode?)null)
            .Map(d => d.SubscriptionStatus, s => s.Subscription != null ? s.Subscription.Status : (ParkNow.Model.Enums.SubscriptionStatus?)null)
            .Ignore(d => d.AmountRefunded);
        config.NewConfig<Subscription, SubscriptionResponse>()
            .Map(d => d.UserFullName, s => s.User.FirstName + " " + s.User.LastName)
            .Map(d => d.PlanName, s => s.SubscriptionPlan.Name)
            .Map(d => d.DurationDays, s => s.SubscriptionPlan.DurationDays)
            .Map(d => d.ParkingName, s => s.Parking != null ? s.Parking.Name : null)
            .Map(d => d.ZoneName, s => s.Zone != null ? s.Zone.Name : null)
            .Map(d => d.CityName, s => s.Parking != null ? s.Parking.City.Name : s.Zone != null ? s.Zone.City.Name : string.Empty)
            .Ignore(d => d.CanPay, d => d.CanRenew);

        // Notifications and announcements
        config.NewConfig<Review, ReviewResponse>()
            .Map(d => d.UserDisplayName, s => s.User.FirstName + " " + (s.User.LastName.Length > 0 ? s.User.LastName.Substring(0, 1) + "." : ""))
            .Map(d => d.ParkingName, s => s.Parking.Name);
        config.NewConfig<Announcement, AnnouncementResponse>()
            .Map(d => d.CityName, s => s.City != null ? s.City.Name : null)
            .Map(d => d.CreatedByName, s => s.CreatedByUser.FirstName + " " + s.CreatedByUser.LastName)
            .Map(d => d.HasImage, s => s.Image != null && s.Image.Length > 0);
        config.NewConfig<AnnouncementUpsertRequest, Announcement>()
            .Ignore(d => d.Image, d => d.ImageMimeType, d => d.PublishedAt, d => d.CreatedByUserId);
    }
}
