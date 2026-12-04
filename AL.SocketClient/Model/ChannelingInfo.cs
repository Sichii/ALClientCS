#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.Model;

/// <summary>
///     Provides information about the channeling of a skill.
/// </summary>
public sealed record ChannelingInfo
{
    /// <summary>The remaining MS needed to complete channeling.</summary>
    [JsonPropertyName("ms")]
    public float RemainingMS { get; init; }

    /// <summary>
    ///     If populated, the name of the character the channel comes from, such as the priest reviving a gravestone.
    /// </summary>
    [JsonPropertyName("f")]
    public string? From { get; init; }
}
