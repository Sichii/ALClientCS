#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the data received when a character earns an achievement.
/// </summary>
public sealed record AchievementSuccessData
{
    /// <summary>The key of the achievement that was earned.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;
}