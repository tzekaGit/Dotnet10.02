using Dotnet10.Application.Common.Validation.Messages;

namespace Dotnet10.Application.Common.Validation.Rules;

public static class FluentValidationExtensions
{
    /// <summary>
    /// Required validation
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TProperty"></typeparam>
    /// <param name="rule"></param>
    /// <returns></returns>
    public static IRuleBuilderOptions<T, TProperty> Required<T, TProperty>(
        this IRuleBuilder<T, TProperty> rule)
    {
        if (typeof(TProperty) == typeof(string))
        {
            return rule
                  .NotEmpty().WithMessage(ValidationMessages.Required);
        }
        else
        {
            return rule
                .NotNull().WithMessage(ValidationMessages.Required);
        }
    }

    /// <summary>
    /// GreaterThanZero (for numeric types) validation
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TProperty"></typeparam>
    /// <param name="rule"></param>
    /// <returns></returns>
    public static IRuleBuilderOptions<T, int> GreaterThanZero<T>(
        this IRuleBuilder<T, int> rule)
    {
        return rule.GreaterThan(0)
                    .WithMessage(ValidationMessages.MinValue);
    }
    /// <summary>
    /// Greater Than Zero Val
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="rule"></param>
    /// <returns></returns>
    public static IRuleBuilderOptions<T, TProperty> GreaterThanValue<T, TProperty>(
         this IRuleBuilder<T, TProperty> rule,
         TProperty value)
         where TProperty : IComparable<TProperty>, IComparable
    {
        return rule
            .GreaterThan(value)
            .WithMessage(ValidationMessages.MaxValue);
    }
    /// <summary>
    /// Less Than 'Value' validator
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TProperty"></typeparam>
    /// <param name="rule"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static IRuleBuilderOptions<T, TProperty> LessThanValue<T, TProperty>(
        this IRuleBuilder<T, TProperty> rule,
        TProperty value)
        where TProperty : IComparable<TProperty>, IComparable
    {
        return rule
            .LessThan(value)
            .WithMessage(ValidationMessages.MinValue);
    }



    /// <summary>
    /// Strong password requirements
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="ruleBuilder"></param>
    /// <returns></returns>
    public static IRuleBuilderOptions<T, string> StrongPassword<T>(
           this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .MinimumLength(8).WithMessage("{PropertyName} must be at least 8 characters")
            .Matches("[A-Z]").WithMessage("{PropertyName} must contain uppercase")
            .Matches("[a-z]").WithMessage("{PropertyName} must contain lowercase")
            .Matches("[0-9]").WithMessage("{PropertyName} must contain number")
            .Matches("[^a-zA-Z0-9]").WithMessage("{PropertyName} must contain special character");
    }

    /// <summary>
    /// Valid email validation
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="rule"></param>
    /// <returns></returns>
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule)
    {
        return rule
            .EmailAddress().WithMessage(ValidationMessages.InvalidEmail);
    }

    /// <summary>
    /// Valid GUID 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="ruleBuilder"></param>
    /// <returns></returns>
    public static IRuleBuilderOptions<T, Guid> ValidGuid<T>(
            this IRuleBuilder<T, Guid> ruleBuilder)
    {
        return ruleBuilder
            .Must(g => g != Guid.Empty)
            .WithMessage(ValidationMessages.InvalidGuid);
    }

    public static IRuleBuilderOptions<T, Guid?> ValidGuid<T>(
        this IRuleBuilder<T, Guid?> ruleBuilder)
    {
        return ruleBuilder
            .Must(g => !g.HasValue || g.Value != Guid.Empty)
            .WithMessage(ValidationMessages.InvalidGuid);
    }

    public static IRuleBuilderOptions<T, string> IsNonEmptyGuid<T>(
        this IRuleBuilder<T, string> rule)
    {
        return rule
            .Must(value => Guid.TryParse(value, out var g) && g != Guid.Empty)
            .WithMessage(ValidationMessages.InvalidGuidStr);
    }

}


