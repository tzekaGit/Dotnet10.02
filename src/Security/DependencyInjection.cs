using System.Text;
using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Domain.Constants;
using Dotnet10.Domain.Enums;
using Dotnet10.Security.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace Dotnet10.Security;

public static class DependencyInjection
{
    public static void AddSecurityInfrastructureServices(this IHostApplicationBuilder builder)
    {
        // builder.Services.AddScoped<ApplicationDbContextInitialiser>();

        builder.Services.AddAuthentication()
                        .AddBearerToken(IdentityConstants.BearerScheme);

        builder.Services.AddAuthorizationBuilder();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddScoped<IUserPrincipalProvider, UserPrincipalProvider>();
        builder.Services.AddTransient<ISecurityService, SecurityService>();
        builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
        builder.Services.AddSingleton<ITokenService, JwtTokenService>();
        builder.Services.AddTransient<ICredentialVerifier<BasicCredential>, BasicCredentialVerifier>();


        var authMode = builder.Configuration.GetValue<AuthMode>("Authentication:Mode");

        builder.Services.AddAuthorization(options =>
        {
            // Secure by default: every endpoint requires an authenticated user unless it opts out with AllowAnonymous().
            if (authMode != AuthMode.None)
                options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

            options.AddPolicy(Policies.CanPurge, policy => policy.RequireRole(Roles.Administrator)); // deliberately role-only, no scope exists for this yet
            options.AddPolicy(Policies.ViewUsers, p => p.RequireClaim("scope", "read"));
            options.AddPolicy(Policies.ManageUsers, p => p.RequireClaim("scope", "write"));
            options.AddPolicy(Policies.DeleteUsers, p => p.RequireClaim("scope", "delete"));
        });

        switch (authMode)
        {
            case AuthMode.Bearer:
                var bearerTokenMode = builder.Configuration.GetValue<BearerTokenMode>("Authentication:TokenMode");
                builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Authentication:JwtSettings"));
                // Validate eagerly so a missing/weak secret stops the app at startup, not on the first request.
                var jwtSecret = bearerTokenMode == BearerTokenMode.SharedJwt ? GetJwtSecret(builder) : string.Empty;

                builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    switch (bearerTokenMode)
                    {
                        case BearerTokenMode.SharedJwt:
                            options.TokenValidationParameters = new TokenValidationParameters
                            {
                                ValidateIssuer = true,
                                ValidateAudience = true,
                                ValidateLifetime = true,
                                ValidateIssuerSigningKey = true,
                                //comming from appSettings.Json
                                ValidIssuer = builder.Configuration["Authentication:JwtSettings:Issuer"],
                                ValidAudience = builder.Configuration["Authentication:JwtSettings:Audience"],
                                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
                            };
                            break;

                        case BearerTokenMode.OAuth:
                            //comming from appSettings.Json
                            options.Authority = builder.Configuration["Auth:Authority"];
                            options.Audience = builder.Configuration["Auth:Audience"]; // e.g., "weather-api"
                            options.RequireHttpsMetadata = true;
                            Console.WriteLine($"BearerTokenMode = {bearerTokenMode}");
                            break;
                    }

                    options.IncludeErrorDetails = true;
                });
                break;

            case AuthMode.Basic:
                builder.Services.AddAuthentication("Basic")
                    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("Basic", options => { });
                break;

            case AuthMode.None:
                builder.Services.AddAuthentication(); // no-op for demo
                break;
        }

        builder.Services.AddAuthorization();

    }

    private static string GetJwtSecret(IHostApplicationBuilder builder)
    {
        var secret = builder.Configuration["Authentication:JwtSettings:Secret"];

        if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException(
                "Authentication:JwtSettings:Secret must be a random value of at least 32 bytes. " +
                "Set it with 'dotnet user-secrets' or the Authentication__JwtSettings__Secret environment variable.");

        if (!builder.Environment.IsDevelopment() && secret.StartsWith("DEV-ONLY", StringComparison.Ordinal))
            throw new InvalidOperationException("The development JWT secret must not be used outside the Development environment.");

        return secret;
    }
}
