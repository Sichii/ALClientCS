#region
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using AL.APIClient.Definitions;
using AL.Core.Definitions;
using AL.Core.Interfaces;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the data received when first loading into the server.
/// </summary>
public record WelcomeData : IInstancedLocation
{
    /// <summary>
    ///     If populated, you logged into a character and this is it's data.
    /// </summary>
    public CharacterData? Character { get; init; }

    /// <summary>The type of server.</summary>
    public GamePlayMode GamePlay { get; init; }

    [JsonPropertyName("name")]
    public ServerId Identifier { get; init; }

    public string In { get; init; } = null!;

    /// <summary>
    ///     If populated, the instance info of the map the character will load into.
    /// </summary>
    [JsonPropertyName("info")]
    public JsonObject? InstanceInfo { get; init; }

    public string Map { get; init; } = null!;

    /// <summary>Whether or not this is a PvP server.</summary>
    public bool PvP { get; init; }

    public ServerRegion Region { get; init; }

    /// <summary>The version of the game data the server runs.</summary>
    public int Version { get; init; }

    /// <summary>
    ///     If populated, the server's event and boss data at the moment of connecting. The <c>start</c> frame repeats it.
    /// </summary>
    [JsonPropertyName("S")]
    public EventAndBossData? EventAndBossInfo { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    public virtual bool Equals(IPoint? other) => IPoint.Comparer.Equals(this, other);

    public virtual bool Equals(ILocation? other) => ILocation.Comparer.Equals(this, other);
}