#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents a change to the character's friend list.
/// </summary>
public sealed record FriendData
{
    /// <summary>
    ///     The kind of change: <c>request</c>, <c>new</c> or <c>lost</c>.
    /// </summary>
    [JsonPropertyName("event")]
    public string Event { get; init; } = null!;

    /// <summary>
    ///     If populated, the name of the character that sent the request or became a friend.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    ///     If populated, the whole friend list after the change.
    /// </summary>
    [JsonPropertyName("friends")]
    public IReadOnlyList<string>? Friends { get; init; }
}