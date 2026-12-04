#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents a restriction the server announces on the character, such as a PvP block.
/// </summary>
public sealed record BlockerData
{
    /// <summary>The kind of restriction, such as <c>pvp</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = null!;

    /// <summary>
    ///     Whether the restriction lets the character through.
    /// </summary>
    [JsonPropertyName("allow")]
    public bool Allow { get; init; }
}