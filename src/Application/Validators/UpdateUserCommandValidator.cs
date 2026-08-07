using Dotnet10.Application.Commands.Update;

namespace Dotnet10.Application.Validators;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(v => v.UserName)
            .MaximumLength(200)
            .NotEmpty();
    }
}
