#region
using System.Text.Json.Serialization;
using AL.Core.Definitions;
using AL.SocketClient.Model;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the data received for UI related things. This data is generally unimportant.
/// </summary>
public sealed class UIData
{
    /// <summary>The mana a <c>restore_mp</c> proc gave back.</summary>
    public float? Amount { get; init; }

    /// <summary>
    ///     The paying side of a player-to-player sale (<c>+$$</c>).
    /// </summary>
    public string? Buyer { get; init; }

    /// <summary>
    ///     Why a monster dropped its target on a <c>disengage</c>: <c>taunt redirect</c>, <c>bored</c>, <c>scare</c> and the
    ///     rest. The client picks the monster's shout off it.
    /// </summary>
    public string? Cause { get; init; }

    public Direction? Direction { get; init; }
    public string? From { get; init; }

    /// <summary>
    ///     The health a monster regained on an <c>mheal</c>.
    /// </summary>
    public float? Heal { get; init; }

    public string? Id { get; init; }
    public IReadOnlyList<string>? Ids { get; init; }
    public SimpleItem? Item { get; init; }

    /// <summary>
    ///     The direction a monster's level moved on an <c>mlevel</c>: -1 down, anything else up.
    /// </summary>
    public float? Mult { get; init; }

    public string? Name { get; init; }

    /// <summary>
    ///     The receiving end of a player-to-player transfer, named here rather than in <see cref="From" />/<see cref="To" />.
    /// </summary>
    public string? Receiver { get; init; }

    /// <summary>
    ///     The receiving side of a player-to-player sale (<c>+$$</c>).
    /// </summary>
    public string? Seller { get; init; }

    public string? Sender { get; init; }
    public string? To { get; init; }

    [JsonPropertyName("type")]
    public UIDataType UIDataType { get; init; }

    /// <summary>The name of the trade event.</summary>
    [JsonPropertyName("event")]
    public string? Event { get; init; }

    /// <summary>A client-event tag, <c>true</c> or a name.</summary>
    [JsonPropertyName("cevent")]
    public string? CEvent { get; init; }

    /// <summary>The trade slot an item was bought from.</summary>
    [JsonPropertyName("slot")]
    public string? Slot { get; init; }

    /// <summary>The key of the cave run the party is entering.</summary>
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    /// <summary>
    ///     The stage an event reached, such as <c>wave</c>, <c>gargoyle</c> or <c>hurt</c>.
    /// </summary>
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    /// <summary>The name of the character the effect is on.</summary>
    [JsonPropertyName("player")]
    public string? Player { get; init; }

    /// <summary>The side a wheel bet was placed on.</summary>
    [JsonPropertyName("side")]
    public string? Side { get; init; }

    /// <summary>
    ///     The correlation token of the emit that caused this frame.
    /// </summary>
    [JsonPropertyName("request_id")]
    public string? RequestId { get; init; }

    /// <summary>Why a skill failed, on a <c>_fail</c> frame.</summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    ///     The index of the door a trick-or-treat knock was at.
    /// </summary>
    [JsonPropertyName("door")]
    public int? Door { get; init; }

    /// <summary>
    ///     The inventory slot an item went into, or the slot a sale came from.
    /// </summary>
    [JsonPropertyName("num")]
    public int? Num { get; init; }

    /// <summary>The slot the seller's item came from in a swap.</summary>
    [JsonPropertyName("snum")]
    public int? SellerNum { get; init; }

    /// <summary>The slot an item was sent from.</summary>
    [JsonPropertyName("fnum")]
    public int? FromNum { get; init; }

    /// <summary>
    ///     The index of the wheel slice the pointer will stop on.
    /// </summary>
    [JsonPropertyName("index")]
    public int? Index { get; init; }

    /// <summary>The quarter of its health a hurt reindeer is at.</summary>
    [JsonPropertyName("quarter")]
    public int? Quarter { get; init; }

    /// <summary>How long the effect lasts, in milliseconds.</summary>
    [JsonPropertyName("duration")]
    public float? Duration { get; init; }

    /// <summary>The gold that was sent.</summary>
    [JsonPropertyName("gold")]
    public long? Gold { get; init; }

    /// <summary>How long the animation runs, in milliseconds.</summary>
    [JsonPropertyName("ms")]
    public float? Ms { get; init; }

    /// <summary>The x position the effect is at.</summary>
    [JsonPropertyName("x")]
    public float? X { get; init; }

    /// <summary>The y position the effect is at.</summary>
    [JsonPropertyName("y")]
    public float? Y { get; init; }

    /// <summary>The item a swap gave the seller.</summary>
    [JsonPropertyName("received")]
    public SimpleItem? Received { get; init; }

    /// <summary>The cosmetic that was sent.</summary>
    [JsonPropertyName("cx")]
    public string? Cosmetic { get; init; }

    /// <summary>The reel positions a slots pull will stop on.</summary>
    [JsonPropertyName("stops")]
    public int[]? Stops { get; init; }

    /// <summary>The treat a trick-or-treat knock gave.</summary>
    [JsonPropertyName("treat")]
    public string? Treat { get; init; }

    /// <summary>The trick a trick-or-treat knock played.</summary>
    [JsonPropertyName("trick")]
    public string? Trick { get; init; }

    /// <summary>Whether a trick-or-treat knock paid out a parcel.</summary>
    [JsonPropertyName("parcel")]
    public bool Parcel { get; init; }

    /// <summary>
    ///     Whether a trick-or-treat knock set off the sinister laugh.
    /// </summary>
    [JsonPropertyName("laugh")]
    public bool Laugh { get; init; }

    /// <summary>How many parcels a witch's cipher attempt earned.</summary>
    [JsonPropertyName("parcels")]
    public int? Parcels { get; init; }

    /// <summary>How many of the mix were in the right place.</summary>
    [JsonPropertyName("right")]
    public int? Right { get; init; }

    /// <summary>Whether the attempt cracked the cipher.</summary>
    [JsonPropertyName("cracked")]
    public bool? Cracked { get; init; }

    /// <summary>The names of the characters a skill affected.</summary>
    [JsonPropertyName("targets")]
    public string[]? Targets { get; init; }

    /// <summary>
    ///     The names of the characters entering the cave together.
    /// </summary>
    [JsonPropertyName("names")]
    public string[]? Names { get; init; }

    /// <summary>Whether the cave entry animation was cancelled.</summary>
    [JsonPropertyName("cancel")]
    public bool Cancel { get; init; }

    /// <summary>Whether the charm failed.</summary>
    [JsonPropertyName("fail")]
    public bool Fail { get; init; }
}
