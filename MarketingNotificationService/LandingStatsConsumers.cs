using MarketingNotificationService.Services;
using MassTransit;
using Microservices.Contracts;

namespace MarketingNotificationService;

public class UserRegisteredEventConsumer : IConsumer<UserRegisteredEvent>
{
    private readonly LandingPageStatsStore _statsStore;
    private readonly ILogger<UserRegisteredEventConsumer> _logger;

    public UserRegisteredEventConsumer(
        LandingPageStatsStore statsStore,
        ILogger<UserRegisteredEventConsumer> logger)
    {
        _statsStore = statsStore;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        await _statsStore.IncrementStudentCountAsync(context.CancellationToken);
        _logger.LogInformation("Updated total students count after StudentId={StudentId}", context.Message.StudentId);
    }
}

public class ApplicationStatusChangedEventConsumer : IConsumer<ApplicationStatusChangedEvent>
{
    private readonly LandingPageStatsStore _statsStore;
    private readonly RabbitMQSettings _rabbitMqSettings;
    private readonly ILogger<ApplicationStatusChangedEventConsumer> _logger;

    public ApplicationStatusChangedEventConsumer(
        LandingPageStatsStore statsStore,
        RabbitMQSettings rabbitMqSettings,
        ILogger<ApplicationStatusChangedEventConsumer> logger)
    {
        _statsStore = statsStore;
        _rabbitMqSettings = rabbitMqSettings;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ApplicationStatusChangedEvent> context)
    {
        var message = context.Message;
        if (!IsHiredStatus(message.NewStatus))
        {
            return;
        }

        await _statsStore.RegisterHiredStudentAsync(
            message.StudentId,
            message.ChangedAtUtc,
            context.CancellationToken);

        _logger.LogInformation("Processed hired status for StudentId={StudentId}", message.StudentId);
    }

    private bool IsHiredStatus(string status)
    {
        return _rabbitMqSettings.HiredStatuses.Any(x =>
            string.Equals(x, status, StringComparison.OrdinalIgnoreCase));
    }
}
