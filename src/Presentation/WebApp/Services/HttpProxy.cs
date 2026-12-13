using System.Globalization;
using Microsoft.AspNetCore.WebUtilities;

namespace WebApp.Services;

public sealed class HttpClientProxy(HttpClient httpClient)
{
    public string BaseAddress => httpClient.BaseAddress?.ToString() ?? string.Empty;
    public async Task<TOut> GetAsync<TOut>(string endpoint, object? query = null, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(AddQuery(endpoint, query), cancellationToken);
        return await ReadAsync<TOut>(response, cancellationToken);
    }

    public async Task<TOut> PostAsync<TIn, TOut>(string endpoint, TIn body, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(endpoint, body, cancellationToken);
        return await ReadAsync<TOut>(response, cancellationToken);
    }

    private static async Task<TOut> ReadAsync<TOut>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            // Keeps the status code so the page can react to 401, 403, etc.
            throw new HttpRequestException(
                $"API call failed: {(int)response.StatusCode} {response.ReasonPhrase}", null, response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<TOut>(cancellationToken)
            ?? throw new InvalidOperationException($"Empty response; expected {typeof(TOut).Name}.");
    }

    private static string AddQuery(string endpoint, object? query)
    {
        if (query is null)
        {
            return endpoint;
        }

        var values = query.GetType().GetProperties()
            .Select(p => KeyValuePair.Create(p.Name, Convert.ToString(p.GetValue(query), CultureInfo.InvariantCulture)))
            .Where(p => !string.IsNullOrEmpty(p.Value));

        return QueryHelpers.AddQueryString(endpoint, values);
    }
}
