using System.Net.Http.Json; // For PostAsJsonAsync, GetFromJsonAsync
using System.Reflection;
using System.Web; // For HttpUtility.ParseQueryString in query params
using Dotnet10.ApiClientProxy.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Dotnet10.ApiClientProxy;
/// <summary>
/// Api Client Proxy
/// </summary>
public class HttpClientProxy : IHttpClientProxy
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpClientProxy> _logger;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="httpClient"></param>
    /// <param name="logger"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public HttpClientProxy(HttpClient httpClient, ILogger<HttpClientProxy> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // This method name is a bit ambiguous for a generic proxy,
    // assuming it should be a POST-like operation due to dataObject
    /// <summary>
    /// PostApi method to call API endpoint with dataObject
    /// </summary>
    /// <typeparam name="Tout"></typeparam>
    /// <typeparam name="Tin"></typeparam>
    /// <param name="dataObject"></param>
    /// <param name="endpoint"></param>
    /// <returns></returns>
    public async Task<Tout> PostApi<Tout, Tin>(Tin dataObject, string endpoint) where Tout : class
    {
        try
        {
            // IMPORTANT: Call with <Tin> explicitly
            var requestUri = BuildRequestUri<Tin>(endpoint, dataObject); // dataObject is not used for URI in POST
            _logger.LogInformation("Sending POST request to {RequestUri} with data: {DataObject}", requestUri, System.Text.Json.JsonSerializer.Serialize(dataObject));

            var jsonContent = JsonContent.Create(dataObject);
            var response = await _httpClient.PostAsync(requestUri, jsonContent);
            var result = await HandleResponse<Tout>(response);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during POST API call to endpoint {Endpoint}", endpoint);
            throw;
        }
    }

    /// <summary>
    /// GetApiWithQueryParams method to call API endpoint with query parameters from dataObject
    /// </summary>
    /// <typeparam name="Tout"></typeparam>
    /// <typeparam name="Tin"></typeparam>
    /// <param name="dataObject"></param>
    /// <param name="endpoint"></param>
    /// <returns></returns>
    public async Task<Tout> GetApiWithQueryParams<Tout, Tin>(Tin? dataObject, string endpoint) where Tout : class
    {
        try
        {
            var url = _httpClient.BaseAddress + endpoint;
            if (dataObject != null)
            {
                // Add query string logic here based on request
                var query = BuildRequestUri<Tin>(endpoint, dataObject).AbsoluteUri; // you need to implement this
                url += "?" + query;
            }

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var logger = _logger;

            var content = await response.Content.ReadAsStringAsync() ?? "";
            var result = JsonConvert.DeserializeObject<Tout>(content) ?? default!;

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during GET API call to endpoint {Endpoint} with query params", endpoint);
            throw;
        }
    }

    /// <summary>
    /// HandleResponse method to process HttpResponseMessage
    /// </summary>
    /// <typeparam name="Tout"></typeparam>
    /// <param name="response"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    /// <exception cref="HttpRequestException"></exception>
    private async Task<Tout> HandleResponse<Tout>(HttpResponseMessage response) where Tout : class
    {
        if (response.IsSuccessStatusCode)
        {
            if (response.Content != null)
            {
                var result = await response.Content.ReadFromJsonAsync<Tout>();
                if (result == null)
                {
                    _logger.LogError("API response content was null or could not be deserialized to type {Tout}", typeof(Tout).Name);
                    throw new InvalidOperationException($"Failed to deserialize API response to {typeof(Tout).Name}. Result was null.");
                }
                _logger.LogInformation("Successfully received API response. Status: {StatusCode}", response.StatusCode);
                return result;
            }
            else
            {
                _logger.LogWarning("API response had successful status {StatusCode} but no content.", response.StatusCode);
                return default(Tout)!;
            }
        }
        else
        {
            var errorContent = response.Content != null ? await response.Content.ReadAsStringAsync() : "No content";
            _logger.LogError("API call failed. Status: {StatusCode}, Reason: {ReasonPhrase}, Content: {Content}",
                             response.StatusCode, response.ReasonPhrase, errorContent);
            throw new HttpRequestException($"API call failed with status code {response.StatusCode}. Reason: {response.ReasonPhrase}. Content: {errorContent}");
        }
    }

    /// <summary>
    /// Builds the request URI, optionally appending query parameters from dataObject.
    /// </summary>
    /// <typeparam name="TQueryParams">The type of the object whose properties will be converted to query parameters.</typeparam>
    private Uri BuildRequestUri<TQueryParams>(string endpoint, TQueryParams? dataObject)
    {
        var uriBuilder = new UriBuilder(_httpClient.BaseAddress!)
        {
            Path = Path.Combine(_httpClient.BaseAddress!.AbsolutePath, endpoint.TrimStart('/'))
        };

        if (dataObject != null)
        {
            // Use HttpUtility.ParseQueryString to safely build the query string
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);

            // Iterate over public properties of the dataObject
            foreach (var prop in typeof(TQueryParams).GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var value = prop.GetValue(dataObject);
                if (value != null)
                {
                    // Convert value to string. For complex objects, you might need custom logic.
                    // For primitives/strings, ToString() is usually fine.
                    query[prop.Name] = value.ToString();
                }
            }
            uriBuilder.Query = query.ToString();
        }

        return uriBuilder.Uri;
    }
}
