namespace Dotnet10.Domain.Events;

public class UserLoginEvent : BaseEvent
{
    public UserLoginEvent(User item)
    {
        Item = item;
    }

    public User Item { get; }
}
