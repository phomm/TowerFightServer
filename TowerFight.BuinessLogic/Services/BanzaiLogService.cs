using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using TowerFight.BusinessLogic.Data;
using TowerFight.BusinessLogic.Data.Models;
using TowerFight.BusinessLogic.Models;

namespace TowerFight.BusinessLogic.Services;

public interface IBanzaiLogService
{
    Task InsertAsync(Guid guid, string entry, CancellationToken cancellationToken);
    Task<IReadOnlyList<BanzaiRun>> GetGroupedAsync(CancellationToken cancellationToken);
}

public sealed class BanzaiLogService(
    IDbContextFactory<AppDbContext> dbContextFactory,
    ILogger<BanzaiLogService> logger) : IBanzaiLogService
{
    private static readonly Regex NumberPattern = new(@"\d+(?:[.,]\d+)*", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public async Task InsertAsync(Guid guid, string entry, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating database context to insert Banzai log for {Guid}.", guid);
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await context.BanzaiLogs.AddAsync(new BanzaiLogDao
        {
            Guid = guid,
            Entry = entry,
            TimeStamp = DateTimeOffset.UtcNow
        }, cancellationToken);

        logger.LogInformation("Saving Banzai log for {Guid} to the database.", guid);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Banzai log for {Guid} saved to the database.", guid);
    }

    public async Task<IReadOnlyList<BanzaiRun>> GetGroupedAsync(CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var entries = await context.BanzaiLogs
            .AsNoTracking()
            .OrderBy(x => x.TimeStamp)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return entries
            .GroupBy(x => x.Guid)
            .OrderByDescending(group => group.Max(x => x.TimeStamp))
            .Select(group => new BanzaiRun
            {
                Guid = group.Key,
                Events = group
                    .GroupBy(x => NormalizeEntry(x.Entry))
                    .Select(eventGroup => new BanzaiEvent
                    {
                        Entry = eventGroup.Key,
                        Count = eventGroup.Count()
                    })
                    .OrderByDescending(x => x.Count)
                    .ThenBy(x => x.Entry)
                    .ToList()
            })
            .ToList();
    }

    private static string NormalizeEntry(string entry) => NumberPattern.Replace(entry.Trim(), "{number}");
}
