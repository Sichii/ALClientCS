#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents one tavern frame. The info reply and the bet, won and lost broadcasts share one event name, so
///     <see cref="Event" /> tells them apart.
/// </summary>
public sealed record TavernData
{
    /// <summary>The bet's direction, <c>up</c> or <c>down</c>.</summary>
    [JsonPropertyName("dir")]
    public string? Direction { get; init; }

    /// <summary>
    ///     On an <c>info</c> frame, the percentage of a win's profit the house keeps. Steps down as the bank grows: 2 at or
    ///     below a billion, then 1.5, 1 and 0.5.
    /// </summary>
    [JsonPropertyName("edge")]
    public float Edge { get; init; }

    /// <summary>
    ///     The kind of frame: <c>info</c> is the reply to a query, and <c>bet</c>, <c>won</c> and <c>lost</c> are broadcast to
    ///     everyone in the tavern.
    /// </summary>
    /// <remarks>
    ///     Null on the raw bet record the roulette handler echoes to the bettor, which has a <c>state</c> instead. Keep the
    ///     literal on the left when comparing.
    /// </remarks>
    [JsonPropertyName("event")]
    public string? Event { get; init; }

    /// <summary>
    ///     The stake on a <c>bet</c> or <c>lost</c> frame, and the gross win on a <c>won</c> frame.
    /// </summary>
    [JsonPropertyName("gold")]
    public long Gold { get; init; }

    /// <summary>
    ///     On an <c>info</c> frame, the largest net win the bank will cover: 40% of <c>S.gold - house_debt()</c>. The bet
    ///     handler refuses anything above it.
    /// </summary>
    /// <remarks>
    ///     Moves with every player's open bets, because <c>house_debt</c> sums what the house stands to lose server-wide.
    /// </remarks>
    [JsonPropertyName("max")]
    public long Max { get; init; }

    /// <summary>
    ///     The bettor a <c>bet</c>, <c>won</c> or <c>lost</c> frame is about.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    ///     Profit after the house edge and the stake, on a <c>won</c> frame only.
    /// </summary>
    [JsonPropertyName("net")]
    public long Net { get; init; }

    /// <summary>The number that was bet on.</summary>
    [JsonPropertyName("num")]
    public float Number { get; init; }

    /// <summary>
    ///     The game the frame is about; <c>dice</c> for everything this client sends.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    ///     The id of a roulette bet, on the receipt the server sends the bettor.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    ///     The pocket or colour a roulette bet is placed on, as sent.
    /// </summary>
    [JsonPropertyName("odds")]
    public string? Odds { get; init; }

    /// <summary>
    ///     The socket id of the bettor, on a roulette bet receipt.
    /// </summary>
    [JsonPropertyName("pid")]
    public string? Pid { get; init; }

    /// <summary>The state of a bet, <c>bet</c> on a receipt.</summary>
    [JsonPropertyName("state")]
    public string? State { get; init; }

    /// <summary>The game an info request asked about.</summary>
    [JsonPropertyName("game")]
    public string? Game { get; init; }

    /// <summary>The side a wheel bet was placed on.</summary>
    [JsonPropertyName("side")]
    public string? Side { get; init; }

    /// <summary>
    ///     The side the wheel slice belongs to, on a settled spin.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; init; }

    /// <summary>
    ///     The color of the wheel slice the pointer stopped on.
    /// </summary>
    [JsonPropertyName("slice")]
    public string? Slice { get; init; }

    /// <summary>
    ///     The index of the wheel slice the pointer stopped on.
    /// </summary>
    [JsonPropertyName("index")]
    public int? Index { get; init; }

    /// <summary>
    ///     The gold a settled wheel spin or slots pull paid out.
    /// </summary>
    [JsonPropertyName("payout")]
    public long? Payout { get; init; }

    /// <summary>The reel positions a slots pull stopped on.</summary>
    [JsonPropertyName("stops")]
    public int[]? Stops { get; init; }

    /// <summary>The symbols a slots pull stopped on.</summary>
    [JsonPropertyName("symbols")]
    public string[]? Symbols { get; init; }

    /// <summary>The gross prize of a slots pull.</summary>
    [JsonPropertyName("prize")]
    public long? Prize { get; init; }
}
