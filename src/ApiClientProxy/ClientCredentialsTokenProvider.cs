using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Dotnet10.WebApp.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Dotnet10.ApiClientProxy;

public sealed class SharedJwtTokenProvider : ITokenProvider
{
    private readonly IConfiguration _config;

    public SharedJwtTokenProvider(IConfiguration config)
    {
        _config = config;
    }

    public Task<string?> GetTokenAsync(CancellationToken ct = default)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["JwtSettings:Secret"]!));

        var token = new JwtSecurityToken(
            issuer: _config["JwtSettings:Issuer"],
            audience: _config["JwtSettings:Audience"],
            expires: DateTime.UtcNow.AddMinutes(60),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return Task.FromResult<string?>(
            new JwtSecurityTokenHandler().WriteToken(token));
    }
}



