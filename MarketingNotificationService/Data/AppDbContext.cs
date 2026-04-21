using Microsoft.EntityFrameworkCore;
using MarketingNotificationService.Data.Entities;

namespace MarketingNotificationService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<EmailLog> EmailLogs => Set<EmailLog>();
    public DbSet<PlacementDataLog> PlacementDataLogs => Set<PlacementDataLog>();
    public DbSet<GraduatesCountLog> GraduatesCountLogs => Set<GraduatesCountLog>();
}
