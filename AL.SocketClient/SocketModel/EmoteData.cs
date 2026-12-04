#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents an emote another character played, such as the one a skill carries.
/// </summary>
public sealed record EmoteData
{
    /// <summary>The emote's name.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <summary>The name of the character that played it.</summary>
    [JsonPropertyName("player")]
    public string Player { get; init; } = null!;

    /// <summary>
    ///     If populated, the name of the character it was aimed at.
    /// </summary>
    [JsonPropertyName("target")]
    public string? Target { get; init; }

    /// <summary>Which of the emote's variations to play.</summary>
    [JsonPropertyName("variation")]
    public int Variation { get; init; }
}