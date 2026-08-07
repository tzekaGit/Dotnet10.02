using Dotnet10.Domain.Entities;

namespace Dotnet10.Application.Common.Interfaces;

public interface ISecurityService
{
    Task<string?> GetUserNameAsync(Guid userId);

    // Task<bool> IsInRoleAsync(string userId, string role);

    Task<bool> AuthorizeAsync(Guid userId, string policyName);

    Task<Guid> CreateUserAsync(User user);

    //  Task<Result> DeleteUserAsync(string userId);
}
