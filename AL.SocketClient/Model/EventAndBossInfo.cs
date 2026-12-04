#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.Model;

/// <summary>
///     Represents all of the data for ongoing events and bosses for a server.
/// </summary>
public record EventAndBossInfo
{
    /// <summary>
    ///     If populated, the name of the character whose blessing is running on this server.
    /// </summary>
    [JsonPropertyName("blessed_by")]
    public string? BlessedBy { get; init; }

    /// <summary>
    ///     If populated, the minutes the server blessing has left.
    /// </summary>
    [JsonPropertyName("blessed_minutes")]
    public int? BlessedMinutes { get; init; }

    /// <summary>
    ///     If populated, the duels running on this server, keyed by duel id.
    /// </summary>
    [JsonPropertyName("duels")]
    public IReadOnlyDictionary<string, DuelInfo>? Duels { get; init; }

    /// <summary>
    ///     If populated, the minutes a hardcore server's event has left.
    /// </summary>
    [JsonPropertyName("minutes")]
    public int? Minutes { get; init; }

    /// <summary>
    ///     If populated, a hardcore server's first-to-achieve awards: the name of the character who earned each, or null while
    ///     it is unclaimed.
    /// </summary>
    [JsonPropertyName("rewards")]
    public IReadOnlyDictionary<string, string?>? Rewards { get; init; }

    public bool EggHunt { get; init; }

    /// <summary>
    ///     If populated, when each running season with a set end time ends, in UTC unix milliseconds, keyed by season.
    /// </summary>
    [JsonPropertyName("event_ends")]
    public IReadOnlyDictionary<string, long>? EventEnds { get; init; }

    /// <summary>
    ///     If populated, which seasons are on, keyed by season. A season turns false here at its end time.
    /// </summary>
    [JsonPropertyName("event_flags")]
    public IReadOnlyDictionary<string, bool>? EventFlags { get; init; }

    /// <summary>Whether the Halloween event is running.</summary>
    /// <remarks>
    ///     While it is, <c>mrpumpkin</c> and <c>mrgreen</c> are also keys on <see cref="BossInfo" /> - live, or carrying the
    ///     time they next spawn. Off it, they are absent entirely.
    /// </remarks>
    public bool Halloween { get; init; }

    public bool HolidaySeason { get; init; }

    public bool LunarNewYear { get; init; }

    /// <summary>
    ///     When this server runs its scheduled events. Null only before the first snapshot arrives.
    /// </summary>
    public EventSchedule? Schedule { get; init; }

    public bool Valentines { get; init; }

    /// <summary>
    ///     If populated, the Witch's Cipher round.
    /// </summary>
    [JsonPropertyName("witchcipher")]
    public WitchCipherRound? WitchCipher { get; init; }

    /// <summary>
    ///     Contains information about bosses on this server.
    /// </summary>
    /// <remarks>
    ///     Every object-valued key lands here except the ones with a property of their own: <c>schedule</c>,
    ///     <c>event_flags</c>, <c>event_ends</c>, <c>witchcipher</c>, <c>duels</c> and <c>rewards</c>. Timed specials, the
    ///     graveyard and A/B tests are keys too, so filter against <c>GameData.Events</c> to keep only the events.
    /// </remarks>
    [JsonIgnore]
    public IReadOnlyDictionary<string, BossInfo> BossInfo { get; init; } = new Dictionary<string, BossInfo>();

    /// <summary>
    ///     Builds the <c>G.events</c> keys of the seasonal events running on this server.
    /// </summary>
    /// <returns>
    ///     The running events' keys, compared case-insensitively.
    /// </returns>
    public IReadOnlySet<string> GetSeasonalEvents()
    {
        var events = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (EggHunt)
            events.Add("egghunt");

        if (Halloween)
            events.Add("halloween");

        if (HolidaySeason)
            events.Add("holidayseason");

        if (LunarNewYear)
            events.Add("lunarnewyear");

        if (Valentines)
            events.Add("valentines");

        //the anniversary carries its round state rather than a flag, so it arrives among the bosses
        if (BossInfo.ContainsKey("anniversary"))
            events.Add("anniversary");

        return events;
    }
}
