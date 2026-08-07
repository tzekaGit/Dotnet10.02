using Dotnet10.DataAccess.Interceptors;
using Dotnet10.DataAccess.Services;
using Dotnet10.Security.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Dotnet10.DataAccess;

public static class DependencyInjection
{
    public static void AddDataInfrastructureServices(this IHostApplicationBuilder builder)
    {
        var appEnv = Environment.GetEnvironmentVariable("API_ENV");
        var dbConnectionString = builder.Configuration.GetConnectionString($"GRAMOS2022Db-{appEnv}");
        Guard.Against.Null(dbConnectionString, message: $"DI: Connection string 'GRAMOS2022Db-{appEnv}' not found.");

        builder.Services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        builder.Services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();
        builder.Services.AddScoped<ITodosService, ToDosService>();
        builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseSqlServer(dbConnectionString);
            options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
            options.EnableSensitiveDataLogging();
        });

        builder.EnrichSqlServerDbContext<ApplicationDbContext>();

        builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        // builder.Services.AddScoped<ApplicationDbContextInitialiser>();

        builder.Services.AddIdentityCore<ApplicationUser>()
             .AddRoles<IdentityRole>()
             .AddEntityFrameworkStores<ApplicationDbContext>()
             .AddApiEndpoints(); // Recommended for .NET 10 Web APIs
    }
}
