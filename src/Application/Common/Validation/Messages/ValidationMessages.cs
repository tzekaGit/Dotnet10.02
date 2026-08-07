namespace Dotnet10.Application.Common.Validation.Messages;

public static class ValidationMessages
{
    public const string Required = "{PropertyName} is required.";
    public const string InvalidEmail = "Invalid email address.";
    public const string InvalidPhone = "Invalid phone number.";
    public const string MaxLength = "{PropertyName} must not exceed {MaxLength} characters.";
    public const string MinValue = "{PropertyName} must be at least {ComparisonValue}.";
    public const string MaxValue = "{PropertyName} must be less than {ComparisonValue}.";
    public const string InvalidGuid = "{PropertyName} must be a valid guid.";
    public const string InvalidGuidStr = "{PropertyName} must be a non-empty GUID.";
    public const string InvalidInteger = "{PropertyName} must be an integer.";
    public const string InvalidIntGreaterThanZero = "{PropertyName} is required and must be greater than 0.";


}
