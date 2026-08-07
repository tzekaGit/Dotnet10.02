namespace Dotnet10.WebApp.Common.Interfaces;

public interface ITokenProvider
{
    Task<string?> GetTokenAsync(CancellationToken ct = default);
}
