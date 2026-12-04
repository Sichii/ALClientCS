#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.Model;

/// <summary>
///     Represents a duel the server lists in its event data: the two sides and the instance they fight in.
/// </summary>
public sealed record DuelInfo
{
    /// <summary>
    ///     Whether the fight has started. It is false while the sides get ready.
    /// </summary>
    [JsonPropertyName("active")]
    public bool Active { get; init; }

    /// <summary>The names on the challenger's side.</summary>
    [JsonPropertyName("a")]
    public IReadOnlyList<string> SideA { get; init; } = [];

    /// <summary>The names on the challenged side.</summary>
    [JsonPropertyName("b")]
    public IReadOnlyList<string> SideB { get; init; } = [];

    /// <summary>
    ///     The name of the character who issued the challenge.
    /// </summary>
    [JsonPropertyName("challenger")]
    public string Challenger { get; init; } = null!;

    /// <summary>
    ///     The duel's id, which is also the name of its instance.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = null!;

    /// <summary>The instance the duel is fought in.</summary>
    [JsonPropertyName("instance")]
    public string Instance { get; init; } = null!;

    /// <summary>The seconds left on the current phase.</summary>
    [JsonPropertyName("seconds")]
    public int Seconds { get; init; }

    /// <summary>The name of the character who was challenged.</summary>
    [JsonPropertyName("vs")]
    public string Versus { get; init; } = null!;
}