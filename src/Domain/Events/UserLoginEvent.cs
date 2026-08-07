namespace Dotnet10.Domain.Events;

public class UserRegisterEvent : BaseEvent
{
    public UserRegisterEvent(User item)
    {
        Item = item;
    }

    public User Item { get; }
}
