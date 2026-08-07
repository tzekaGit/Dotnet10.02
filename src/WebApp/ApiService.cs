using Ardalis.GuardClauses;

namespace WebApp;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    public ApiService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
        var url = _config["services:api:http:0"] ?? "";
        Guard.Against.NullOrEmpty(url, message: $"WAPIS: Api url not found.");

        // _httpClient.BaseAddress = new Uri(url);
    }

}
