using MarketingNotificationService.Data;
using MarketingNotificationService.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microservices.Contracts;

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

// Create DB and table on first run (for dev; use migrations in production)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
