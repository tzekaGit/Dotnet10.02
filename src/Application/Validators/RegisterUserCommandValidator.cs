using Dotnet10.Application.Commands.Create;
using Dotnet10.Application.Common.Validation.Rules;
using Dotnet10.Application.Helpers;


namespace Dotnet10.Application.Validators;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        this.AddValidationRules(x => x.newUser.UserName)
            .MaximumLength(200)
            .NotEmpty();

        this.AddValidationRules(x => x.newUser.Email ?? "")
            .NotEmpty()
            .ValidEmail();

        this.AddValidationRules(x => x.newUser.Password)
            .StrongPassword();

        this.AddValidationRules(x => x.newUser.PhoneNumber ?? "");
    }
}


