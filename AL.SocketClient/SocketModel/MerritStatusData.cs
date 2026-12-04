#region
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents whether the character can receive a patron's gift now.
/// </summary>
public sealed record MerritStatusData
{
    /// <summary>
    ///     Why the character cannot, one entry per reason; empty when it can.
    /// </summary>
    [JsonPropertyName("reasons")]
    public IReadOnlyList<MerritReason> Reasons { get; init; } = [];

    /// <summary>
    ///     If populated, when the next gift can be received, in UTC unix milliseconds.
    /// </summary>
    [JsonPropertyName("next_at")]
    public long? NextAt { get; init; }

    /// <summary>If populated, the character's last receipt.</summary>
    [JsonPropertyName("last")]
    public JsonNode? Last { get; init; }

    /// <summary>
    ///     The server's clock when it sent this, in UTC unix milliseconds.
    /// </summary>
    [JsonPropertyName("server_now")]
    public long ServerNow { get; init; }
}

/// <summary>
///     Represents one reason the character cannot receive a patron's gift.
/// </summary>
public sealed record MerritReason
{
    /// <summary>The reason's code.</summary>
    [JsonPropertyName("code")]
    public string Code { get; init; } = null!;
}