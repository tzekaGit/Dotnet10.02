namespace Dotnet10.Application.Common.Models.RequestModels;

public sealed class NewUserRequest
{
    /// <summary>
    /// Unique User name
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// The user's email address which acts as a user name.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// The user's confirmed email address.
    /// </summary>
    public required bool EmailConfirmed { get; init; }

    /// <summary>
    /// The user's password.
    /// </summary>
    public required string Password { get; init; }


    /// <summary>
    /// The user's Confirmed Password.
    /// </summary>
    public required string ConfirmedPassword { get; init; }

    /// <summary>
    /// The user's phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Indicates whether the user's phone number has been confirmed.
    /// </summary>
    public bool PhoneNumberConfirmed { get; set; }

}
