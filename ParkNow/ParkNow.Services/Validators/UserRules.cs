using System.Text.RegularExpressions;
using FluentValidation;

namespace ParkNow.Services.Validators;

/// <summary>
/// Field rules shared by every user form (register, admin insert/update, my profile).
/// Lengths match the database columns.
/// </summary>
public static partial class UserRules
{
    [GeneratedRegex(@"^\+?[0-9 /-]{6,20}$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[a-zA-Z0-9._-]{3,50}$")]
    private static partial Regex UsernameRegex();

    public static IRuleBuilderOptions<T, string> PersonName<T>(this IRuleBuilder<T, string> rule, string label)
    {
        return rule
            .NotEmpty().WithMessage($"{label} je obavezno.")
            .MaximumLength(50).WithMessage($"{label} može imati najviše 50 znakova.");
    }

    public static IRuleBuilderOptions<T, string> UserEmail<T>(this IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("E-mail je obavezan.")
            .MaximumLength(100).WithMessage("E-mail može imati najviše 100 znakova.")
            .EmailAddress().WithMessage("E-mail nije ispravan.");
    }

    public static IRuleBuilderOptions<T, string> Username<T>(this IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Korisničko ime je obavezno.")
            .Matches(UsernameRegex())
            .WithMessage("Korisničko ime ima 3 do 50 znakova: slova, brojevi, tačka, crtica ili donja crta.");
    }

    public static IRuleBuilderOptions<T, string?> Phone<T>(this IRuleBuilder<T, string?> rule)
    {
        return rule
            .Must(p => string.IsNullOrWhiteSpace(p) || PhoneRegex().IsMatch(p))
            .WithMessage("Broj telefona nije ispravan (npr. +387 61 123 456).");
    }
}
