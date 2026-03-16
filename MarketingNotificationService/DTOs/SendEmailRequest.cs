using System.ComponentModel.DataAnnotations;

namespace MarketingNotificationService.DTOs;

public class SendEmailRequest
{
    [Required]
    [EmailAddress]
    public string To { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [MaxLength(8000)]
    public string Body { get; set; } = string.Empty;
}
