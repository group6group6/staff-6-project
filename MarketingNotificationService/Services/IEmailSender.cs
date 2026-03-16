namespace MarketingNotificationService.Services;

public interface IEmailSender
{
    /// <summary>
    /// Sends an email. Returns true if sent successfully, false otherwise.
    /// </summary>
    Task<bool> SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
}
