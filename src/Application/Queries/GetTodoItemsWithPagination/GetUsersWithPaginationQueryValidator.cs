using Dotnet10.Application.Common.Validation.Rules;

namespace Dotnet10.Application.Queries.GetTodoItemsWithPagination;

public class GetUsersWithPaginationQueryValidator : AbstractValidator<GetUsersWithPaginationQuery>
{
    public GetUsersWithPaginationQueryValidator()
    {
        RuleFor(x => x.Id)
           .ValidGuid()
           .NotEqual(Guid.Empty).WithMessage("Id must not be an empty GUID.");

        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("PageNumber at least greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage("PageSize at least greater than or equal to 1.");
    }
}
