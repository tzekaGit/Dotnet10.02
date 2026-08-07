using Dotnet10.Application.Commands.Create;

namespace Dotnet10.Application.Validators;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(v => v.user.UserName)
                      .MaximumLength(200)
                      .NotEmpty();
    }
}
