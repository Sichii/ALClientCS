#region
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the live state of an instanced map, which the server sends to everyone in it each second. Today that is
///     a duel arena.
/// </summary>
public sealed record MapInfoData
{
    /// <summary>
    ///     If populated, the seconds left on the duel's current phase.
    /// </summary>
    [JsonPropertyName("seconds")]
    public int? Seconds { get; init; }

    /// <summary>
    ///     If populated, a summary of each character on side A.
    /// </summary>
    [JsonPropertyName("A")]
    public JsonArray? SideA { get; init; }

    /// <summary>
    ///     If populated, a summary of each character on side B.
    /// </summary>
    [JsonPropertyName("B")]
    public JsonArray? SideB { get; init; }
}