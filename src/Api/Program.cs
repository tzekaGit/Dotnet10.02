using System.Threading.RateLimiting;
using Dotnet10.Api;
using Dotnet10.Application;
using Dotnet10.Application.Common.Configuration;
using Dotnet10.Application.Common.Interfaces;
using Dotnet10.DataAccess;
using Dotnet10.Security;
using Dotnet10.ServiceDefaults;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddServiceDefaults();
builder.AddKeyVaultIfConfigured();
builder.AddApplicationServices();
builder.AddDataInfrastructureServices();
builder.AddSecurityInfrastructureServices();
builder.AddApiServices();

// AppSettings is built inside AddApiServices, retrieve it from the registered singleton
var settings = new AppSettings(typeof(IConfig).Assembly
                                              .GetTypes()
                                              .Where(t => typeof(IConfig).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
                                              .Select(t => (IConfig)Activator.CreateInstance(t)!)
                                              .ToList());


builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("LoginPolicy", opt =>
    {
        opt.PermitLimit = 5;                        // Max 5 attempts
        opt.Window = TimeSpan.FromMinutes(1);        // Per 1 minute window
        opt.QueueLimit = 0;
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

builder.Services.AddDistributedCache(settings);

var app = builder.Build();

//extend the exeption handling
app.UseGlobalExceptionHandling();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //await app.InitialiseDatabaseAsync();
}
else
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

//run swagger on DEV, QA, UAT
if (!app.Environment.IsProduction())
{
    app.UseSwaggerUi(settings =>
    {
        settings.Path = "/api";
        settings.DocumentPath = "/api/specification.json";

    });

    app.Use(async (context, next) =>
    {
        var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;
        if (path.Contains("swagger") || path.Contains("openapi") || path.EndsWith(".json"))
        {
            context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
            context.Response.Headers.Pragma = "no-cache";
            context.Response.Headers.Expires = "0";
        }
        await next();
    });
}
app.Map("/", () => Results.Redirect("/api")).AllowAnonymous();

app.UseRateLimiter(); // without this, [EnableRateLimiting] attributes are ignored
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapEndpoints();

app.Run();

public partial class Program { }
