using ecommerce_app_aca.Application.Abstraction;

namespace ecommerce_app_aca.Infrastructure.Notifications;

public class EmailNotification : INotificationService
{
    public int Id { get; }

    private readonly ILogger _logger;

    public EmailNotification(ILogger logger)
    {
        Id = Random.Shared.Next();
        _logger = logger;
    }

    public void Notify(string message)
    {
        _logger.Log($"[Email] [Id] : [{Id}]: {message}");
    }
}