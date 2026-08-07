using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Domain.Entities;
using Dotnet10.Domain.Events;

namespace Dotnet10.Application.Commands.Create;

public record CreateUserCommand : IRequest<string>
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? NormalizedUserName { get; set; }
    public string? Email { get; set; }
    public string? NormalizedEmail { get; set; }
    public bool EmailConfirmed { get; set; }
    public string Password { get; set; } = string.Empty;
    public string? SecurityStamp { get; set; }
    public string? ConcurrencyStamp { get; set; }
    public string? PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public bool LockoutEnabled { get; set; }
    public int AccessFailedCount { get; set; }
}

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _hasher;
    public CreateUserCommandHandler(IApplicationDbContext context, IPasswordHasher hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    public async Task<string> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var entity = new User
        {
            Id = request.Id,
            UserName = request.UserName,
            NormalizedUserName = request.NormalizedUserName,
            Email = request.Email,
            NormalizedEmail = request.NormalizedEmail,
            EmailConfirmed = request.EmailConfirmed,
            PasswordHash = _hasher.Hash(request.Password),
            SecurityStamp = request.SecurityStamp,
            ConcurrencyStamp = request.ConcurrencyStamp,
            PhoneNumber = request.PhoneNumber,
            PhoneNumberConfirmed = request.PhoneNumberConfirmed,
            TwoFactorEnabled = request.TwoFactorEnabled,
            LockoutEnd = request.LockoutEnd,
            LockoutEnabled = request.LockoutEnabled,
            AccessFailedCount = request.AccessFailedCount,
        };

        entity.AddDomainEvent(new UserCreatedEvent(entity));
        _context.Users.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity.Id.ToString();
    }
}
