namespace Dotnet10.Api.Infrastructure;

public static class EndpointValidationExtensions
{
    public static RouteHandlerBuilder ValidateRequest<TRequest>(this RouteHandlerBuilder builder) where TRequest : class
    {
        return builder.AddEndpointFilter<ValidationEndpointFilter<TRequest>>();
    }
}
