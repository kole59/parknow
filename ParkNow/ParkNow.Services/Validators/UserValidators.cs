using FluentValidation;
using ParkNow.Model.Access;
using ParkNow.Model.Requests;

namespace ParkNow.Services.Validators;

public class UserRegisterRequestValidator : AbstractValidator<UserRegisterRequest>
{
    public UserRegisterRequestValidator()
    {
        RuleFor(x => x.FirstName).PersonName("Ime");
        RuleFor(x => x.LastName).PersonName("Prezime");
        RuleFor(x => x.Email).UserEmail();
        RuleFor(x => x.Username).Username();
        RuleFor(x => x.PhoneNumber).Phone();
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.PasswordConfirmation)
            .Equal(x => x.Password).WithMessage("Lozinke se ne podudaraju.");
    }
}

public class UserInsertRequestValidator : AbstractValidator<UserInsertRequest>
{
    public UserInsertRequestValidator()
    {
        RuleFor(x => x.FirstName).PersonName("Ime");
        RuleFor(x => x.LastName).PersonName("Prezime");
        RuleFor(x => x.Email).UserEmail();
        RuleFor(x => x.Username).Username();
        RuleFor(x => x.PhoneNumber).Phone();
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.PasswordConfirmation)
            .Equal(x => x.Password).WithMessage("Lozinke se ne podudaraju.");
        RuleFor(x => x.RoleIds)
            .NotEmpty().WithMessage("Odaberite barem jednu ulogu.");
    }
}

public class UserUpdateRequestValidator : AbstractValidator<UserUpdateRequest>
{
    public UserUpdateRequestValidator()
    {
        RuleFor(x => x.FirstName).PersonName("Ime");
        RuleFor(x => x.LastName).PersonName("Prezime");
        RuleFor(x => x.Email).UserEmail();
        RuleFor(x => x.PhoneNumber).Phone();
        RuleFor(x => x.RoleIds)
            .NotEmpty().WithMessage("Odaberite barem jednu ulogu.");

        When(x => x.ChangePassword, () =>
        {
            RuleFor(x => x.Password).StrongPassword();
            RuleFor(x => x.PasswordConfirmation)
                .Equal(x => x.Password).WithMessage("Lozinke se ne podudaraju.");
        });
    }
}

public class MyProfileUpdateRequestValidator : AbstractValidator<MyProfileUpdateRequest>
{
    public MyProfileUpdateRequestValidator()
    {
        RuleFor(x => x.FirstName).PersonName("Ime");
        RuleFor(x => x.LastName).PersonName("Prezime");
        RuleFor(x => x.Email).UserEmail();
        RuleFor(x => x.PhoneNumber).Phone();
    }
}

public class UserPasswordChangeRequestValidator : AbstractValidator<UserPasswordChangeRequest>
{
    public UserPasswordChangeRequestValidator()
    {
        RuleFor(x => x.OldPassword)
            .NotEmpty().WithMessage("Unesite trenutnu lozinku.");
        RuleFor(x => x.NewPassword).StrongPassword();
        RuleFor(x => x.NewPassword)
            .NotEqual(x => x.OldPassword).WithMessage("Nova lozinka mora biti različita od trenutne.");
        RuleFor(x => x.PasswordConfirmation)
            .Equal(x => x.NewPassword).WithMessage("Lozinke se ne podudaraju.");
    }
}

public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordRequestValidator()
    {
        RuleFor(x => x.Email).UserEmail();
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Unesite kod iz e-maila.")
            .Matches("^[0-9]{6}$").WithMessage("Kod ima 6 cifara.");
        RuleFor(x => x.NewPassword).StrongPassword();
        RuleFor(x => x.PasswordConfirmation)
            .Equal(x => x.NewPassword).WithMessage("Lozinke se ne podudaraju.");
    }
}

public class UserLoginRequestValidator : AbstractValidator<UserLoginRequest>
{
    public UserLoginRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Unesite korisničko ime.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Unesite lozinku.");
        RuleFor(x => x.Client)
            .Must(c => c == null || c is "desktop" or "mobile")
            .WithMessage("Client mora biti 'desktop' ili 'mobile'.");
    }
}
