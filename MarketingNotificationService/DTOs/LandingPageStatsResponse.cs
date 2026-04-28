namespace MarketingNotificationService.DTOs;

public record LandingPageStatsResponse(
    int TotalStudentCount,
    int TotalHiredCount,
    int HiredThisMonthCount,
    double PlacementPercentage,
    double RegisteredPercentage,
    double HiredPercentage,
    IReadOnlyList<MonthlyRegistrationsPoint> MonthlyRegistrations);

public record MonthlyRegistrationsPoint(
    string Month,
    int Count);
