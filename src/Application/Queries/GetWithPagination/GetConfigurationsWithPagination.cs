using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Application.Common.Mappings;
using Dotnet10.Application.Common.Models;
using DotNet10.Application.Common.Models.BriefDto;

namespace Dotnet10.Application.Queries.GetWithPagination;

public record GetConfigurationsWithPaginationQuery : IRequest<PaginatedList<ConfigurationBriefDto>>, ICacheableQuery
{
    public required string Code { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;

    public string CacheKey => $"Configuration:List:{Code}:Page:{PageNumber}:Size:{PageSize}";

    public TimeSpan? SlidingExpiration => TimeSpan.FromMinutes(2);
}



public class GetConfigurationsWithPaginationQueryHandler : IRequestHandler<GetConfigurationsWithPaginationQuery, PaginatedList<ConfigurationBriefDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetConfigurationsWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<ConfigurationBriefDto>> Handle(GetConfigurationsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        return await _context.Configurations
          .Where(x => x.Code == request.Code)
          .OrderBy(x => x.DisplayOrder)
          .ProjectTo<ConfigurationBriefDto>(_mapper.ConfigurationProvider)
          .PaginatedListAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}
