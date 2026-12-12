using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class LoginModel(IHttpClientFactory httpClientFactory) : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

    [BindProperty]
    public string UserName { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    public string? Token { get; set; }
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPost()
    {
        if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
        {
            return Page();
        }

        var payload = new LoginRequest { UserName = UserName, Password = Password };
        var response = await LoginAsync(payload);
        // Validate credentials here, then redirect (PRG pattern)
        if (response != null)
        {
            return RedirectToPage("/Index");
        }
        return Page();

    }

    public sealed record LoginRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }


    public async Task<string?> LoginAsync(LoginRequest payload, CancellationToken cancellationToken = default)
    {
        var httpClient = _httpClientFactory.CreateClient("ApiClient");

        // If BaseAddress is "https://localhost:5001/api/", "Users/Login" resolves to ".../api/Users/Login"
        // Use "/Users/Login" if the route is at the host root
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("http://localhost:5000/api/Users/Login", payload, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var result = await response.Content.ReadFromJsonAsync<string>(cancellationToken: cancellationToken);
        return result;
    }
}

