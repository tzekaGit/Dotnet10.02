namespace Dotnet10.Domain.Enums;

public enum AuthMode
{
    None,
    Basic,
    Bearer
}

public enum BearerTokenMode
{
    SharedJwt,
    OpenId,
    Azure,
    OAuth
}

