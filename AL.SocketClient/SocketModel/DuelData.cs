#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents a duel challenge received by a character.
/// </summary>
public sealed record DuelData
{
    /// <summary>
    ///     The event: <c>chellenge</c>, spelled as the server spells it.
    /// </summary>
    [JsonPropertyName("event")]
    public string Event { get; init; } = null!;

    /// <summary>The name of the character who challenged.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;
}