#region
using System.Text.Json.Serialization;
using AL.Core.Definitions;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the data received when an entity is hit.
/// </summary>
/// <remarks>
///     The server emits six mutually incompatible shapes on this event (normal, reflect, evade, miss, avoid and burn
///     tick), so every field below the near-universal <c>hid</c>, <c>id</c> and <c>source</c> is optional.
/// </remarks>
public sealed record HitData
{
    /// <summary>
    ///     Whether or not this hit was part of an area-of-effect attack such as cleave or shadowstrike.
    /// </summary>
    [JsonPropertyName("aoe")]

    // ReSharper disable once InconsistentNaming
    public bool? AOE { get; init; }

    /// <summary>
    ///     TODO: Unsure, I see it a lot for heal projectiles when the target moves a long distance away from their initial
    ///     location (so they avoided the projectile?), but the target still gets healed.
    /// </summary>
    public bool Avoid { get; init; }

    /// <summary>
    ///     If populated, the critical damage multiplier applied to this hit.
    /// </summary>
    public float? Crit { get; init; }

    /// <summary>
    ///     The amount of damage returned to the attacker from this hit.
    ///     <br />
    ///     DReturn is <see cref="AL.Core.Definitions.DamageType.Physical" /> damage only, and this number ignores the source
    ///     entity's armor because this number results from calculating damage on the target entity using it's armor.
    /// </summary>
    public float DReturn { get; init; }

    /// <summary>The amount of damage this hit did.</summary>
    public float Damage { get; init; }

    /// <summary>If populated, the type of damage this hit dealt.</summary>
    [JsonPropertyName("damage_type")]
    public DamageType? DamageType { get; init; }

    /// <summary>
    ///     Whether or not the hit was evaded by <see cref="AL.Core.Definitions.ALAttribute.Evasion" />.
    /// </summary>
    public bool Evade { get; init; }

    /// <summary>
    ///     If populated, the amount of gold moved by this hit. Positive when the attacker stole it, negative when the target
    ///     gained it.
    /// </summary>
    [JsonPropertyName("goldsteal")]
    public float? GoldSteal { get; init; }

    /// <summary>
    ///     If populated, the amount of health restored to the target by this hit.
    /// </summary>
    public float? Heal { get; init; }

    /// <summary>
    ///     The ID of the entity that dealt the hit, not an identifier for the hit itself. Null on a hit with no attacker.
    ///     <br />
    ///     On a burn tick it holds the burner's name, not an entity id.
    /// </summary>
    [JsonPropertyName("hid")]
    public string? HitId { get; init; }

    /// <summary>The ID of the entity that got hit.</summary>
    public string Id { get; init; } = null!;

    /// <summary>
    ///     Whether or not the target entity died from this hit.
    /// </summary>
    public bool Kill { get; init; }

    /// <summary>
    ///     The amount of health restored to the source entity from lifesteal.
    /// </summary>
    public float LifeSteal { get; init; }

    /// <summary>
    ///     If populated, the portion of this hit's damage absorbed by the target's mana shield, taken from their mana instead
    ///     of their health.
    /// </summary>
    [JsonPropertyName("mp_damage")]
    public float? MPDamage { get; init; }

    /// <summary>
    ///     The amount of mana restored to the source entity from manasteal.
    /// </summary>
    public float ManaSteal { get; init; }

    /// <summary>
    ///     Whether or not the attack missed.
    ///     <br />
    ///     TODO: is there a default miss chance, separate from evasion?
    /// </summary>
    public bool Miss { get; init; }

    /// <summary>
    ///     If populated, the target's running combo counter - how many hits in a row it has taken.
    /// </summary>
    public int? Mobbing { get; init; }

    /// <summary>
    ///     If populated, the name of the projectile that caused this hit.
    /// </summary>
    public string? Projectile { get; init; }

    /// <summary>
    ///     If populated, the unique id of the projectile that caused this hit.
    /// </summary>
    [JsonPropertyName("pid")]
    public string? ProjectileId { get; init; }

    /// <summary>
    ///     The amount of damage returned to the attacker from this hit.
    ///     <br />
    ///     Reflect is for <see cref="AL.Core.Definitions.DamageType.Magical" /> damage only, and this number ignores the
    ///     source entity's resistance because this number results from calculating damage on the target entity using it's
    ///     resistance.
    /// </summary>
    public float Reflect { get; init; }

    /// <summary>
    ///     If populated, the shield that absorbed part of this hit: <c>mshield</c> or <c>aether_shield</c>.
    /// </summary>
    [JsonPropertyName("shield_reaction")]
    public string? ShieldReaction { get; init; }

    /// <summary>
    ///     Whether or not this hit was from a rogue's sneak attack.
    /// </summary>
    public bool Sneak { get; init; }

    /// <summary>
    ///     The source of this hit. Generally a skill name. Null on a reflect hit.
    /// </summary>
    public string? Source { get; init; }

    /// <summary>
    ///     Whether or not this hit was splash damage from an attack aimed at another entity.
    /// </summary>
    public bool? Splash { get; init; }

    /// <summary>
    ///     If populated, the ids of every entity stacked on the same tile as the target, all of which took this hit.
    /// </summary>
    public string[]? Stacked { get; init; }

    /// <summary>
    ///     If populated, the x coordinate the shot that landed this hit was aimed at. Sent on an avoided hit alone, where the
    ///     target outran the projectile and the blow landed on open ground.
    /// </summary>
    public float? X { get; init; }

    /// <summary>
    ///     If populated, the y coordinate the shot that landed this hit was aimed at, paired with <see cref="X" />.
    /// </summary>
    public float? Y { get; init; }

    /// <summary>
    ///     Whether the hit landed on a target the attacker did not aim at, such as an ally caught in a cleave.
    /// </summary>
    public bool Unintentional { get; init; }

    /// <summary>
    ///     Whether this hit froze the target solid with deep freeze.
    /// </summary>
    [JsonPropertyName("deepfreeze")]
    public bool DeepFreeze { get; init; }

    /// <summary>
    ///     Whether this hit was a purify, which strips the target's conditions.
    /// </summary>
    public bool Purify { get; init; }

    /// <summary>
    ///     If populated, the proc that added to this hit, such as <c>sugarrush</c>.
    /// </summary>
    public string? Trigger { get; init; }

    /// <summary>
    ///     If populated, the name of the paladin whose oath took part of this hit's damage.
    /// </summary>
    public string? Guardian { get; init; }

    /// <summary>
    ///     If populated, the damage a guardian's oath redirected off the target.
    /// </summary>
    public float? Redirected { get; init; }

    /// <summary>
    ///     If populated, the mana the guardian recovered from the redirected damage.
    /// </summary>
    [JsonPropertyName("guardian_mp")]
    public float? GuardianMP { get; init; }

    /// <summary>
    ///     If populated, the mana a shield restored to the target from this hit.
    /// </summary>
    [JsonPropertyName("mp_restored")]
    public float? MPRestored { get; init; }
}
