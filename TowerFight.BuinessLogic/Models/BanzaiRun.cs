namespace TowerFight.BusinessLogic.Models;

/// <summary>A game run and the counted event patterns recorded for it.</summary>
public sealed record BanzaiRun
{
    public required Guid Guid { get; init; }
    public required IReadOnlyList<BanzaiEvent> Events { get; init; }
}

/// <summary>A normalized Banzai log event pattern and its occurrence count.</summary>
public sealed record BanzaiEvent
{
    public required string Entry { get; init; }
    public required int Count { get; init; }
}
