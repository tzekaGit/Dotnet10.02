using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Application.Common.Models.RequestModels;
using Dotnet10.Domain.Entities;
using Dotnet10.Domain.Events;

namespace Dotnet10.Application.Commands.Create;

public record CreateUserCommand(NewUserRequest user) : IRequest<string>;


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
            Id = Guid.NewGuid(),
            UserName = request.user.UserName,
            NormalizedUserName = request.user.UserName?.ToUpperInvariant(),
            Email = request.user.Email,
            NormalizedEmail = request.user.Email?.ToUpperInvariant(),
            EmailConfirmed = request.user.EmailConfirmed,
            PasswordHash = _hasher.Hash(request.user.Password),
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            PhoneNumber = request.user.PhoneNumber,
            PhoneNumberConfirmed = request.user.PhoneNumberConfirmed,
            TwoFactorEnabled = false,
            LockoutEnd = null,
            LockoutEnabled = true,
            AccessFailedCount = 0,
        };

        entity.AddDomainEvent(new UserCreatedEvent(entity));
        _context.Users.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity.Id.ToString();
    }
}
