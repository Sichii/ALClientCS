#region
using System.Text.Json.Serialization;
using AL.SocketClient.Model;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents a hardcore server's event data, sent whenever a first-to-achieve award is claimed.
/// </summary>
public sealed record HardcoreInfoData
{
    /// <summary>
    ///     The server's event data, whose <see cref="EventAndBossInfo.Rewards" /> holds the awards.
    /// </summary>
    [JsonPropertyName("E")]
    public EventAndBossData? Events { get; init; }

    /// <summary>
    ///     If populated, the name of the character who just claimed an award.
    /// </summary>
    [JsonPropertyName("achiever")]
    public string? Achiever { get; init; }
}