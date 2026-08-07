using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Application.Common.Mappings;
using Dotnet10.Application.Common.Models;
using DotNet10.Application.Common.Models.DtoModels;

namespace Dotnet10.Application.Queries.GetWithPagination;

public record GetAppConfigurationsWithPaginationQuery : IRequest<PaginatedList<AppConfigurationDto>>, ICacheableQuery
{
    public required string VersionCode { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;

    public string CacheKey => $"AppConfiguration:List:{VersionCode}:Page:{PageNumber}:Size:{PageSize}";

    public TimeSpan? SlidingExpiration => TimeSpan.FromMinutes(2);
}



public class GetAppConfigurationsWithPaginationQueryHandler : IRequestHandler<GetAppConfigurationsWithPaginationQuery, PaginatedList<AppConfigurationDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAppConfigurationsWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<AppConfigurationDto>> Handle(GetAppConfigurationsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        return await _context.AppConfigurations
            .Where(x => x.VersionCode == request.VersionCode)
            //.OrderBy(x => x.Name)
            .ProjectTo<AppConfigurationDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}
