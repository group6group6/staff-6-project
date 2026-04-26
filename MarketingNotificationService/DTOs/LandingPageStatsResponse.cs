namespace MarketingNotificationService.DTOs;

public record LandingPageStatsResponse(
    int TotalStudentCount,
    int TotalHiredCount,
    int HiredThisMonthCount,
    double PlacementPercentage);
