#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>Represents a friend coming online.</summary>
public sealed record OnlineData
{
    /// <summary>The friend's character name.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <summary>The server the friend is on.</summary>
    [JsonPropertyName("server")]
    public string Server { get; init; } = null!;
}