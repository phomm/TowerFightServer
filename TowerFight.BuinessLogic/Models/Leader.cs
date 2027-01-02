namespace TowerFight.BusinessLogic.Models;

public record Leader
{
    //public int Number { get; init; }
    public byte Difficulty { get; init;}
    public int Score { get; init; }
    public string Name { get; init; }
    public Guid Guid { get; init; }
    public string? Bonus { get; init; }
    public string? Date { get; init; }
}
