using System.Security.Claims;
using Dotnet10.Application.Common.Interfaces;

namespace Dotnet10.Api.Services;

public class CurrentUser : IUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? IdStr => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
    // Explicit implementation of the IUser interface
    Guid IUser.Id => Guid.TryParse(IdStr, out var guid) ? guid : Guid.Empty;
    public List<string>? Roles => _httpContextAccessor.HttpContext?.User?.FindAll(ClaimTypes.Role).Select(x => x.Value).ToList();

}
