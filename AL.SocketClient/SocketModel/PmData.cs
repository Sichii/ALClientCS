#region
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents an inbound private message. The outbound half is <c>WhisperAsync</c>.
/// </summary>
/// <remarks>
///     The server sends this to both ends of a whisper; only <see cref="To" /> tells them apart. A sent message needs no
///     local echo.
/// </remarks>
public sealed record PmData
{
    /// <summary>
    ///     The entity id of the sender. Carries the sender's account owner id rather than a character id on a cross-server
    ///     whisper.
    /// </summary>
    public string Id { get; init; } = null!;

    /// <summary>
    ///     The message text, stripped and truncated to 1200 characters by the server.
    /// </summary>
    public string Message { get; init; } = null!;

    /// <summary>The character name of the sender.</summary>
    public string Owner { get; init; } = null!;

    /// <summary>
    ///     The character name the message was addressed to, populated only on the copy echoed back to the sender. Null
    ///     identifies a message this character received.
    /// </summary>
    public string? To { get; init; }

    /// <summary>
    ///     Whether the whisper is going to a character on another server, so the recipient is not here to answer it.
    /// </summary>
    [JsonPropertyName("xserver")]
    public bool CrossServer { get; init; }

    /// <summary>
    ///     If populated, the id of the phrase in the server's language catalog that <see cref="Message" /> was built from.
    /// </summary>
    [JsonPropertyName("phrase")]
    public string? Phrase { get; init; }

    /// <summary>
    ///     If populated, the values the phrase is filled with.
    /// </summary>
    [JsonPropertyName("phrase_args")]
    public JsonObject? PhraseArgs { get; init; }
}
