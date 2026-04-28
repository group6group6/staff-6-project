using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Net;
using System.Text;

namespace MarketingNotificationService.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _config;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IConfiguration config, ILogger<SmtpEmailSender> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task<bool> SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        var host = _config["Smtp:Host"];
        var port = _config.GetValue<int>("Smtp:Port", 587);
        var user = _config["Smtp:User"];
        var password = _config["Smtp:Password"];
        var from = _config["Smtp:From"] ?? user;

        if (string.IsNullOrEmpty(host))
            return false;

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;

        var plainTextPart = new TextPart("plain")
        {
            Text = body,
            ContentTransferEncoding = ContentEncoding.QuotedPrintable
        };
        plainTextPart.ContentType.Charset = "utf-8";

        var direction = ContainsRtlCharacters(subject) || ContainsRtlCharacters(body) ? "rtl" : "ltr";
        var htmlBody = $"""
                        <html>
                          <body dir="{direction}" style="direction:{direction}; text-align:{(direction == "rtl" ? "right" : "left")}; font-family: Arial, sans-serif; white-space: pre-wrap;">
                            {WebUtility.HtmlEncode(body)}
                          </body>
                        </html>
                        """;

        var htmlPart = new TextPart("html")
        {
            Text = htmlBody,
            ContentTransferEncoding = ContentEncoding.QuotedPrintable
        };
        htmlPart.ContentType.Charset = "utf-8";

        var bodyBuilder = new Multipart("alternative")
        {
            plainTextPart,
            htmlPart
        };
        message.Body = bodyBuilder;

        try
        {
            using var client = new SmtpClient();
            client.CheckCertificateRevocation = false;
            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls, cancellationToken);
            if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(password))
                await client.AuthenticateAsync(user, password, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMTP send failed. Host={Host}, Port={Port}, User={User}, From={From}, To={To}", host, port, user, from, to);
            return false;
        }
    }

    private static bool ContainsRtlCharacters(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return false;

        foreach (var ch in text)
        {
            if (ch >= '\u0590' && ch <= '\u08FF')
                return true;
        }

        return false;
    }
}
