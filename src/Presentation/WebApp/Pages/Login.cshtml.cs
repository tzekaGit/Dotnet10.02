using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Pages;

public class LoginModel(HttpClientProxy api) : PageModel
{
    private sealed record LoginCommand(LoginRequest LoginRequest);

    [BindProperty]
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public void OnGet()
    {
    }
    public LoginResponse? result { get; private set; }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var command = new LoginCommand(new LoginRequest { Email = Email, Password = Password });

        try
        {
            result = await api.PostAsync<LoginCommand, LoginResponse>("Users/Login", command, cancellationToken);

            if (string.IsNullOrEmpty(result?.AccessToken))
            {
                ModelState.AddModelError(string.Empty, "Login is unavailable right now. Please try again later.");
                return Page();
            }

            await SignInAsync(result);

            if (Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return result.Roles.Contains(AppRoles.Administrator)
                ? RedirectToPage("/Index", new { area = "Admin" })
                : RedirectToPage("/Index", new { area = "" });

        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError(string.Empty, ex.StatusCode switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest => "Invalid email or password.",
                HttpStatusCode.Forbidden => "Your account has no role assigned yet. Contact an administrator.",
                HttpStatusCode.TooManyRequests => "Too many attempts. Please wait and try again.",
                _ => "Login is unavailable right now. Please try again later."

            });

            return Page();
        }

    }

    private Task SignInAsync(LoginResponse login)
    {
        var claims = new List<Claim> { new(ClaimTypes.Name, Email) };
        claims.AddRange(login.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        // The cookie is encrypted and expires together with the API token
        var properties = new AuthenticationProperties { ExpiresUtc = login.ExpiresAt, AllowRefresh = false };
        properties.StoreTokens([new AuthenticationToken { Name = "access_token", Value = login.AccessToken! }]);

        return HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            properties);
    }
}
