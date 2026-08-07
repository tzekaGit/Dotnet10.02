using System.Text.Json;
using Dotnet10.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace Dotnet10.Application.Common.Cache;



public class DistributedAppCache : IAppCache
{
    #region Fields
    private readonly IDistributedCache _cache;
    private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNamingPolicy = null
    };
    #endregion

    #region Constructor
    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="cache"></param>
    public DistributedAppCache(IDistributedCache cache)
    {
        _cache = cache;
    }
    #endregion

    #region Methods
    /// <summary>
    /// Get or Set distributed cache 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="cache"></param>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <param name="expiration"></param>
    /// <returns></returns>

    public async Task<T?> TryGetOrSetValueAsync<T>(
        string key,
        T? value,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default)
    {
        if (value is not null)
        {
            var json = JsonSerializer.Serialize(value);
            await _cache.SetStringAsync(key, json, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
            });

            return value;
        }

        var cachedJson = await _cache.GetStringAsync(key);
        if (cachedJson != null)
        {
            var cachedValue = JsonSerializer.Deserialize<T>(cachedJson);
            return cachedValue;
        }

        return default;
    }




    /// <summary>
    /// Get Json cache
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="key"></param>
    /// <returns></returns>
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var json = await _cache.GetStringAsync(key);
        var resp = json == null ? default : JsonSerializer.Deserialize<T>(json, _jsonOptions);
        return resp;
    }

    /// <summary>
    /// Set Json cache
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <param name="expiration"></param>
    /// <returns></returns>
    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
        };

        var json = JsonSerializer.Serialize(value, _jsonOptions);
        await _cache.SetStringAsync(key, json, options);
    }

    /// <summary>
    /// Remove Json Cache
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public Task RemoveAsync(string key, CancellationToken cancellationToken = default) => _cache.RemoveAsync(key);
    #endregion
}
