using FluentValidation;

namespace ParkNow.Services.Validators;

public static class PasswordRules
{
    public const int MinLength = 8;
    public const int MaxLength = 100;

    /// <summary>
    /// New passwords: 8 to 100 characters with at least one letter and one digit.
    /// </summary>
    public static IRuleBuilderOptions<T, string?> StrongPassword<T>(this IRuleBuilder<T, string?> rule)
    {
        return rule
            .NotEmpty().WithMessage("Lozinka je obavezna.")
            .MinimumLength(MinLength).WithMessage($"Lozinka mora imati najmanje {MinLength} znakova.")
            .MaximumLength(MaxLength).WithMessage($"Lozinka može imati najviše {MaxLength} znakova.")
            .Must(p => p != null && p.Any(char.IsLetter) && p.Any(char.IsDigit))
            .WithMessage("Lozinka mora sadržavati barem jedno slovo i jedan broj.");
    }
}
