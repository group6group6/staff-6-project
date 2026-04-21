using System.ComponentModel.DataAnnotations;

namespace MarketingNotificationService.Data.Entities;

public class PlacementDataLog
{
    [Key]
    public int Id { get; set; }

    public double PlacementPercentage { get; set; }

    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
}
