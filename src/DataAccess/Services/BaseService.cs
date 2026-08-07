namespace Dotnet10.DataAccess.Services;

public class BaseService
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    public BaseService(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
}
