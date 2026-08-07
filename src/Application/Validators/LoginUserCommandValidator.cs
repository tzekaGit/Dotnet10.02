using Dotnet10.Application.Commands.Create;

namespace Dotnet10.Application.Validators;

public class LoginUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(v => v.user.UserName)
                      .MaximumLength(200)
                      .NotEmpty();
    }
}
