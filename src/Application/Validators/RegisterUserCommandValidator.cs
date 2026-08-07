using Dotnet10.Application.Commands.Create;
using Dotnet10.Application.Helpers;
using Dotnet10.Application.Common.Validation.Rules;


namespace Dotnet10.Application.Validators;

public class RegisterUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public RegisterUserCommandValidator()
    {
        this.AddValidationRules(x => x.Id)
            .ValidGuid();

        this.AddValidationRules(x => x.UserName)
            .MaximumLength(200)
            .NotEmpty();

        this.AddValidationRules(x => x.Email ?? "")
            .NotEmpty();

        this.AddValidationRules(x => x.Password)
            .StrongPassword();

        this.AddValidationRules(x => x.PhoneNumber ?? "");
    }
}


