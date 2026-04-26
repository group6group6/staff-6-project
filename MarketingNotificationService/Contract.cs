namespace Microservices.Contracts;

public record UserRegisteredEvent(string StudentId, DateTime RegisteredAtUtc);

public record ApplicationStatusChangedEvent(string StudentId, string NewStatus, DateTime ChangedAtUtc);

public record ServiceSettings
{
    public string ServiceName { get; init; } = "MarketingNotificationService";
}

public record RabbitMQSettings
{
    public string Host { get; init; } = "localhost";
    public string UserRegisteredQueue { get; init; } = "team6.user-registered";
    public string ApplicationStatusChangedQueue { get; init; } = "team6.application-status-changed";
    public string[] HiredStatuses { get; init; } = ["Hired"];
}
