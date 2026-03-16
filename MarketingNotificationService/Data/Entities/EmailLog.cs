using System.ComponentModel.DataAnnotations;

namespace MarketingNotificationService.Data.Entities
{
    public class EmailLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public string RecipientEmail { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [MaxLength(8000)]
        public string Body { get; set; } = string.Empty;

        public EmailStatus Status { get; set; } = EmailStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? SentAt { get; set; }

        public int RetryCount { get; set; } = 0;

        [MaxLength(2000)]
        public string? ErrorMessage { get; set; }
    }

    public enum EmailStatus
    {
        Pending,
        Sent,
        Failed
    }
}
