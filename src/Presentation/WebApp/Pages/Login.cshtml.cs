using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Models;

namespace WebApp.Pages;

public sealed record LoginUserCommand(LoginRequest LoginRequest);
public class LoginModel(IHttpClientFactory httpClientFactory) : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    public sealed record LoginCommand(LoginRequest LoginRequest);
    public sealed record AuthResult(string AccessToken, DateTime ExpiresAt);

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

        var request = new LoginRequest { Email = UserName, Password = Password };
        var payload = new LoginCommand(request);

        var response = await LoginAsync(payload);
        if (response is null || string.IsNullOrEmpty(response.AccessToken))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return Page();
        }
        //Save the token as HttpCokie
        // Redirect to index page
        return RedirectToPage("/Index", new { area = "Admin" });

    }




    public async Task<LoginResponse?> LoginAsync(LoginCommand payload, CancellationToken cancellationToken = default)
    {
        var httpClient = _httpClientFactory.CreateClient("ApiClient");

        // If BaseAddress is "https://localhost:5001/api/", "Users/Login" resolves to ".../api/Users/Login"
        // Use "/Users/Login" if the route is at the host root
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("http://localhost:5000/api/Users/Login", payload, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken: cancellationToken);
        return result;
    }
}

