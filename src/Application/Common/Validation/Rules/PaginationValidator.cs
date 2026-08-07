using Dotnet10.Application.Common.Interfaces;

namespace Dotnet10.Application.Common.Validation.Rules;

public abstract class PaginationValidator<T> : AbstractValidator<T>
    where T : IPaginatedQuery
{
    protected PaginationValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(50);
    }
}
