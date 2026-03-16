using Microsoft.AspNetCore.Mvc;
using MarketingNotificationService.DTOs;
using MarketingNotificationService.Services;

namespace MarketingNotificationService.Controllers;

[ApiController]
[Route("api/emails")]
public class EmailsController : ControllerBase
{
    private readonly EmailService _emailService;

    public EmailsController(EmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] SendEmailRequest request, CancellationToken ct)
    {
        var log = await _emailService.QueueAndSendAsync(request, ct);
        return Ok(new { id = log.Id, status = log.Status.ToString(), sentAt = log.SentAt });
    }
}
