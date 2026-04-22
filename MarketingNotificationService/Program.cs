using MarketingNotificationService.Data;
using MarketingNotificationService.DTOs;
using MarketingNotificationService.Configuration;
using MarketingNotificationService.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using MyCompany.Contracts;
using System.Net.Sockets;

var builder = WebApplication.CreateBuilder(args);

var rabbitMQSettings = builder.Configuration
    .GetSection("RabbitMQSettings")
    .Get<RabbitMQSettings>() ?? new RabbitMQSettings { Host = "localhost" };

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=emails.db"));
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddHostedService<FailedEmailRetryBackgroundService>();
builder.Services.AddMassTransit(configure =>
{
    configure.SetKebabCaseEndpointNameFormatter();
    configure.AddConsumer<PlacementDataConsumer>();
    configure.AddConsumer<GraduatesCountConsumer>();

    configure.UsingRabbitMq((context, configurator) =>
    {
        configurator.Host(rabbitMQSettings.Host);
        configurator.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await db.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database migration failed during startup.");
        throw;
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

static async Task<(bool IsReachable, string Status, string? Error)> CheckRabbitMqReachabilityAsync(
    string host,
    int port,
    int timeoutMs = 1500)
{
    using var tcpClient = new TcpClient();
    try
    {
        using var cts = new CancellationTokenSource(timeoutMs);
        await tcpClient.ConnectAsync(host, port, cts.Token);
        return (true, "connected", null);
    }
    catch (Exception ex)
    {
        return (false, "disconnected", ex.Message);
    }
}

app.MapGet("/home-dashboard/stats", async (AppDbContext dbContext) =>
{
    var latestPlacement = await dbContext.PlacementDataLogs
        .OrderByDescending(x => x.ReceivedAt)
        .ThenByDescending(x => x.Id)
        .Select(x => (double?)x.PlacementPercentage)
        .FirstOrDefaultAsync();

    var latestAccepted = await dbContext.GraduatesCountLogs
        .OrderByDescending(x => x.ReceivedAt)
        .ThenByDescending(x => x.Id)
        .Select(x => (int?)x.Count)
        .FirstOrDefaultAsync();

    var monthlyPlacementRows = await dbContext.PlacementDataLogs
        .GroupBy(x => new { x.ReceivedAt.Year, x.ReceivedAt.Month })
        .Select(group => new
        {
            group.Key.Year,
            group.Key.Month,
            Value = group.Average(x => x.PlacementPercentage),
        })
        .OrderBy(x => x.Year)
        .ThenBy(x => x.Month)
        .ToListAsync();

    var monthlyAcceptedRows = await dbContext.GraduatesCountLogs
        .GroupBy(x => new { x.ReceivedAt.Year, x.ReceivedAt.Month })
        .Select(group => new
        {
            group.Key.Year,
            group.Key.Month,
            Value = group.Sum(x => x.Count),
        })
        .OrderBy(x => x.Year)
        .ThenBy(x => x.Month)
        .ToListAsync();

    var monthlyPlacementTrend = monthlyPlacementRows
        .Select(row => new DashboardTrendPointDto
        {
            Month = $"{row.Month:D2}/{row.Year}",
            Value = Math.Round(row.Value, 2),
        })
        .ToList();

    var monthlyAcceptedTrend = monthlyAcceptedRows
        .Select(row => new DashboardTrendPointDto
        {
            Month = $"{row.Month:D2}/{row.Year}",
            Value = row.Value,
        })
        .ToList();

    if (monthlyPlacementTrend.Count == 0 && monthlyAcceptedTrend.Count > 0)
    {
        monthlyPlacementTrend = monthlyAcceptedTrend
            .Select(x => new DashboardTrendPointDto
            {
                Month = x.Month,
                Value = 0,
            })
            .ToList();
    }

    var payload = new DashboardStatsDto
    {
        PlacementRate = latestPlacement ?? 0,
        AcceptedThisMonth = latestAccepted ?? 0,
        MonthlyPlacementTrend = monthlyPlacementTrend,
        MonthlyAcceptedTrend = monthlyAcceptedTrend
    };

    return Results.Ok(payload);
});

app.MapGet("/home-dashboard/stats/debug", async (AppDbContext dbContext) =>
{
    var rabbitMqHealth = await CheckRabbitMqReachabilityAsync(rabbitMQSettings.Host, 5672);
    var placementLogsCount = await dbContext.PlacementDataLogs.CountAsync();
    var graduatesLogsCount = await dbContext.GraduatesCountLogs.CountAsync();

    var latestPlacementLog = await dbContext.PlacementDataLogs
        .OrderByDescending(x => x.ReceivedAt)
        .ThenByDescending(x => x.Id)
        .Select(x => new
        {
            x.Id,
            x.PlacementPercentage,
            x.ReceivedAt
        })
        .FirstOrDefaultAsync();

    var latestGraduatesLog = await dbContext.GraduatesCountLogs
        .OrderByDescending(x => x.ReceivedAt)
        .ThenByDescending(x => x.Id)
        .Select(x => new
        {
            x.Id,
            x.Count,
            x.Month,
            x.ReceivedAt
        })
        .FirstOrDefaultAsync();

    var placementMonthlyBuckets = await dbContext.PlacementDataLogs
        .GroupBy(x => new { x.ReceivedAt.Year, x.ReceivedAt.Month })
        .Select(group => new
        {
            group.Key.Year,
            group.Key.Month,
            Records = group.Count(),
            AveragePlacement = Math.Round(group.Average(x => x.PlacementPercentage), 2)
        })
        .OrderBy(x => x.Year)
        .ThenBy(x => x.Month)
        .ToListAsync();

    var graduatesMonthlyBuckets = await dbContext.GraduatesCountLogs
        .GroupBy(x => new { x.ReceivedAt.Year, x.ReceivedAt.Month })
        .Select(group => new
        {
            group.Key.Year,
            group.Key.Month,
            Records = group.Count(),
            TotalAccepted = group.Sum(x => x.Count)
        })
        .OrderBy(x => x.Year)
        .ThenBy(x => x.Month)
        .ToListAsync();

    return Results.Ok(new
    {
        rabbitMq = new
        {
            host = rabbitMQSettings.Host,
            port = 5672,
            status = rabbitMqHealth.Status,
            isReachable = rabbitMqHealth.IsReachable,
            error = rabbitMqHealth.Error
        },
        placementLogsCount,
        graduatesLogsCount,
        latestPlacementLog,
        latestGraduatesLog,
        placementMonthlyBuckets,
        graduatesMonthlyBuckets
    });
});

app.MapControllers();

app.Run();
