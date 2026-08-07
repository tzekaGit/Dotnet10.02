using System.Text.Encodings.Web;
using Dotnet10.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Dotnet10.Security;

using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

public sealed class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IApplicationDbContext _appDbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICredentialVerifier<BasicCredential> _credentialVerifier;

    public BasicAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IApplicationDbContext appDbContext,
        IPasswordHasher passwordHasher,
        ICredentialVerifier<BasicCredential> credentialVerifier)
        : base(options, logger, encoder)
    {
        _appDbContext = appDbContext;
        _passwordHasher = passwordHasher;
        _credentialVerifier = credentialVerifier;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // 1. Check Authorization header
        if (!Request.Headers.TryGetValue("Authorization", out var authHeader))
            return AuthenticateResult.NoResult();

        if (!AuthenticationHeaderValue.TryParse(authHeader, out var headerValue))
            return AuthenticateResult.Fail("Invalid Authorization header");

        if (!"Basic".Equals(headerValue.Scheme, StringComparison.OrdinalIgnoreCase))
            return AuthenticateResult.Fail("Unsupported authentication scheme");

        // 2. Decode Base64 credentials
        var credentialBytes = Convert.FromBase64String(headerValue.Parameter ?? "");
        var credentialString = Encoding.UTF8.GetString(credentialBytes);
        var parts = credentialString.Split(':', 2);

        if (parts.Length != 2)
            return AuthenticateResult.Fail("Invalid Basic authentication header");

        var username = parts[0];
        var password = parts[1];

        // 3. Validate structure
        var credential = new BasicCredential(username, password);
        var result = _credentialVerifier.Verify(credential);
        if (!result.Succeeded)
            return AuthenticateResult.Fail(result.FailureReason ?? "");


        // 4. Lookup user
        var user = await _appDbContext.Users
            .Include(u => u.Roles)
            .SingleOrDefaultAsync(u => u.UserName == username);

        if (user is null)
            return AuthenticateResult.Fail("Invalid username or password");

        // 5. Verify password
        if (!_passwordHasher.Verify(user.PasswordHash, password))
            return AuthenticateResult.Fail("Invalid username or password");

        // 6. Build claims
        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("name", user.UserName),
            new("auth_scheme", "Basic")
        };

        claims.AddRange(user.Roles.Select(r => new Claim(ClaimTypes.Role, r.Name)));

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}

