using System.Net;

namespace Dotnet10.Application.Common.Models;

public class Result
{
    public Dictionary<string, object>? AdditionalData { get; set; }
    public int? Id { get; set; }

}

public class Message
{
    public string? Code { get; set; }
    public MessageType Type { get; set; }
    public string Description { get; set; } = string.Empty;
}

public enum MessageType
{
    Information = 0,
    Warning = 1,
    Error = 2,
    Success = 3,
    UnKnown = 4
}
public static class PropertyKey
{
    public static string ResponseId = "Id";
}


public class Result<T> : Result
{
    public HttpStatusCode Status { get; set; }
    public T? Data { get; set; }
    public bool Success { get; set; }
    public List<Message> Messages { get; set; } = new();
}

