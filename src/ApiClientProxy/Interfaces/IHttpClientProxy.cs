namespace Dotnet10.ApiClientProxy.Interfaces;

public interface IHttpClientProxy
{
    Task<Tout> GetApiWithQueryParams<Tout, Tin>(Tin? dataObject, string endpoint) where Tout : class;
    Task<Tout> PostApi<Tout, Tin>(Tin dataObject, string endpoint) where Tout : class;

}
