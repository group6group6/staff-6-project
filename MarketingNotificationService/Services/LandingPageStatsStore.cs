using MarketingNotificationService.Data;
using MarketingNotificationService.Data.Entities;
using MarketingNotificationService.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MarketingNotificationService.Services;

public class LandingPageStatsStore
{
    private readonly AppDbContext _dbContext;

    public LandingPageStatsStore(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task IncrementStudentCountAsync(DateTime registeredAtUtc, CancellationToken cancellationToken = default)
    {
        var stats = await GetOrCreateStatsAsync(cancellationToken);
        EnsureCurrentMonth(stats);

        stats.TotalStudentCount++;
        await IncrementMonthlyRegistrationsCountAsync(registeredAtUtc, cancellationToken);
        stats.LastUpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RegisterHiredStudentAsync(string studentId, DateTime changedAtUtc, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(studentId))
        {
            return;
        }

        var normalizedStudentId = studentId.Trim();
        var stats = await GetOrCreateStatsAsync(cancellationToken);
        EnsureCurrentMonth(stats);

        var alreadyHired = await _dbContext.HiredStudents
            .AnyAsync(x => x.StudentId == normalizedStudentId, cancellationToken);

        if (alreadyHired)
        {
            return;
        }

        _dbContext.HiredStudents.Add(new HiredStudent
        {
            StudentId = normalizedStudentId,
            FirstHiredAtUtc = changedAtUtc
        });

        stats.TotalHiredCount++;
        if (IsInCurrentMonth(changedAtUtc))
        {
            stats.HiredThisMonthCount++;
        }

        stats.LastUpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<LandingPageStatsResponse> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        var stats = await GetOrCreateStatsAsync(cancellationToken);
        await EnsureCurrentMonthAndPersistAsync(stats, cancellationToken);
        var monthlyRegistrations = await _dbContext.GraduatesCountLogs
            .OrderBy(x => x.Month)
            .Select(x => new MonthlyRegistrationsPoint(x.Month, x.Count))
            .ToListAsync(cancellationToken);

        var hiredPercentage = CalculateHiredPercentage(stats.TotalStudentCount, stats.TotalHiredCount);
        var registeredPercentage = CalculateRegisteredPercentage(stats.TotalStudentCount);

        return new LandingPageStatsResponse(
            stats.TotalStudentCount,
            stats.TotalHiredCount,
            stats.HiredThisMonthCount,
            hiredPercentage,
            registeredPercentage,
            hiredPercentage,
            monthlyRegistrations);
    }

    private async Task<LandingPageStats> GetOrCreateStatsAsync(CancellationToken cancellationToken)
    {
        var stats = await _dbContext.LandingPageStats
            .SingleOrDefaultAsync(x => x.Id == 1, cancellationToken);

        if (stats is not null)
        {
            return stats;
        }

        stats = new LandingPageStats
        {
            Id = 1,
            MonthKey = GetCurrentMonthKey(),
            LastUpdatedAtUtc = DateTime.UtcNow
        };

        _dbContext.LandingPageStats.Add(stats);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return stats;
    }

    private async Task EnsureCurrentMonthAndPersistAsync(LandingPageStats stats, CancellationToken cancellationToken)
    {
        if (EnsureCurrentMonth(stats))
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private bool EnsureCurrentMonth(LandingPageStats stats)
    {
        var currentMonthKey = GetCurrentMonthKey();
        if (stats.MonthKey == currentMonthKey)
        {
            return false;
        }

        stats.MonthKey = currentMonthKey;
        stats.HiredThisMonthCount = _dbContext.HiredStudents.Count(x => IsInCurrentMonth(x.FirstHiredAtUtc));
        stats.LastUpdatedAtUtc = DateTime.UtcNow;
        return true;
    }

    private static bool IsInCurrentMonth(DateTime timestampUtc)
    {
        var now = DateTime.UtcNow;
        return timestampUtc.Year == now.Year && timestampUtc.Month == now.Month;
    }

    public static double CalculateHiredPercentage(int totalStudentCount, int totalHiredCount)
    {
        if (totalStudentCount <= 0)
        {
            return 0;
        }

        return Math.Round((double)totalHiredCount / totalStudentCount * 100, 2);
    }

    public static double CalculateRegisteredPercentage(int totalStudentCount)
    {
        if (totalStudentCount <= 0)
        {
            return 0;
        }

        return 100;
    }

    private async Task IncrementMonthlyRegistrationsCountAsync(DateTime registeredAtUtc, CancellationToken cancellationToken)
    {
        var monthKey = registeredAtUtc.ToString("yyyy-MM");
        var existingMonth = await _dbContext.GraduatesCountLogs
            .SingleOrDefaultAsync(x => x.Month == monthKey, cancellationToken);

        if (existingMonth is null)
        {
            _dbContext.GraduatesCountLogs.Add(new GraduatesCountLog
            {
                Month = monthKey,
                Count = 1,
                ReceivedAt = DateTime.UtcNow
            });
            return;
        }

        existingMonth.Count++;
        existingMonth.ReceivedAt = DateTime.UtcNow;
    }

    private static string GetCurrentMonthKey() => DateTime.UtcNow.ToString("yyyy-MM");
}
