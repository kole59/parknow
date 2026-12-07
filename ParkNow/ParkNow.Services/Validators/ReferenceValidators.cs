using FluentValidation;
using ParkNow.Model.Requests;

namespace ParkNow.Services.Validators;

public static class CommonRules
{
    public const string HexColorPattern = "^#[0-9A-Fa-f]{6}$";

    public static IRuleBuilderOptions<T, string> RequiredName<T>(this IRuleBuilder<T, string> rule, string label, int maxLength)
    {
        return rule
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage($"{label} je obavezan.")
            .MaximumLength(maxLength).WithMessage($"{label} može imati najviše {maxLength} znakova.");
    }

    public static IRuleBuilderOptions<T, string> HexColor<T>(this IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Boja je obavezna.")
            .Matches(HexColorPattern).WithMessage("Boja mora biti u formatu #RRGGBB.");
    }
}

public class CityUpsertRequestValidator : AbstractValidator<CityUpsertRequest>
{
    public CityUpsertRequestValidator()
    {
        RuleFor(x => x.Name).RequiredName("Naziv grada", 100);
        RuleFor(x => x.PostalCode)
            .Matches("^[0-9]{5}$").When(x => !string.IsNullOrWhiteSpace(x.PostalCode))
            .WithMessage("Poštanski broj ima 5 cifara.");
    }
}

public class ZoneUpsertRequestValidator : AbstractValidator<ZoneUpsertRequest>
{
    public ZoneUpsertRequestValidator()
    {
        RuleFor(x => x.Name).RequiredName("Naziv zone", 50);
        RuleFor(x => x.Description)
            .MaximumLength(300).WithMessage("Opis može imati najviše 300 znakova.");
        RuleFor(x => x.CityId)
            .GreaterThan(0).WithMessage("Odaberite grad.");
        RuleFor(x => x.ColorHex).HexColor();
    }
}

public class VehicleTypeUpsertRequestValidator : AbstractValidator<VehicleTypeUpsertRequest>
{
    public VehicleTypeUpsertRequestValidator()
    {
        RuleFor(x => x.Name).RequiredName("Naziv tipa vozila", 50);
    }
}

public class ReservationStatusInsertRequestValidator : AbstractValidator<ReservationStatusInsertRequest>
{
    public ReservationStatusInsertRequestValidator()
    {
        RuleFor(x => x.Code)
            .IsInEnum().WithMessage("Sistemski kod statusa nije ispravan.");
        RuleFor(x => x.Name).RequiredName("Naziv statusa", 50);
        RuleFor(x => x.ColorHex).HexColor();
    }
}

public class ReservationStatusUpdateRequestValidator : AbstractValidator<ReservationStatusUpdateRequest>
{
    public ReservationStatusUpdateRequestValidator()
    {
        RuleFor(x => x.Name).RequiredName("Naziv statusa", 50);
        RuleFor(x => x.ColorHex).HexColor();
    }
}

public class SubscriptionPlanUpsertRequestValidator : AbstractValidator<SubscriptionPlanUpsertRequest>
{
    public SubscriptionPlanUpsertRequestValidator()
    {
        RuleFor(x => x.Name).RequiredName("Naziv plana", 50);
        RuleFor(x => x.DurationDays)
            .InclusiveBetween(1, 366).WithMessage("Trajanje mora biti između 1 i 366 dana.");
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Cijena mora biti veća od 0.")
            .LessThanOrEqualTo(10000).WithMessage("Cijena može biti najviše 10.000 KM.")
            .PrecisionScale(18, 2, true).WithMessage("Cijena može imati najviše 2 decimale.");
        RuleFor(x => x.DiscountPercent)
            .InclusiveBetween(0, 100).WithMessage("Popust mora biti između 0 i 100%.");
    }
}

public class FavoriteInsertRequestValidator : AbstractValidator<FavoriteInsertRequest>
{
    public FavoriteInsertRequestValidator()
    {
        RuleFor(x => x.ParkingId)
            .GreaterThan(0).WithMessage("Odaberite parking.");
    }
}
