using Dotnet10.Domain.Common;

namespace Dotnet10.Application.Common.Models.DtoModels;

public partial class UserDto : BaseGuidEntity
{

    public string UserName { get; set; } = string.Empty;

    public string? NormalizedUserName { get; set; }

    public string? Email { get; set; }

    public string? NormalizedEmail { get; set; }
    public string Password { get; set; } = string.Empty;

    public bool EmailConfirmed { get; set; }

    public string? SecurityStamp { get; set; }

    public string? ConcurrencyStamp { get; set; }

    public string? PhoneNumber { get; set; }

    public bool PhoneNumberConfirmed { get; set; }

    public bool TwoFactorEnabled { get; set; }

    public DateTimeOffset? LockoutEnd { get; set; }

    public bool LockoutEnabled { get; set; }

    public int AccessFailedCount { get; set; }
}
