#region
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents a frame of the tavern's poker table. A <c>state</c> frame carries the whole table; a <c>cards</c> frame
///     carries only the hole cards dealt to this character.
/// </summary>
public sealed record PokerData
{
    /// <summary>The kind of frame: <c>state</c> or <c>cards</c>.</summary>
    [JsonPropertyName("event")]
    public string Event { get; init; } = null!;

    /// <summary>
    ///     If populated, how long a decision may take, in milliseconds.
    /// </summary>
    [JsonPropertyName("action_ms")]
    public int? ActionMs { get; init; }

    /// <summary>
    ///     If populated, how long the personal time bank lasts, in milliseconds.
    /// </summary>
    [JsonPropertyName("bank_ms")]
    public int? BankMs { get; init; }

    /// <summary>If populated, the small and big blind.</summary>
    [JsonPropertyName("blinds")]
    public IReadOnlyList<long>? Blinds { get; init; }

    /// <summary>If populated, the smallest and largest buy-in.</summary>
    [JsonPropertyName("buyin")]
    public IReadOnlyList<long>? BuyIn { get; init; }

    /// <summary>
    ///     If populated, the seat index that holds the dealer button.
    /// </summary>
    [JsonPropertyName("button")]
    public int? Button { get; init; }

    /// <summary>
    ///     If populated, the hole cards dealt to this character, on a <c>cards</c> frame.
    /// </summary>
    [JsonPropertyName("cards")]
    public IReadOnlyList<string>? Cards { get; init; }

    /// <summary>
    ///     If populated, the hand being played, or null between hands.
    /// </summary>
    [JsonPropertyName("hand")]
    public JsonObject? Hand { get; init; }

    /// <summary>If populated, how many hands the table has dealt.</summary>
    [JsonPropertyName("hands")]
    public int? Hands { get; init; }

    /// <summary>If populated, the recent hand log lines.</summary>
    [JsonPropertyName("log")]
    public JsonArray? Log { get; init; }

    /// <summary>
    ///     If populated, the hand number, on a <c>cards</c> frame.
    /// </summary>
    [JsonPropertyName("n")]
    public int? HandNumber { get; init; }

    /// <summary>
    ///     If populated, the milliseconds until the next hand is dealt.
    /// </summary>
    [JsonPropertyName("next")]
    public long? Next { get; init; }

    /// <summary>
    ///     If populated, the server's clock when it sent the frame, in UTC unix milliseconds.
    /// </summary>
    [JsonPropertyName("now")]
    public long? Now { get; init; }

    /// <summary>
    ///     If populated, the percentage of each pot the house keeps.
    /// </summary>
    [JsonPropertyName("rake")]
    public float? Rake { get; init; }

    /// <summary>
    ///     If populated, the most the house keeps from one pot.
    /// </summary>
    [JsonPropertyName("rake_cap")]
    public long? RakeCap { get; init; }

    /// <summary>
    ///     If populated, how close a character must stand to sit on a stool.
    /// </summary>
    [JsonPropertyName("reach")]
    public float? Reach { get; init; }

    /// <summary>
    ///     If populated, each seat's state, with a null for an empty seat.
    /// </summary>
    [JsonPropertyName("seats")]
    public JsonArray? Seats { get; init; }

    /// <summary>
    ///     If populated, where a seated character stands, relative to the table, one entry per seat.
    /// </summary>
    [JsonPropertyName("stools")]
    public IReadOnlyList<IReadOnlyList<float>>? Stools { get; init; }

    /// <summary>
    ///     If populated, the server tier of the table, which sets its blinds.
    /// </summary>
    [JsonPropertyName("tier")]
    public string? Tier { get; init; }

    /// <summary>If populated, the x position of the table.</summary>
    [JsonPropertyName("x")]
    public float? X { get; init; }

    /// <summary>If populated, the y position of the table.</summary>
    [JsonPropertyName("y")]
    public float? Y { get; init; }
}