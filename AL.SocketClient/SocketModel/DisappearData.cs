#region
using System.Text.Json.Serialization;
using AL.Core.Definitions;
using AL.Core.Geometry;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the data received when an entity disappears.
/// </summary>
public sealed record DisappearData
{
    /// <summary>
    ///     GUI related. The effect that plays to make the entity disappear.
    /// </summary>
    public DisappearEffect Effect { get; init; }

    /// <summary>The ID of the entity disappearing.</summary>
    public string Id { get; init; } = null!;

    /// <summary>
    ///     Whether or not the target disappeared because they became invisible.
    /// </summary>
    [JsonPropertyName("invis")]
    public bool Invisible { get; init; }

    /// <summary>
    ///     The remover's luck multiplier, sent when a monster is removed.
    /// </summary>
    [JsonPropertyName("luckm")]
    public float LuckM { get; init; }

    /// <summary>
    ///     If populated, each contributor's accumulated points by character name, for a cooperative monster's removal.
    /// </summary>
    [JsonPropertyName("points")]
    public IReadOnlyDictionary<string, float>? Points { get; init; }

    /// <summary>The reason the entity disappeared.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>
    ///     Whether the entity only left the character's view, rather than leaving the map.
    /// </summary>
    public bool Outside { get; init; }

    /// <summary>
    ///     If populated, the name of the skill a refused attack or heal was aimed with, sent with the <c>not_there</c> reason.
    /// </summary>
    public string? Place { get; init; }

    /// <summary>
    ///     If populated, the entity transported to another map.
    ///     <br />
    ///     This is the accessor of the map they transported to.
    /// </summary>
    [JsonPropertyName("to")]
    public string? ToMap { get; init; }

    /// <summary>
    ///     If populated, the entity transported to another map.
    ///     <br />
    ///     This is the orientation they had as they appeared in the new map.
    /// </summary>
    [JsonIgnore]
    public Orientation? ToOrientation { get; internal set; }

    /// <summary>
    ///     If populated, the entity transported to another map.
    ///     <br />
    ///     This is id of the spawn they teleported to.
    /// </summary>
    [JsonIgnore]
    public int? ToSpawnId { get; internal set; }
}