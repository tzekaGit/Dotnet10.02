using Dotnet10.Application.Common.Interfaces;

namespace Dotnet10.Application.Commands.Update;

public record UpdateUserDetailCommand : IRequest
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
}

public class UpdateUserDetailCommandHandler : IRequestHandler<UpdateUserDetailCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserDetailCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateUserDetailCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Users
                                   .FindAsync(new object[] { request.Id }, cancellationToken);

        Guard.Against.NotFound(request.Id, entity);

        entity.UserName = request.UserName;
        await _context.SaveChangesAsync(cancellationToken);
    }
}
