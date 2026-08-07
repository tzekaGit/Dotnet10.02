using Dotnet10.Application.Common.Models;
using Dotnet10.Application.Common.Models.DtoModels;

namespace Dotnet10.Application.Queries.Get;

public class TodosVm
{
    public IReadOnlyCollection<LookupDto> PriorityLevels { get; init; } = Array.Empty<LookupDto>();

    public IReadOnlyCollection<TodoListDto> Lists { get; init; } = Array.Empty<TodoListDto>();
}
