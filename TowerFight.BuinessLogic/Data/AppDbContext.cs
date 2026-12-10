using TowerFight.BusinessLogic.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace TowerFight.BusinessLogic.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<LeaderDao> Leaders { get; init; }
    public DbSet<BanzaiLogDao> BanzaiLogs { get; init; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<LeaderDao>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        builder.Entity<BanzaiLogDao>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });
    }

    public async Task TryMigrateAsync(ILogger logger, CancellationToken cancellationToken = default)
    {
        var canConnect = await Database.CanConnectAsync(cancellationToken);
        if (!canConnect)
        {
            logger.LogError("Failed to connect to the database.");        
        }
        logger.LogInformation("Checking and applying pending database migrations.");
        try
        {
            await Database.MigrateAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while migrating the database.");
        }
    }
}