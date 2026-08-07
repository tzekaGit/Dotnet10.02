namespace Dotnet10.Application.Common.Interfaces;

public interface IPaginatedQuery
{
    int PageNumber { get; }
    int PageSize { get; }
}
