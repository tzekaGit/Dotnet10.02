namespace Dotnet10.Application.Common.Extensions;

public class Msg { public bool Success { get; set; } }

public sealed class AlreadyExistsException : Exception
{
    public AlreadyExistsException(string message) : base(message) { }
}


public static class GuardExtension
{
    public static Msg Found<T>(string key, T? input)
    {
        if (input != null)
            throw new AlreadyExistsException($"Item '{key}' already exists.");

        return new Msg { Success = true };
    }
}

