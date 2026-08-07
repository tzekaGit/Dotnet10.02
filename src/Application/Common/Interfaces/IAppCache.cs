namespace Dotnet10.Application.Common.Interfaces
{
    public interface IAppCache
    {
        Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
        Task RemoveAsync(string key, CancellationToken cancellationToken = default);
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default);
        Task<T?> TryGetOrSetValueAsync<T>(string key, T? value, TimeSpan? expiration = null, CancellationToken cancellationToken = default);
    }
}
