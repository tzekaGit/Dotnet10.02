using Dotnet10.Application.Queries.GetTodoItemsWithPagination;
using Dotnet10.Application.Common.Validation.Rules;

namespace Dotnet10.Application.Validators;

public class GetUsersWithPaginationQueryValidator : AbstractValidator<GetUsersWithPaginationQuery>
{
    public GetUsersWithPaginationQueryValidator()
    {
        RuleFor(v => v.Id)
            .ValidGuid();
    }
}
