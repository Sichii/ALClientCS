#region
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.Model;

/// <summary>
///     Represents a line of text the server sends with its phrase id and arguments, so a client can translate it.
/// </summary>
public sealed record PhraseMessage
{
    /// <summary>If populated, the English text.</summary>
    public string? Message { get; init; }

    /// <summary>
    ///     The id of the phrase in the server's language catalog.
    /// </summary>
    public string? Phrase { get; init; }

    /// <summary>
    ///     If populated, the values the phrase is filled with.
    /// </summary>
    [JsonPropertyName("phrase_args")]
    public JsonObject? PhraseArgs { get; init; }
}