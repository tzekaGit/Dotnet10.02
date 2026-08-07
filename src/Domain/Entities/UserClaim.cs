namespace Dotnet10.Domain.Entities;

public partial class UserClaim : BaseIntEntity
{

    public Guid UserId { get; set; }

    public string? ClaimType { get; set; }

    public string? ClaimValue { get; set; }

    public virtual User User { get; set; } = null!;
}
