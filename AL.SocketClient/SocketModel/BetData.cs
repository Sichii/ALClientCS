#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the roulette bet another character placed in the tavern.
/// </summary>
public sealed record BetData
{
    /// <summary>The name of the bettor.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <summary>The game the bet was placed in, <c>roulette</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = null!;

    /// <summary>The odds the bet was placed at.</summary>
    [JsonPropertyName("odds")]
    public float Odds { get; init; }

    /// <summary>The gold staked.</summary>
    [JsonPropertyName("gold")]
    public long Gold { get; init; }
}