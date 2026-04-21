using MarketingNotificationService.Data;
using MarketingNotificationService.Data.Entities;
using MassTransit;
using Microservices.Contracts;

public class PlacementDataConsumer : IConsumer<PlacementDataReceived>
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<PlacementDataConsumer> _logger;

    public PlacementDataConsumer(
        AppDbContext dbContext,
        ILogger<PlacementDataConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PlacementDataReceived> context)
    {
        var message = context.Message;

        _dbContext.PlacementDataLogs.Add(new PlacementDataLog
        {
            PlacementPercentage = message.PlacementPercentage
        });

        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            "Placement data persisted locally: {PlacementPercentage}",
            message.PlacementPercentage);
    }
}

public class GraduatesCountConsumer : IConsumer<GraduatesCountReceived>
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<GraduatesCountConsumer> _logger;

    public GraduatesCountConsumer(
        AppDbContext dbContext,
        ILogger<GraduatesCountConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<GraduatesCountReceived> context)
    {
        var message = context.Message;

        _dbContext.GraduatesCountLogs.Add(new GraduatesCountLog
        {
            Count = message.Count,
            Month = message.Month
        });

        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            "Graduates count persisted locally: {Count} for month {Month}",
            message.Count,
            message.Month);
    }
}
