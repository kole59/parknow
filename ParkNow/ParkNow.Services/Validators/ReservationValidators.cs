using FluentValidation;
using ParkNow.Model.Enums;
using ParkNow.Model.Requests;

namespace ParkNow.Services.Validators;

public class ReservationInsertRequestValidator : AbstractValidator<ReservationInsertRequest>
{
    public ReservationInsertRequestValidator()
    {
        RuleFor(x => x.ParkingSpotId).GreaterThan(0).WithMessage("Odaberite parking mjesto.");
        RuleFor(x => x.VehicleId).GreaterThan(0).WithMessage("Odaberite vozilo.");
        RuleFor(x => x.StartTime).NotEmpty().WithMessage("Unesite vrijeme dolaska.");
        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("Unesite vrijeme odlaska.")
            .GreaterThan(x => x.StartTime).WithMessage("Vrijeme odlaska mora biti nakon vremena dolaska.");
        RuleFor(x => x.PromoCode).MaximumLength(30).WithMessage("Promo kod može imati najviše 30 znakova.");
    }
}

public class ReservationQuoteRequestValidator : AbstractValidator<ReservationQuoteRequest>
{
    public ReservationQuoteRequestValidator()
    {
        RuleFor(x => x.ParkingId).GreaterThan(0).WithMessage("Odaberite parking.");
        RuleFor(x => x.StartTime).NotEmpty().WithMessage("Unesite vrijeme dolaska.");
        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("Unesite vrijeme odlaska.")
            .GreaterThan(x => x.StartTime).WithMessage("Vrijeme odlaska mora biti nakon vremena dolaska.");
        RuleFor(x => x.PromoCode).MaximumLength(30).WithMessage("Promo kod može imati najviše 30 znakova.");
    }
}

public class PromoCodeUpsertRequestValidator : AbstractValidator<PromoCodeUpsertRequest>
{
    public PromoCodeUpsertRequestValidator()
    {
        RuleFor(x => x.Code)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Kod je obavezan.")
            .Matches("^[A-Za-z0-9]{3,30}$").WithMessage("Kod može imati 3 do 30 slova i brojeva, bez razmaka.");
        RuleFor(x => x.Description).MaximumLength(300).WithMessage("Opis može imati najviše 300 znakova.");
        RuleFor(x => x.DiscountType).IsInEnum().WithMessage("Odaberite tip popusta.");
        RuleFor(x => x.DiscountValue)
            .GreaterThan(0).WithMessage("Vrijednost popusta mora biti veća od 0.")
            .PrecisionScale(18, 2, true).WithMessage("Vrijednost može imati najviše 2 decimale.");
        RuleFor(x => x.DiscountValue)
            .LessThanOrEqualTo(100).When(x => x.DiscountType == DiscountType.Percentage)
            .WithMessage("Procenat popusta može biti najviše 100.");
        RuleFor(x => x.DiscountValue)
            .LessThanOrEqualTo(1000).When(x => x.DiscountType == DiscountType.FixedAmount)
            .WithMessage("Popust može biti najviše 1000 KM.");
        RuleFor(x => x.ValidTo).GreaterThan(x => x.ValidFrom).WithMessage("Kraj važenja mora biti nakon početka.");
        RuleFor(x => x.MaxUses).GreaterThan(0).When(x => x.MaxUses.HasValue).WithMessage("Najveći broj korištenja mora biti veći od 0.");
        RuleFor(x => x.MinReservationAmount)
            .GreaterThanOrEqualTo(0).When(x => x.MinReservationAmount.HasValue)
            .WithMessage("Minimalan iznos ne može biti negativan.");
    }
}

public class EventUpsertRequestValidator : AbstractValidator<EventUpsertRequest>
{
    public EventUpsertRequestValidator()
    {
        RuleFor(x => x.Name).RequiredName("Naziv događaja", 100);
        RuleFor(x => x.Description).MaximumLength(1000).WithMessage("Opis može imati najviše 1000 znakova.");
        RuleFor(x => x.ParkingId).GreaterThan(0).WithMessage("Odaberite parking.");
        RuleFor(x => x.StartTime).NotEmpty().WithMessage("Unesite početak događaja.");
        RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime).WithMessage("Kraj događaja mora biti nakon početka.");
        RuleFor(x => x.EndTime - x.StartTime).LessThanOrEqualTo(TimeSpan.FromDays(14)).WithMessage("Događaj može trajati najviše 14 dana.")
            .OverridePropertyName(nameof(EventUpsertRequest.EndTime));
        RuleFor(x => x.ReservedSpotsCount).GreaterThanOrEqualTo(0).WithMessage("Broj rezervisanih mjesta ne može biti negativan.");
        RuleFor(x => x.SpecialHourlyRate)
            .InclusiveBetween(0, 100).When(x => x.SpecialHourlyRate.HasValue).WithMessage("Posebna satnica mora biti između 0 i 100 KM.");
    }
}

public class AnnouncementUpsertRequestValidator : AbstractValidator<AnnouncementUpsertRequest>
{
    public AnnouncementUpsertRequestValidator()
    {
        RuleFor(x => x.Title).RequiredName("Naslov", 100);
        RuleFor(x => x.Content)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Tekst obavijesti je obavezan.")
            .MaximumLength(4000).WithMessage("Tekst može imati najviše 4000 znakova.");
    }
}

public static class ReviewRules
{
    public const int MaxCommentLength = 1000;

    public static IRuleBuilderOptions<T, int> Stars<T>(this IRuleBuilder<T, int> rule)
        => rule.InclusiveBetween(1, 5).WithMessage("Ocjena mora biti od 1 do 5.");

    public static IRuleBuilderOptions<T, string?> ReviewComment<T>(this IRuleBuilder<T, string?> rule)
        => rule.MaximumLength(MaxCommentLength).WithMessage($"Komentar može imati najviše {MaxCommentLength} znakova.");
}

public class ReviewInsertRequestValidator : AbstractValidator<ReviewInsertRequest>
{
    public ReviewInsertRequestValidator()
    {
        RuleFor(x => x.ReservationId).GreaterThan(0).WithMessage("Odaberite rezervaciju.");
        RuleFor(x => x.Rating).Stars();
        RuleFor(x => x.Comment).ReviewComment();
    }
}

public class ReviewUpdateRequestValidator : AbstractValidator<ReviewUpdateRequest>
{
    public ReviewUpdateRequestValidator()
    {
        RuleFor(x => x.Rating).Stars();
        RuleFor(x => x.Comment).ReviewComment();
    }
}
