namespace MarketingNotificationService.Configuration;

public record RabbitMQSettings
{
    public string Host { get; init; } = "localhost";
}
