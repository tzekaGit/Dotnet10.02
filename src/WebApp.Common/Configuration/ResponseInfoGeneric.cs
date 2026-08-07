namespace Dotnet10.WebApp.Common.Configuration;

public class ResponseInfoGeneric<T> : ResponseInfo
{
    public T? Data { get; set; }
    public bool IsValid { get; set; }
}
