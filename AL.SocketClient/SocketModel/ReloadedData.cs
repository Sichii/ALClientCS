#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the notice that the server reloaded its code while running.
/// </summary>
public sealed record ReloadedData
{
    /// <summary>What changed, or empty.</summary>
    [JsonPropertyName("change")]
    public string Change { get; init; } = string.Empty;
}