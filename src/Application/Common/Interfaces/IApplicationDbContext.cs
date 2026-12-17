using Dotnet10.Domain.Entities;

namespace Dotnet10.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<TodoItem> TodoItems { get; set; }
    DbSet<TodoList> TodoLists { get; set; }

    DbSet<Domain.Entities.Configuration> Configurations { get; set; }
    DbSet<AppConfiguration> AppConfigurations { get; set; }
    DbSet<Role> Roles { get; set; }
    DbSet<RoleClaim> RoleClaims { get; set; }

    DbSet<User> Users { get; set; }
    DbSet<UserRole> UserRoles { get; set; }
    DbSet<UserClaim> UserClaims { get; set; }
    DbSet<UserLogin> UserLogins { get; set; }
    DbSet<UserToken> UserTokens { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
