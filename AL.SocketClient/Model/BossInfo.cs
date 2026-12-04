#region
using System.Text.Json.Serialization;
using AL.Core.Interfaces;
using AL.Core.Json.SystemTextJson;
#endregion

namespace AL.SocketClient.Model;

/// <summary>Represents information about a boss monster.</summary>
/// <seealso cref="ILocation" />
public record BossInfo : ILocation
{
    /// <summary>
    ///     For the anniversary event, whether the featured player can be reached right now. The server keeps the round on them
    ///     and waits when they cannot be, so false means hold rather than look for somebody else. Absent for a boss.
    /// </summary>
    [JsonPropertyName("available")]
    public bool? Available { get; init; }

    /// <summary>If populated, the remaining HP of the boss.</summary>
    [JsonInclude]
    public float? HP { get; protected set; }

    /// <summary>The accessor of this boss.</summary>
    [JsonIgnore]
    public string Id { get; init; } = null!;

    /// <summary>Whether or not this boss is alive.</summary>
    public bool Live { get; init; }

    /// <summary>
    ///     If populated, the name of the map this boss is on.
    /// </summary>
    #pragma warning disable 8766
    public string? Map { get; init; }
    #pragma warning restore 8766

    /// <summary>If populated, the maximum hp of the boss.</summary>
    [JsonPropertyName("max_hp")]
    [JsonInclude]
    public float? MaxHP { get; protected set; }

    /// <summary>
    ///     For the anniversary event, the round that is running. Absent for a boss, which has no rounds.
    /// </summary>
    /// <seealso cref="Condition.Round" />
    [JsonPropertyName("round")]
    public long? Round { get; init; }

    /// <summary>
    ///     If populated, when a dead seasonal boss next spawns, in UTC.
    /// </summary>
    /// <remarks>
    ///     Sent once, when the respawn timer starts; the server drops the entry from every snapshot after. See
    ///     <c>ALClient.BossSpawns</c>, which keeps it.
    /// </remarks>
    [JsonPropertyName("spawn")]
    [JsonConverter(typeof(LenientDateTimeConverter))]
    public DateTime? Spawn { get; init; }

    /// <summary>If populated, the current target of the boss.</summary>
    public string? Target { get; init; }

    /// <summary>
    ///     If populated, the X coordinate of the boss. Absent while it is dead, and for a boss the server does not locate (the
    ///     tiger, a timed special, goobrawl, an A/B test).
    /// </summary>
    public float? X { get; init; }

    /// <summary>
    ///     If populated, the Y coordinate of the boss, paired with <see cref="X" />.
    /// </summary>
    public float? Y { get; init; }

    /// <summary>
    ///     If populated, when a timed special ends: the boss's despawn time, goobrawl's end, an A/B test's end, or the
    ///     graveyard gargoyle's end.
    /// </summary>
    [JsonPropertyName("end")]
    [JsonConverter(typeof(LenientDateTimeConverter))]
    public DateTime? End { get; init; }

    /// <summary>If populated, when the graveyard event started.</summary>
    [JsonPropertyName("start")]
    [JsonConverter(typeof(LenientDateTimeConverter))]
    public DateTime? Start { get; init; }

    /// <summary>If populated, the graveyard wave that is running.</summary>
    [JsonPropertyName("wave")]
    public int? Wave { get; init; }

    /// <summary>
    ///     If populated, how many waves the graveyard has in all.
    /// </summary>
    [JsonPropertyName("waves")]
    public int? Waves { get; init; }

    /// <summary>
    ///     If populated, how many graveyard monsters are left in the wave.
    /// </summary>
    [JsonPropertyName("left")]
    public int? Left { get; init; }

    /// <summary>Whether the graveyard gargoyle is up.</summary>
    [JsonPropertyName("gargoyle")]
    public bool Gargoyle { get; init; }

    /// <summary>
    ///     If populated, when sign-ups for the A/B test close.
    /// </summary>
    [JsonPropertyName("signup_end")]
    [JsonConverter(typeof(LenientDateTimeConverter))]
    public DateTime? SignupEnd { get; init; }

    /// <summary>If populated, team A's score in the A/B test.</summary>
    [JsonPropertyName("A")]
    public int? ScoreA { get; init; }

    /// <summary>If populated, team B's score in the A/B test.</summary>
    [JsonPropertyName("B")]
    public int? ScoreB { get; init; }

    /// <summary>
    ///     If populated, the A/B test's id, which a character's sign-up is matched against.
    /// </summary>
    [JsonPropertyName("id")]
    public string? TestId { get; init; }

    /// <summary>
    ///     The X coordinate as <see cref="IPoint" /> reads it: 0 when the server sent none.
    /// </summary>
    float IPoint.X => X ?? 0f;

    /// <summary>
    ///     The Y coordinate as <see cref="IPoint" /> reads it: 0 when the server sent none.
    /// </summary>
    float IPoint.Y => Y ?? 0f;

    public virtual bool Equals(IPoint? other) => IPoint.Comparer.Equals(this, other);

    public virtual bool Equals(ILocation? other) => ILocation.Comparer.Equals(this, other);

    public void SetFullHP(float maxHP)
    {
        HP = maxHP;
        MaxHP = maxHP;
    }
}
