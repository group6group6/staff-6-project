using System.ComponentModel.DataAnnotations;

namespace MarketingNotificationService.Data.Entities;

public class LandingPageStats
{
    [Key]
    public int Id { get; set; } = 1;

    public int TotalStudentCount { get; set; }

    public int TotalHiredCount { get; set; }

    public int HiredThisMonthCount { get; set; }

    [Required]
    [MaxLength(7)]
    public string MonthKey { get; set; } = string.Empty;

    public DateTime LastUpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
