using System.ComponentModel.DataAnnotations;

namespace MarketingNotificationService.Data.Entities;

public class GraduatesCountLog
{
    [Key]
    public int Id { get; set; }

    public int Count { get; set; }

    [Required]
    [MaxLength(20)]
    public string Month { get; set; } = string.Empty;

    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
}
