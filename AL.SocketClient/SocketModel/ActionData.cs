#region
using System.Text.Json.Serialization;
using AL.Core.Interfaces;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the data received when an action is taken.
/// </summary>
/// <seealso cref="IPoint" />
public record ActionData : IPoint
{
    /// <summary>The id of the entity who attacked.</summary>
    [JsonPropertyName("attacker")]
    public string AttackerId { get; init; } = null!;

    /// <summary>
    ///     If populated, the conditions this hit applies (e.g. "poisoned", "burned", "woven", "stunned").
    /// </summary>
    public string[]? Conditions { get; init; }

    /// <summary>
    ///     The amount of damage this action did/will result in.
    /// </summary>
    public float Damage { get; init; }

    /// <summary>
    ///     The amount of time it will take the projectile to reach the target, in milliseconds.
    /// </summary>
    public float ETA { get; init; }

    /// <summary>
    ///     The amount of healing this action did/will result in.
    /// </summary>
    public float Heal { get; init; }

    /// <summary>
    ///     Whether the projectile is instant, with an <see cref="ETA" /> of 0.
    /// </summary>
    public bool Instant { get; init; }

    /// <summary>TODO: unknown</summary>
    public float M { get; init; }

    /// <summary>
    ///     Whether the action is beneficial (heal or buff) rather than damage.
    /// </summary>
    public bool Positive { get; init; }

    /// <summary>If populated, the name of the projectile.</summary>
    public string? Projectile { get; init; }

    /// <summary>If populated, a unique id for the projectile.</summary>
    [JsonPropertyName("pid")]
    public string? ProjectileId { get; init; }

    /// <summary>
    ///     If populated, the reflected damage amount (present only on a reflected projectile).
    /// </summary>
    public float Reflect { get; init; }

    /// <summary>
    ///     Describes the source of the action. "attack", "3shot", etc
    /// </summary>
    public string? Source { get; init; }

    /// <summary>
    ///     The id of the entity that is the target of this action.
    /// </summary>
    public string Target { get; init; } = null!;

    /// <summary>
    ///     The type of action. Generally the same as <see cref="Source" />
    /// </summary>
    public string? Type { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    /// <summary>The map the attacker was on when it fired.</summary>
    public string? Map { get; init; }

    /// <summary>The instance the attacker was in when it fired.</summary>
    public string? In { get; init; }

    /// <summary>
    ///     If populated, how far to the side of the attacker this shot leaves from, in a volley that fans out.
    /// </summary>
    [JsonPropertyName("origin_offset")]
    public float? OriginOffset { get; init; }

    /// <summary>
    ///     If populated, the offhand shield a shield slam was cast with.
    /// </summary>
    public ActionShield? Shield { get; init; }

    [JsonIgnore]
    public DateTime Created { get; } = DateTime.UtcNow;

    public virtual bool Equals(IPoint? other) => IPoint.Comparer.Equals(this, other);
}

/// <summary>Represents the shield a shield slam was cast with.</summary>
public sealed record ActionShield
{
    /// <summary>The level of the shield.</summary>
    public int Level { get; init; }

    /// <summary>The name of the shield item.</summary>
    public string Name { get; init; } = null!;
}
