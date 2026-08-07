using Dotnet10.Application.Common.Cache;
using Dotnet10.Application.Common.Interfaces;

namespace Dotnet10.Application.Common.Behaviours;
/// <summary>
/// Caching Behaviour
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public sealed class CachingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : ICacheableQuery
{
    private readonly DistributedAppCache _cache;

    public CachingBehaviour(DistributedAppCache cache)
    {
        _cache = cache;
    }
    /// <summary>
    /// Task TResponse Handle
    /// </summary>
    /// <param name="request"></param>
    /// <param name="next"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {

        var cached = await _cache.GetAsync<TResponse>(request.CacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var response = await next();

        await _cache.SetAsync<TResponse>(request.CacheKey, response, request.SlidingExpiration, cancellationToken);
        return response;
    }
}
