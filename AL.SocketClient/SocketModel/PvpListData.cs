#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the list of recent PvP kills the server sends on request.
/// </summary>
public sealed record PvpListData
{
    /// <summary>The token of the request this answers.</summary>
    [JsonPropertyName("code")]
    public string? Code { get; init; }

    /// <summary>
    ///     The kills, newest first, as killer and victim names.
    /// </summary>
    [JsonPropertyName("list")]
    public IReadOnlyList<IReadOnlyList<string>> Kills { get; init; } = [];
}