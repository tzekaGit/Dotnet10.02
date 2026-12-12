namespace Dotnet10.Application.Validators;
// Non-generic static class — <T> belongs on the method, not the class
public static class GuidValidationExtensions
{
    public static IRuleBuilderOptions<T, Guid?> ValidGuid<T>(
        this IRuleBuilder<T, Guid?> ruleBuilder)
    {
        return ruleBuilder
            .Must(id => !id.HasValue || id.Value != Guid.Empty)
            .WithMessage("Id must be a valid non-empty GUID.");
    }

    public static IRuleBuilderOptions<T, string?> ValidGuid<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .Must(id => string.IsNullOrWhiteSpace(id) || Guid.TryParse(id, out _))
            .WithMessage("Id must be a valid GUID.");
    }
}
