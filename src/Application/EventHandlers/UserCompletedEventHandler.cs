using Dotnet10.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Dotnet10.Application.EventHandlers;

public class UserCompletedEventHandler : INotificationHandler<UserCompletedEvent>
{
    private readonly ILogger<UserCompletedEventHandler> _logger;

    public UserCompletedEventHandler(ILogger<UserCompletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(UserCompletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Dotnet10 Domain Event: {DomainEvent}", notification.GetType().Name);

        return Task.CompletedTask;
    }
}
