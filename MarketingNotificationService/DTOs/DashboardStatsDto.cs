namespace MarketingNotificationService.DTOs;

public class DashboardStatsDto
{
    public double PlacementRate { get; set; }

    public int AcceptedThisMonth { get; set; }

    public List<DashboardTrendPointDto> MonthlyPlacementTrend { get; set; } = [];

    public List<DashboardTrendPointDto> MonthlyAcceptedTrend { get; set; } = [];
}

public class DashboardTrendPointDto
{
    public string Month { get; set; } = string.Empty;

    public double Value { get; set; }
}
