using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Application.Common.Mappings;
using Dotnet10.Application.Common.Models;
using Dotnet10.Domain.Entities;

namespace Dotnet10.Application.Queries.GetTodoItemsWithPagination;

public record GetUserRolesWithPagination
{
    public Guid UserId { get; set; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}


public record GetUserRolesWithPaginationQuery : IRequest<PaginatedList<UserRole>>
{
    public Guid UserId { get; set; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public class GetUserRolesWithPaginationQueryHandler : IRequestHandler<GetUserRolesWithPaginationQuery, PaginatedList<UserRole>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetUserRolesWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<UserRole>> Handle(GetUserRolesWithPaginationQuery request, CancellationToken cancellationToken)
    {

        var QueryValidator = new GetUserRolesWithPaginationQueryValidator();
        QueryValidator.Validate(request);

        return await _context.UserRoles
            .Where(x => x.UserId == request.UserId)
            .ProjectTo<UserRole>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}
