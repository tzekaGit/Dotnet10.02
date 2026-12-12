using Dotnet10.Application.Commands.Login;

namespace Dotnet10.Application.Validators;

public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(v => v.LoginRequest).NotNull();

        When(v => v.LoginRequest is not null, () =>
        {
            RuleFor(v => v.LoginRequest.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(v => v.LoginRequest.Password).NotEmpty().MaximumLength(256);
        });
    }
}
