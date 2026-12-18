namespace Dotnet10.Domain.Entities;

public partial class Role : BaseGuidEntity
{
    public string Name { get; set; } = string.Empty;

    public string? NormalizedName { get; set; }

    public string? ConcurrencyStamp { get; set; }

    public virtual ICollection<RoleClaim> RoleClaims { get; set; } = new List<RoleClaim>();
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
