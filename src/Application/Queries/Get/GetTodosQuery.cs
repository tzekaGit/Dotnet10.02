using Dotnet10.Application.Common.Security;
using Dotnet10.Application.Common.Interfaces;

namespace Dotnet10.Application.Queries.Get;

[Authorize]
public sealed record GetTodosQuery(bool ForceRefresh = false) : IRequest<TodosVm>, ICacheableQuery
{
    public string CacheKey => "todos:all";
    public TimeSpan? SlidingExpiration => TimeSpan.FromMinutes(5);
}


public class GetTodosQueryHandler : IRequestHandler<GetTodosQuery, TodosVm>
{
    private readonly ITodosService _todosService;
    public GetTodosQueryHandler(ITodosService todosService)
    {
        _todosService = todosService;
    }

    public async Task<TodosVm> Handle(GetTodosQuery request, CancellationToken cancellationToken)
    {
        var todosVm = await _todosService.GetTodosVm(request, cancellationToken);
        return todosVm;
    }
}
