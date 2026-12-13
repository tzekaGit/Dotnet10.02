namespace WebApp.Models;

public class GetUsersWithPagination
{
    public Guid? Id { get; set; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
