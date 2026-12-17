using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Application.Common.Mappings;
using Dotnet10.Application.Common.Models;
using Dotnet10.Application.Common.Models.BriefDto;

namespace Dotnet10.Application.Queries.GetTodoItemsWithPagination;

public record GetUsersWithPagination
{
    public Guid? Id { get; set; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}


public record GetUsersWithPaginationQuery : IRequest<PaginatedList<UserBriefDto>>
{
    public Guid? Id { get; set; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public class GetUsersWithPaginationQueryHandler : IRequestHandler<GetUsersWithPaginationQuery, PaginatedList<UserBriefDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetUsersWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<UserBriefDto>> Handle(GetUsersWithPaginationQuery request, CancellationToken cancellationToken)
    {

        var QueryValidator = new GetUsersWithPaginationQueryValidator();
        QueryValidator.Validate(request);

        return await _context.Users
                             .Where(x => request.Id == null || x.Id == request.Id)
                             .OrderBy(x => x.UserName)
                             .ProjectTo<UserBriefDto>(_mapper.ConfigurationProvider)
                             .PaginatedListAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}
