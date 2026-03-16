using MarketingNotificationService.Data;
using MarketingNotificationService.Data.Entities;
using MarketingNotificationService.DTOs;

namespace MarketingNotificationService.Services;

public class EmailService
{
    private readonly AppDbContext _db;
    private readonly IEmailSender _sender;

    public EmailService(AppDbContext db, IEmailSender sender)
    {
        _db = db;
        _sender = sender;
    }

    public async Task<EmailLog> QueueAndSendAsync(SendEmailRequest request, CancellationToken cancellationToken = default)
    {
        var log = new EmailLog
        {
            RecipientEmail = request.To,
            Subject = request.Subject,
            Body = request.Body,
            Status = EmailStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _db.EmailLogs.Add(log);
        await _db.SaveChangesAsync(cancellationToken);

        var sent = await _sender.SendAsync(log.RecipientEmail, log.Subject, log.Body, cancellationToken);

        if (sent)
        {
            log.Status = EmailStatus.Sent;
            log.SentAt = DateTime.UtcNow;
        }
        else
        {
            log.Status = EmailStatus.Failed;
            log.ErrorMessage = "Send failed (check SMTP configuration or network).";
            log.RetryCount++;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return log;
    }
}
