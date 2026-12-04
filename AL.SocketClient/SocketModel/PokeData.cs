#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>Represents a character poking another one.</summary>
public sealed record PokeData
{
    /// <summary>The name of the character poked.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <summary>The level of the poked character.</summary>
    [JsonPropertyName("level")]
    public int Level { get; init; }

    /// <summary>The name of the character that poked.</summary>
    [JsonPropertyName("who")]
    public string Who { get; init; } = null!;
}