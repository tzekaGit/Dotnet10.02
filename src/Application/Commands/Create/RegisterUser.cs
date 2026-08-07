using System.Net;
using Dotnet10.Application.Common.Extensions;
using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Application.Common.Models;
using Dotnet10.Application.Common.Models.RequestModels;
using Dotnet10.Domain.Entities;
using Dotnet10.Domain.Events;

namespace Dotnet10.Application.Commands.Create;

public sealed record RegistrationResult(Result result);
public sealed record RegisterUserCommand(NewUserRequest newUser) : IRequest<RegistrationResult>;

public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegistrationResult>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _hasher;
    public RegisterUserCommandHandler(IApplicationDbContext context, IPasswordHasher hasher)
    {
        _context = context;
        _hasher = hasher;
    }

    public async Task<RegistrationResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Users
                                   .SingleOrDefaultAsync(u =>
                                    (u.UserName == request.newUser.UserName || u.Email == request.newUser.Email),
                                    cancellationToken);

        GuardExtension.Found(request.newUser.UserName, entity);

        entity = new User
        {
            Id = Guid.NewGuid(),
            UserName = request.newUser.UserName,
            NormalizedUserName = request.newUser.UserName.ToUpperInvariant(),
            Email = request.newUser.Email,
            NormalizedEmail = request.newUser.Email.ToUpperInvariant(),
            PasswordHash = _hasher.Hash(request.newUser.Password),
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            PhoneNumber = request.newUser.PhoneNumber,
            LockoutEnd = null,
            LockoutEnabled = true,
            AccessFailedCount = 0
        };

        await _context.Users.AddAsync(entity);

        entity.AddDomainEvent(new UserRegisterEvent(entity));
        var resp = await _context.SaveChangesAsync(cancellationToken);

        var message = new List<Message>();
        message.Add(new Message
        {
            Description = "User registration was successfull!",
            Type = MessageType.Success
        });

        var result = new Result<int>
        {
            Status = HttpStatusCode.OK,
            Success = true,
            Messages = message
        };

        return new RegistrationResult(result);

    }

}
