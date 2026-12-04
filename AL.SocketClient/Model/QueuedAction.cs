#region
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.Model;

/// <summary>
///     Represents an action that will take some amount of time.
/// </summary>
public sealed record QueuedAction
{
    /// <summary>
    ///     The amount of time remaining until the action is completed, in milliseconds.
    /// </summary>
    [JsonPropertyName("ms")]
    public float CurrentMS { get; init; }

    /// <summary>
    ///     The total amount of time it takes for the action to complete, in milliseconds.
    /// </summary>
    [JsonPropertyName("len")]
    public float LengthMS { get; init; }

    /// <summary>
    ///     TODO: Not sure... possibly if multiple actions are being taken at once, this number denotes the order they were
    ///     taken.
    /// </summary>
    public int Num { get; init; }

    /// <summary>
    ///     If populated, the name of the item an exchange is turning in.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    ///     If populated, the id of the drop an exchange will pay out.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    ///     If populated, how many of the item an exchange consumes.
    /// </summary>
    [JsonPropertyName("q")]
    public int? Quantity { get; init; }

    /// <summary>
    ///     Whether an upgrade is the silent kind, which an offering-only upgrade is.
    /// </summary>
    [JsonPropertyName("silent")]
    public bool Silent { get; init; }

    /// <summary>
    ///     If populated, the digits of the compound roll published so far.
    /// </summary>
    [JsonPropertyName("nums")]
    public IReadOnlyList<int>? Nums { get; init; }

    /// <summary>
    ///     If populated, the gold a wager has locked in, on a wheel spin.
    /// </summary>
    [JsonPropertyName("gold")]
    public long? Gold { get; init; }

    /// <summary>If populated, what a slots pull cost.</summary>
    [JsonPropertyName("cost")]
    public long? Cost { get; init; }

    /// <summary>
    ///     If populated, the house edge the wager was taken at, in percent.
    /// </summary>
    [JsonPropertyName("edge")]
    public float? Edge { get; init; }

    /// <summary>If populated, the house's cut of a win.</summary>
    [JsonPropertyName("cut")]
    public long? Cut { get; init; }

    /// <summary>If populated, the net win a wheel spin will pay.</summary>
    [JsonPropertyName("net")]
    public long? Net { get; init; }

    /// <summary>If populated, the gross prize of a slots pull.</summary>
    [JsonPropertyName("prize")]
    public long? Prize { get; init; }

    /// <summary>
    ///     If populated, what a slots pull will pay, after the house's cut.
    /// </summary>
    [JsonPropertyName("payout")]
    public long? Payout { get; init; }

    /// <summary>Whether the wager is already decided as a win.</summary>
    [JsonPropertyName("won")]
    public bool Won { get; init; }

    /// <summary>If populated, the side a wheel bet was placed on.</summary>
    [JsonPropertyName("side")]
    public string? Side { get; init; }

    /// <summary>
    ///     If populated, the index of the slice the wheel will stop on.
    /// </summary>
    [JsonPropertyName("index")]
    public int? Index { get; init; }

    /// <summary>
    ///     If populated, the color of the slice the wheel will stop on.
    /// </summary>
    [JsonPropertyName("slice")]
    public string? Slice { get; init; }

    /// <summary>
    ///     If populated, the side the stopping slice belongs to.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; init; }

    /// <summary>
    ///     If populated, the symbols the slot reels will stop on.
    /// </summary>
    [JsonPropertyName("symbols")]
    public string[]? Symbols { get; init; }

    /// <summary>
    ///     If populated, the reel positions the slots will stop on.
    /// </summary>
    [JsonPropertyName("stops")]
    public int[]? Stops { get; init; }

    /// <summary>
    ///     If populated, the correlation token of the wager's emit.
    /// </summary>
    [JsonPropertyName("request_id")]
    public string? RequestId { get; init; }
}
