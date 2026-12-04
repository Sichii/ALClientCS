#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents an act of a town citizen or a tavern dealer, sent to everyone in view.
/// </summary>
public sealed record CitizenData
{
    /// <summary>
    ///     The kind of act: <c>route_marks</c>, <c>repair</c>, <c>lamp</c> or <c>dealer</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = null!;

    /// <summary>
    ///     If populated, the dealer's act, such as <c>say</c>.
    /// </summary>
    [JsonPropertyName("act")]
    public string? Act { get; init; }

    /// <summary>
    ///     If populated, the destination a route mark points to.
    /// </summary>
    [JsonPropertyName("destination")]
    public string? Destination { get; init; }

    /// <summary>
    ///     If populated, where a route mark starts, as x and y.
    /// </summary>
    [JsonPropertyName("from")]
    public IReadOnlyList<float>? From { get; init; }

    /// <summary>If populated, the id of the dealer.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>If populated, the key of the line a dealer says.</summary>
    [JsonPropertyName("line")]
    public string? Line { get; init; }

    /// <summary>
    ///     If populated, the id of the entity a repair is aimed at.
    /// </summary>
    [JsonPropertyName("target")]
    public string? Target { get; init; }

    /// <summary>If populated, where a route mark ends, as x and y.</summary>
    [JsonPropertyName("to")]
    public IReadOnlyList<float>? To { get; init; }

    /// <summary>If populated, the x position of the act.</summary>
    [JsonPropertyName("x")]
    public float? X { get; init; }

    /// <summary>If populated, the y position of the act.</summary>
    [JsonPropertyName("y")]
    public float? Y { get; init; }
}