using Dotnet10.Application.Queries.Get;

namespace Dotnet10.Application.Common.Interfaces;

public interface ITodosService
{
    Task<TodosVm> GetTodosVm(GetTodosQuery request, CancellationToken cancellationToken);
}
