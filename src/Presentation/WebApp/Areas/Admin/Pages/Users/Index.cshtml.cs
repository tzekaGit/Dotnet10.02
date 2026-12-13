using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Services;

namespace WebApp.Admin.Pages.Users;

public sealed record UserBrief(Guid Id, string UserName);
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int PageNumber, int TotalPages, int TotalCount);
public class IndexModel(HttpClientProxy api) : PageModel
{
    public PagedResult<UserBrief> Users { get; private set; } = new([], 1, 0, 0);
    public async Task<IActionResult> OnGetAsync(int pageNumber = 1, CancellationToken cancellationToken = default)
    {
        try
        {
            Users = await api.GetAsync<PagedResult<UserBrief>>("Users", new { pageNumber, pageSize = 10 }, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            if (ex.StatusCode == HttpStatusCode.Unauthorized) return Challenge();
            if (ex.StatusCode == HttpStatusCode.Forbidden) return Forbid();

            ModelState.AddModelError(string.Empty, "User service is unavailable right now.");
        }
        return Page();
    }
}

