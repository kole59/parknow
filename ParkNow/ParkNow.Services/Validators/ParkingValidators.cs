using System.Text.RegularExpressions;
using FluentValidation;
using ParkNow.Model.Requests;

namespace ParkNow.Services.Validators;

public static class BosniaBounds
{
    public const double MinLatitude = 42.4;
    public const double MaxLatitude = 45.4;
    public const double MinLongitude = 15.6;
    public const double MaxLongitude = 19.8;
}

public class ParkingUpsertRequestValidator : AbstractValidator<ParkingUpsertRequest>
{
    public ParkingUpsertRequestValidator()
    {
        RuleFor(x => x.Name).RequiredName("Naziv parkinga", 100);
        RuleFor(x => x.Address)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Adresa je obavezna.")
            .MaximumLength(200).WithMessage("Adresa može imati najviše 200 znakova.");
        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Opis može imati najviše 1000 znakova.");
        RuleFor(x => x.Latitude)
            .InclusiveBetween(BosniaBounds.MinLatitude, BosniaBounds.MaxLatitude)
            .WithMessage("Lokacija mora biti u Bosni i Hercegovini (geografska širina).");
        RuleFor(x => x.Longitude)
            .InclusiveBetween(BosniaBounds.MinLongitude, BosniaBounds.MaxLongitude)
            .WithMessage("Lokacija mora biti u Bosni i Hercegovini (geografska dužina).");
        RuleFor(x => x.CityId).GreaterThan(0).WithMessage("Odaberite grad.");
        RuleFor(x => x.ZoneId).GreaterThan(0).WithMessage("Odaberite zonu.");
        RuleFor(x => x.BaseHourlyRate)
            .InclusiveBetween(0, 100).WithMessage("Satnica mora biti između 0 i 100 KM.")
            .PrecisionScale(18, 2, true).WithMessage("Satnica može imati najviše 2 decimale.");
        RuleFor(x => x.DailyMaxPrice)
            .GreaterThanOrEqualTo(x => x.BaseHourlyRate).When(x => x.DailyMaxPrice.HasValue)
            .WithMessage("Dnevni maksimum ne može biti manji od satnice.")
            .LessThanOrEqualTo(1000).When(x => x.DailyMaxPrice.HasValue)
            .WithMessage("Dnevni maksimum može biti najviše 1000 KM.");
        RuleFor(x => x)
            .Must(x => x.OpenFrom.HasValue == x.OpenTo.HasValue)
            .WithName("OpenTo")
            .WithMessage("Unesite i početak i kraj radnog vremena, ili ostavite oba prazna za 0-24.");
        RuleFor(x => x.OpenTo)
            .NotEqual(x => x.OpenFrom).When(x => x.OpenFrom.HasValue)
            .WithMessage("Početak i kraj radnog vremena ne mogu biti isti; za 0-24 ostavite polja prazna.");
    }
}

public class ParkingSpotInsertRequestValidator : AbstractValidator<ParkingSpotInsertRequest>
{
    public ParkingSpotInsertRequestValidator()
    {
        RuleFor(x => x.ParkingId).GreaterThan(0).WithMessage("Odaberite parking.");
        RuleFor(x => x.Label).SpotLabel();
        RuleFor(x => x.VehicleTypeId).GreaterThan(0).WithMessage("Odaberite tip vozila.");
    }
}

public class ParkingSpotUpdateRequestValidator : AbstractValidator<ParkingSpotUpdateRequest>
{
    public ParkingSpotUpdateRequestValidator()
    {
        RuleFor(x => x.Label).SpotLabel();
        RuleFor(x => x.VehicleTypeId).GreaterThan(0).WithMessage("Odaberite tip vozila.");
    }
}

public class ParkingSpotGenerateRequestValidator : AbstractValidator<ParkingSpotGenerateRequest>
{
    public ParkingSpotGenerateRequestValidator()
    {
        RuleFor(x => x.ParkingId).GreaterThan(0).WithMessage("Odaberite parking.");
        RuleFor(x => x.Prefix)
            .Matches("^[A-Za-z0-9-]{0,5}$").WithMessage("Prefiks ima najviše 5 znakova (slova, brojevi, crtica).");
        RuleFor(x => x.StartNumber)
            .InclusiveBetween(0, 9999).WithMessage("Početni broj mora biti između 0 i 9999.");
        RuleFor(x => x.Count)
            .InclusiveBetween(1, 200).WithMessage("Odjednom se može dodati 1 do 200 mjesta.");
        RuleFor(x => x)
            .Must(x => (x.Prefix?.Length ?? 0) + Math.Max(2, (x.StartNumber + x.Count - 1).ToString().Length) <= 10)
            .WithName("Prefix").WithMessage("Oznaka mjesta može imati najviše 10 znakova.");
        RuleFor(x => x.VehicleTypeId).GreaterThan(0).WithMessage("Odaberite tip vozila.");
    }
}

public class TariffUpsertRequestValidator : AbstractValidator<TariffUpsertRequest>
{
    public TariffUpsertRequestValidator()
    {
        RuleFor(x => x.Name).RequiredName("Naziv tarife", 50);
        RuleFor(x => x)
            .Must(x => x.ZoneId.HasValue ^ x.ParkingId.HasValue)
            .WithName("ZoneId").WithMessage("Tarifa se vezuje ili za zonu ili za parking (tačno jedno).");
        RuleFor(x => x.DayType).IsInEnum().WithMessage("Odaberite tip dana.");
        RuleFor(x => x.HourlyRate)
            .InclusiveBetween(0, 100).WithMessage("Satnica mora biti između 0 i 100 KM.")
            .PrecisionScale(18, 2, true).WithMessage("Satnica može imati najviše 2 decimale.");
        RuleFor(x => x.ValidTo)
            .GreaterThan(x => x.ValidFrom).When(x => x.ValidTo.HasValue)
            .WithMessage("Kraj važenja mora biti nakon početka.");
    }
}

public static partial class VehicleRules
{
    [GeneratedRegex("^[AEJKMOT][0-9]{2}-[AEJKMOT]-[0-9]{3}$")]
    public static partial Regex BosnianPlate();
}

public class VehicleUpsertRequestValidator : AbstractValidator<VehicleUpsertRequest>
{
    public VehicleUpsertRequestValidator()
    {
        RuleFor(x => x.VehicleTypeId).GreaterThan(0).WithMessage("Odaberite tip vozila.");
        RuleFor(x => x.LicensePlate)
            .NotEmpty().WithMessage("Registarska oznaka je obavezna.")
            .Must(p => VehicleRules.BosnianPlate().IsMatch(p.Trim().ToUpperInvariant()))
            .WithMessage("Registarska oznaka mora biti u formatu A12-K-345 (slova A, E, J, K, M, O, T).");
        RuleFor(x => x.Color).RequiredName("Boja vozila", 30);
        RuleFor(x => x.Nickname)
            .MaximumLength(50).WithMessage("Naziv vozila može imati najviše 50 znakova.");
    }
}

internal static class SpotRules
{
    public static IRuleBuilderOptions<T, string> SpotLabel<T>(this IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Oznaka mjesta je obavezna.")
            .Matches("^[A-Za-z0-9-]{1,10}$").WithMessage("Oznaka mjesta ima 1 do 10 znakova (slova, brojevi, crtica).");
    }
}
