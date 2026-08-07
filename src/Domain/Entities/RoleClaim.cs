namespace Dotnet10.Domain.Entities;

public partial class RoleClaim : BaseIntEntity
{

    public Guid RoleId { get; set; }

    public string? ClaimType { get; set; }

    public string? ClaimValue { get; set; }

    public virtual Role Role { get; set; } = null!;
}
