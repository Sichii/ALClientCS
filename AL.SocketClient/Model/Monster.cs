#region
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using AL.Core.Definitions;
using AL.SocketClient.Definitions;
#endregion

namespace AL.SocketClient.Model;

/// <summary>Represents a monster entity.</summary>
/// <seealso cref="EntityBase" />
public class Monster : EntityBase, IEquatable<Monster>
{
    /// <summary>
    ///     This monster's part in the daily dungeon, when it is a traveler or an encounter's actor rather than something to
    ///     fight. Null everywhere else.
    /// </summary>
    [JsonPropertyName("cave")]
    [JsonInclude]
    public MonsterCave? Cave { get; protected set; }

    /// <summary>
    ///     Whether kills on this monster count for every attacker, not just the tag holder. Null when the frame did not carry
    ///     it, which is usual: the server sends a soft property only when it differs from the monster's game data.
    /// </summary>
    [JsonPropertyName("cooperative")]
    public bool? Cooperative { get; init; }

    /// <summary>
    ///     If populated, the socket events that rode on this monster's entry, each a <c>[name, payload]</c> array, such as the
    ///     <c>ui</c> heal of a self-healing monster.
    /// </summary>
    [JsonPropertyName("events")]
    public IReadOnlyList<JsonArray>? Events { get; init; }

    /// <summary>
    ///     <b>NULLABLE.</b> If populated, a per-monster drop table as raw <c>[chance, item]</c> tuples, overriding the type's
    ///     defaults. Not interpreted by this client.
    /// </summary>
    [JsonPropertyName("drops")]
    public IReadOnlyList<object>? Drops { get; init; }

    /// <summary>
    ///     The name of the monster. (bee, cutebee, mole, etc...)
    /// </summary>
    [JsonPropertyName("type")]
    public string Name { get; init; } = null!;

    /// <summary>
    ///     Whether every hit on this monster is cut to 1 damage, or 2 on a crit. The server toggles it live (the crab king
    ///     while its big crab lives) and omits it when it equals the monster's definition.
    /// </summary>
    [JsonPropertyName("1hp")]
    [JsonInclude]
    public bool OneHP { get; protected set; }

    /// <summary>If populated, a cave actor's cosmetics.</summary>
    [JsonPropertyName("cx")]
    [JsonInclude]
    public CosmeticInfo? Cosmetics { get; protected set; }

    /// <summary>
    ///     <b>NULLABLE.</b> For a pet or trap, the id of the character that owns it.
    /// </summary>
    [JsonPropertyName("owner")]
    public string? Owner { get; init; }

    /// <summary>Whether this monster is a summoned pet.</summary>
    [JsonPropertyName("pet")]
    public bool Pet { get; init; }

    /// <summary>
    ///     <b>NULLABLE.</b> If this monster is a summoned pet, its given display name. Distinct from <see cref="Name" />,
    ///     which carries the monster <c>type</c> .
    /// </summary>
    [JsonPropertyName("name")]
    public string? PetName { get; init; }

    /// <summary>
    ///     <b>NULLABLE.</b> If populated, the appearance skin overriding this monster's default sprite.
    /// </summary>
    [JsonPropertyName("skin")]
    public string? Skin { get; init; }

    /// <summary>
    ///     If populated, what this monster is wielding. Sent for the daily dungeon's armed actors only - a guard's blade, the
    ///     dark mage's staff, a rogue's daggers - and absent for every ordinary monster.
    /// </summary>
    [JsonPropertyName("slots")]
    [JsonInclude]
    public IReadOnlyDictionary<Slot, SlotItem?>? Slots { get; protected set; }

    /// <summary>Whether this monster is a placed trap.</summary>
    [JsonPropertyName("trap")]
    public bool Trap { get; init; }

    public virtual bool Equals(Monster? other) => Name.Equals(other?.Name) && base.Equals(other);

    public override bool Equals(object? obj) => Equals(obj as Monster);

    public override int GetHashCode() => HashCode.Combine(Name.GetHashCode(), base.GetHashCode());

    /// <summary>
    ///     Merges a later frame into this live monster, its dungeon part included.
    /// </summary>
    /// <param name="other">The later frame.</param>
    /// <remarks>
    ///     A dungeon actor's frame restates its room, side and gear whole, and its side can change mid-sighting. A frame
    ///     without <c>cave</c> says nothing about them.
    /// </remarks>
    /// <exception cref="ArgumentNullException">other</exception>
    public void Update(Monster other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (other.Cave is not null)
        {
            Cave = other.Cave;
            Cosmetics = other.Cosmetics;
            Slots = other.Slots;
        }

        if ((other.PresentFields & EntityUpdateField.OneHP) != 0)
            OneHP = other.OneHP;

        base.Update(other);
    }

    /// <inheritdoc />
    protected override void ApplySoftDefault(EntityUpdateField field, double value)
    {
        if (field == EntityUpdateField.OneHP)
            OneHP = value != 0;
    }
}
