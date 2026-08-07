using Dotnet.Workflow.WebAppService.Interface;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

namespace Dotnet10.ApiClientProxy.Cache;

public class ThemeService : IThemeService
{
    private readonly IConfiguration _config;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "ActiveTheme";

    public ThemeService(IConfiguration config, IMemoryCache cache)
    {
        _config = config;
        _cache = cache;
    }

    public string GetActiveTheme()
    {
        return _cache.GetOrCreate(CacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return _config["Theme:Active"] ?? "DefaultTheme";
        });
    }
}

