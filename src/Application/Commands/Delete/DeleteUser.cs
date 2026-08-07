using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Domain.Events;

namespace Dotnet10.Application.Commands.Delete;

public record DeleteUserCommand(string Id) : IRequest;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Users
                                   .FindAsync(new object[] { request.Id }, cancellationToken);

        Guard.Against.NotFound(request.Id, entity);

        _context.Users.Remove(entity);

        entity.AddDomainEvent(new UserDeletedEvent(entity));

        await _context.SaveChangesAsync(cancellationToken);
    }

}
