using Dotnet10.Application.Commands.Login;
using Dotnet10.Domain.Entities;

namespace Dotnet10.Application.Common.Interfaces;

public interface ITokenService
{
    /// <summary>
    /// Creates an authentication token for a given user.
    /// </summary>
    /// <param name="user">User entity</param>
    /// <returns>Token result containing token string and expiration</returns>
    AuthenticationResult CreateToken(User user, IReadOnlyList<string> scopes);
}
