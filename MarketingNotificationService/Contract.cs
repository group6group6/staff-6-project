namespace Microservices.Contracts;

public record PlacementDataReceived(double PlacementPercentage);

public record GraduatesCountReceived(int Count, string Month);

public record ServiceSettings
{
    public string ServiceName { get; init; } = "MarketingNotificationService";
}

public record RabbitMQSettings
{
    public string Host { get; init; } = "localhost";
}
