namespace AL.Data.Monsters;

/// <summary>
///     Represents the tuning of a rescue monster, the holiday Reindeer: it spawns nearly frozen, every player hit on it
///     heals instead of hurts, and a full health bar ends it as a cooperative kill.
/// </summary>
public record GMonsterRescue
{
    /// <summary>
    ///     The fraction of its maximum health a fresh one spawns with.
    /// </summary>
    public float Start { get; init; }

    /// <summary>
    ///     The fraction of its health the cold takes back every second.
    /// </summary>
    public float Drain { get; init; }

    /// <summary>
    ///     The fraction of its maximum health the cold never drains it below.
    /// </summary>
    public float Floor { get; init; }
}