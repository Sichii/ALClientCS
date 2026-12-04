#region
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the gift a patron's market round handed the character.
/// </summary>
public sealed record MerritGiftData
{
    /// <summary>The id of the receipt.</summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = null!;

    /// <summary>The receipt: what was given and to whom.</summary>
    [JsonPropertyName("receipt")]
    public JsonObject? Receipt { get; init; }
}