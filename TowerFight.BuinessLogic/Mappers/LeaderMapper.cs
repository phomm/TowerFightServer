using TowerFight.BusinessLogic.Data.Models;
using TowerFight.BusinessLogic.Models;
using Riok.Mapperly.Abstractions;
using System.Globalization;

namespace TowerFight.BusinessLogic.Mappers;

[Mapper]
public partial class LeaderMapper
{
    [MapProperty(nameof(LeaderDao.TimeStamp), nameof(Leader.Date))]
    public partial Leader Map(LeaderDao dao);
    public partial LeaderResponse Map(Leader dao);

    [UserMapping]
    private static string MapDate(DateTimeOffset timestamp) =>
        timestamp.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static IReadOnlyList<Leader> MapDaos(IReadOnlyList<LeaderDao> input)
    {
        var mapper = new LeaderMapper();
        return [.. input.Select(mapper.Map)];
    }

    public static IReadOnlyList<LeaderResponse> MapList(IEnumerable<Leader> input)
    {
        var mapper = new LeaderMapper();
        return [.. input.Select(mapper.Map).Select((l, i) => l with { Number = i + 1, Bonus = l.Bonus ?? "" })];
    }
}
