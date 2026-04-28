namespace Microservices.Contracts;

public sealed record StudentRegisteredEvent(
    int UserId,
    DateTime RegisteredAtUtc,
    int RegisteredYear,
    int RegisteredMonth
);

public record ApplicationStatusChangedEvent(string StudentId, string NewStatus, DateTime ChangedAtUtc);

public record ServiceSettings
{
    public string ServiceName { get; init; } = "MarketingNotificationService";
}

public record RabbitMQSettings
{
    public string Host { get; init; } = "localhost";
    public string StudentRegisteredQueue { get; init; } = "graduates-count";
    public string UserRegisteredQueue { get => StudentRegisteredQueue; init => StudentRegisteredQueue = value; }
    public string ApplicationStatusChangedQueue { get; init; } = "placement-data";
    public string[] HiredStatuses { get; init; } = ["Hired"];
}

