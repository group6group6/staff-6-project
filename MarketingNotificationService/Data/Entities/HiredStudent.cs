using System.ComponentModel.DataAnnotations;

namespace MarketingNotificationService.Data.Entities;

public class HiredStudent
{
    [Key]
    [MaxLength(100)]
    public string StudentId { get; set; } = string.Empty;

    public DateTime FirstHiredAtUtc { get; set; }
}
