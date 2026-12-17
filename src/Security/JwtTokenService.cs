using System.Security.Claims;
using System.Text;
using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using loginUser = Dotnet10.Application.Commands.Login;
using sysJwt = System.IdentityModel.Tokens.Jwt;

namespace Dotnet10.Security;

public sealed class JwtTokenService : ITokenService
{
    private readonly JwtSettings _settings;
    public JwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public Application.Commands.Login.AuthenticationResult CreateToken(User user, IReadOnlyList<string> scopes)
    {
        var claims = new List<Claim>
        {
            new Claim(sysJwt.JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(sysJwt.JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new Claim("auth_scheme", "Bearer")
        };

        var roleNames = user.Roles?.Select(r => r.Name).ToList() ?? new List<string>();
        claims.AddRange(roleNames.Select(r => new Claim(ClaimTypes.Role, r)));
        claims.AddRange(scopes.Select(s => new Claim("scope", s)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expires = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes);

        var token = new sysJwt.JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new loginUser.AuthenticationResult(new sysJwt.JwtSecurityTokenHandler().WriteToken(token), expires, roleNames, scopes);
    }
}
