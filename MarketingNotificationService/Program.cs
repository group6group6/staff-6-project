using MarketingNotificationService;
using MarketingNotificationService.Data;
using MarketingNotificationService.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microservices.Contracts;

var builder = WebApplication.CreateBuilder(args);

var rabbitMQSettings = builder.Configuration
    .GetSection("RabbitMQSettings")
    .Get<RabbitMQSettings>() ?? new RabbitMQSettings { Host = "localhost" };

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=emails.db")
           .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning)));
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<LandingPageStatsStore>();
builder.Services.AddHostedService<FailedEmailRetryBackgroundService>();
builder.Services.AddSingleton(rabbitMQSettings);
builder.Services.AddMassTransit(configure =>
{
    configure.SetKebabCaseEndpointNameFormatter();
    configure.AddConsumer<StudentRegisteredEventConsumer>();
    configure.AddConsumer<ApplicationStatusChangedEventConsumer>();

    configure.UsingRabbitMq((context, configurator) =>
    {
        configurator.Host(rabbitMQSettings.Host);

        configurator.ReceiveEndpoint(rabbitMQSettings.StudentRegisteredQueue, endpoint =>
        {
            endpoint.UseRawJsonDeserializer();
            endpoint.ConfigureConsumer<StudentRegisteredEventConsumer>(context);
        });

        configurator.ReceiveEndpoint(rabbitMQSettings.ApplicationStatusChangedQueue, endpoint =>
        {
            endpoint.UseRawJsonDeserializer();
            endpoint.ConfigureConsumer<ApplicationStatusChangedEventConsumer>(context);
        });

        configurator.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// Create DB and table on first run (for dev; use migrations in production)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
