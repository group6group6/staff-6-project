using MarketingNotificationService.Data;
using MarketingNotificationService.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketingNotificationService.Services;

/// <summary>
/// Background service that periodically finds emails marked as Failed (or not sent)
/// and attempts to send them again using the existing EmailService.
/// Config (EmailRetry): InitialDelaySeconds, IntervalSeconds (min 60), MaxRetries, BatchSize (1-500).
/// </summary>
public class FailedEmailRetryBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<FailedEmailRetryBackgroundService> _logger;

    private static readonly TimeSpan DefaultInterval = TimeSpan.FromMinutes(5);
    private const int DefaultMaxRetries = 5;
    private const int DefaultBatchSize = 50;
    private const int MinIntervalSeconds = 60;
    private const int DefaultInitialDelaySeconds = 30;

    public FailedEmailRetryBackgroundService(
        IServiceScopeFactory scopeFactory,
        IConfiguration config,
        ILogger<FailedEmailRetryBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("FailedEmailRetryBackgroundService started.");

        var initialDelaySeconds = _config.GetValue("EmailRetry:InitialDelaySeconds", DefaultInitialDelaySeconds);
        if (initialDelaySeconds > 0)
        {
            _logger.LogDebug("Waiting {Seconds}s before first retry cycle.", initialDelaySeconds);
            await Task.Delay(TimeSpan.FromSeconds(initialDelaySeconds), stoppingToken);
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessFailedEmailsAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in retry cycle.");
            }

            var intervalSeconds = _config.GetValue("EmailRetry:IntervalSeconds", (int)DefaultInterval.TotalSeconds);
            var safeInterval = Math.Max(MinIntervalSeconds, intervalSeconds);
            await Task.Delay(TimeSpan.FromSeconds(safeInterval), stoppingToken);
        }
        _logger.LogInformation("FailedEmailRetryBackgroundService stopped.");
    }

    private async Task ProcessFailedEmailsAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();

        var maxRetries = _config.GetValue("EmailRetry:MaxRetries", DefaultMaxRetries);
        var batchSize = _config.GetValue("EmailRetry:BatchSize", DefaultBatchSize);
        var limit = Math.Max(1, Math.Min(batchSize, 500));

        var toRetry = await db.EmailLogs
            .Where(e => e.Status == EmailStatus.Failed || e.Status == EmailStatus.Pending)
            .Where(e => e.RetryCount < maxRetries)
            .OrderBy(e => e.CreatedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);

        if (toRetry.Count == 0)
            return;

        _logger.LogInformation("Retrying {Count} failed/pending emails.", toRetry.Count);

        foreach (var log in toRetry)
        {
            if (cancellationToken.IsCancellationRequested)
                break;
            try
            {
                var sent = await emailService.RetrySendAsync(log, cancellationToken);
                if (sent)
                    _logger.LogInformation("Retry succeeded for email Id={Id}, To={To}.", log.Id, log.RecipientEmail);
                else
                    _logger.LogWarning("Retry failed for email Id={Id}, To={To}, RetryCount={RetryCount}.", log.Id, log.RecipientEmail, log.RetryCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Retry threw for email Id={Id}, To={To}.", log.Id, log.RecipientEmail);
            }
        }
    }
}
