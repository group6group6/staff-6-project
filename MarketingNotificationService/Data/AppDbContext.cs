using Microsoft.EntityFrameworkCore;
using MarketingNotificationService.Data.Entities;

namespace MarketingNotificationService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<EmailLog> EmailLogs => Set<EmailLog>();
    public DbSet<LandingPageStats> LandingPageStats => Set<LandingPageStats>();
    public DbSet<HiredStudent> HiredStudents => Set<HiredStudent>();
    public DbSet<GraduatesCountLog> GraduatesCountLogs => Set<GraduatesCountLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LandingPageStats>()
            .HasData(new LandingPageStats
            {
                Id = 1,
                MonthKey = GetCurrentMonthKey(),
                LastUpdatedAtUtc = DateTime.UtcNow
            });
    }

    private static string GetCurrentMonthKey() => DateTime.UtcNow.ToString("yyyy-MM");
}
