#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents a character stepping out of invisibility, or being seen.
/// </summary>
public sealed record LightData
{
    /// <summary>The name of the entity that lit up.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <summary>
    ///     Whether the receiving character is the one that was revealed.
    /// </summary>
    [JsonPropertyName("affected")]
    public bool Affected { get; init; }
}