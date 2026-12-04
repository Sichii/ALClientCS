#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the call-cost report the server sends when asked for it.
/// </summary>
public sealed record CcReportData
{
    /// <summary>
    ///     The call cost the character has used in the current window.
    /// </summary>
    [JsonPropertyName("calls")]
    public int Calls { get; init; }

    /// <summary>The call cost the character may use in the window.</summary>
    [JsonPropertyName("climit")]
    public int Limit { get; init; }

    /// <summary>
    ///     The call cost the character has used since logging in.
    /// </summary>
    [JsonPropertyName("total")]
    public long Total { get; init; }
}