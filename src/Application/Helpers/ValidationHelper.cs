using System.Linq.Expressions;

namespace Dotnet10.Application.Helpers;

public static class ValidationHelper
{
    public static IRuleBuilderInitial<T, TProperty> AddValidationRules<T, TProperty>(
        this AbstractValidator<T> validator,
        Expression<Func<T, TProperty>> propertySelector)
    {
        return validator.RuleFor(propertySelector);
    }
}
