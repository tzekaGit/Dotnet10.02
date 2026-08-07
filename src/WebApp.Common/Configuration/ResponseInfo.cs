namespace Dotnet10.WebApp.Common.Configuration;

public class ResponseInfo
{
    public Dictionary<string, object>? AdditionalData { get; set; }
    public List<Messages> Messages { get; set; } = new List<Messages>();
}

public class Messages
{
    public string MessageCode { get; set; }
    public string Message { get; set; }
    public MessageType MessageType { get; set; }

    public Messages(string messageCode, string message, MessageType messageType)
    {
        MessageCode = messageCode;
        Message = message;
        MessageType = messageType;
    }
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
    public static string ResponseId = "ResponseId";
    public static string ResponseStr = "ResponseId";
}
