
using Dotnet10.Application.Common.Models.DtoModels;
using Dotnet10.Application.Queries.Get;



namespace Dotnet10.DataAccess.Services;

public class ToDosService(IApplicationDbContext context, IMapper mapper) : BaseService(context, mapper), ITodosService
{
    private readonly IApplicationDbContext _context = context;
    private readonly IMapper _mapper = null!;

    public async Task<TodosVm> GetTodosVm(GetTodosQuery request, CancellationToken cancellationToken)
    {
        return new TodosVm
        {
            PriorityLevels = Enum.GetValues(typeof(PriorityLevel))
                .Cast<PriorityLevel>()
                .Select(p => new LookupDto { Id = (int)p, Title = p.ToString() })
                .ToList(),

            Lists = await _context.TodoLists
                .AsNoTracking()
                .ProjectTo<TodoListDto>(_mapper.ConfigurationProvider)
                .OrderBy(t => t.Title)
                .ToListAsync(cancellationToken)
        };
    }

}
