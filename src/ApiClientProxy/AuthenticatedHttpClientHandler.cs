using System.Net.Http.Headers;
using Dotnet10.WebApp.Common.Interfaces;

namespace Dotnet10.ApiClientProxy;
/// <summary>
/// Authenticated Http Clien tHandler
/// </summary>
public sealed class AuthenticatedHttpClientHandler : DelegatingHandler
{
    private readonly ITokenProvider _tokenProvider;

    public AuthenticatedHttpClientHandler(ITokenProvider tokenProvider)
    {
        _tokenProvider = tokenProvider;
    }
    /// <summary>
    /// Send request async
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _tokenProvider.GetTokenAsync(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken);
    }
}
