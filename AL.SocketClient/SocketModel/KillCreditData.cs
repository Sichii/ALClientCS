#region
using System.Text.Json.Serialization;
using AL.SocketClient.Model;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents authoritative kill credit for a monster, more reliable than inferring a kill from the <c>death</c>
///     event.
/// </summary>
public sealed record KillCreditData
{
    /// <summary>
    ///     The monster type id that was credited (e.g. "goo", "crab", "bee").
    /// </summary>
    [JsonPropertyName("mtype")]
    public string MonsterType { get; init; } = null!;

    /// <summary>
    ///     The monster a killing hit just removed, as the client last saw it, burn ticks included. Filled in by the client,
    ///     never on the wire; null when no killing hit arrived since the last entities frame. A monster killed by another
    ///     monster gets null: that hit rides in the next entities frame, after the credit has gone out.
    /// </summary>
    [JsonIgnore]
    public Monster? Monster { get; init; }
}