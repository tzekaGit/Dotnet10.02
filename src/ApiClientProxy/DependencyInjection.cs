using System.Net.Http.Headers;
using Dotnet10.ApiClientProxy;
using Dotnet10.ApiClientProxy.Interfaces;
using Dotnet10.WebApp.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Dotnet10.ApiClientProxy;

public static class DependencyInjection
{
    /// <summary>
    /// Add Api Client Proxy Services
    /// </summary>
    /// <param name="builder"></param>
    /// <exception cref="InvalidOperationException"></exception>
    public static void AddApiClientProxyServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddServiceDiscovery();
        builder.Services.AddTransient<AuthenticatedHttpClientHandler>();
        builder.Services.AddTransient<BearerTokenHandler>();
        builder.Services.AddTransient<ITokenProvider, SharedJwtTokenProvider>();

        builder.Services.AddHttpClient<IHttpClientProxy, HttpClientProxy>((sp, client) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var appEnv = Environment.GetEnvironmentVariable("API_ENV");
            var baseUrl = configuration["services:api:http:0"] + "/api/";

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseAddress))
                throw new InvalidOperationException($"Invalid API URL: {baseUrl}");

            client.BaseAddress = baseAddress;
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        })
         .AddHttpMessageHandler<AuthenticatedHttpClientHandler>()   // optional extra handler
         .AddServiceDiscovery();                                    // Aspire dynamic discovery
    }
}




