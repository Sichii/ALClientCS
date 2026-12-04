#region
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using AL.APIClient.Model;
using AL.Core.Definitions;
using AL.Core.Helpers;
using AL.Core.Json.Attributes;
using AL.Core.Json.Interfaces;
using AL.SocketClient.Definitions;
using AL.SocketClient.Json.SystemTextJson;
using AL.SocketClient.Model;
#endregion

namespace AL.SocketClient.SocketModel;

/// <summary>
///     Represents the data recieved when the game server responds.
/// </summary>
/// <seealso cref="IOptionalObject" />
[JsonStringOrObject(nameof(ResponseType))]
public sealed record GameResponseData : IOptionalObject
{
    /// <summary>
    ///     The account's full cosmetics unlock dictionary, sent by <c>cx_new</c>, <c>cx_sent</c> and <c>cx_received</c> as a
    ///     replacement rather than a delta; a send deletes the key at zero, so merging would restore a traded-away cosmetic.
    /// </summary>
    [JsonPropertyName("acx")]
    public Dictionary<string, int>? Acx { get; init; }

    /// <summary>
    ///     The bank slot a bank item operation moved an item out of or into, echoed back from the emit. Null on the gold
    ///     operations, which name no slot.
    /// </summary>
    [JsonPropertyName("str")]
    public int? BankSlot { get; init; }

    /// <summary>
    ///     A client-event tag. The server sends either <c>true</c> or a name, so this is a string either way.
    /// </summary>
    [JsonPropertyName("cevent")]
    public string? CEvent { get; init; }

    /// <summary>
    ///     The chance of the item to be upgraded/compounded successfully.
    /// </summary>
    public float Chance { get; init; }

    /// <summary>A traveler's reply to a cave talk request.</summary>
    [JsonPropertyName("chat")]
    public CaveChat? Chat { get; init; }

    /// <summary>Whether the monster hunt was turned in.</summary>
    [JsonPropertyName("completed")]
    public bool Completed { get; init; }

    [JsonIgnore]
    public bool ContainsData { get; set; }

    /// <summary>
    ///     If populated, contains the cooldown of the skill used.
    /// </summary>
    [JsonPropertyName("ms")]
    public float? CooldownMS { get; init; }

    /// <summary>
    ///     The cost of the item bought, or on a correlated slots settlement the machine's fixed price for that pull.
    /// </summary>
    public long Cost { get; init; }

    /// <summary>
    ///     The distance to the entity you are too far away from.
    /// </summary>
    [JsonPropertyName("dist")]
    public float Distance { get; init; }

    /// <summary>
    ///     On a correlated tavern info reply, the percentage of a win's profit the house keeps (<see cref="TavernData.Edge" />
    ///     ). On a correlated dice settlement, the gold the house took out of that bet, already subtracted from the payout.
    ///     Zero on every other frame.
    /// </summary>
    [JsonPropertyName("edge")]
    public float Edge { get; init; }

    /// <summary>
    ///     What an <c>equip_batch</c> did with each of the equips it was given, in the order the emit listed them. Null on
    ///     every other frame.
    /// </summary>
    /// <remarks>
    ///     <c>equip_batch</c> echoes no <see cref="RequestId" />, so this is the only way to tell one batch's answer from
    ///     another's.
    /// </remarks>
    [JsonPropertyName("slots")]
    public EquipBatchEntry[]? EquipBatchEntries { get; init; }

    /// <summary>
    ///     Whether the operation failed. Set by every <c>fail_response</c>; <see cref="Place" /> names the failing operation.
    /// </summary>
    [JsonPropertyName("failed")]
    public bool Failed { get; init; }

    /// <summary>
    ///     The amount of gold sent or received. Fractional for alchemy, which scales gold by a rate.
    /// </summary>
    [JsonPropertyName("gold")]
    public double Gold { get; init; }

    /// <summary>
    ///     The grace of the item to be upgrade/compounded successfully.
    /// </summary>
    public float Grace { get; init; }

    /// <summary>
    ///     The server this character now calls home, sent on <c>home_set</c> as <c>region + server_name</c>. Null on every
    ///     other frame.
    /// </summary>
    [JsonPropertyName("home")]
    public string? Home { get; init; }

    /// <summary>
    ///     The hours a pending operation still has to run, on <c>locksmith_unsealing</c> and on the set-home cooldown's
    ///     <c>sh_time</c> (<see cref="GameResponseType.SetHomeCooldown" />). Zero on every other frame.
    /// </summary>
    [JsonPropertyName("hours")]
    public float Hours { get; init; }

    /// <summary>
    ///     The ids of the entities affected by an area skill.
    /// </summary>
    [JsonPropertyName("ids")]
    public string[]? Ids { get; init; }

    /// <summary>
    ///     Whether the operation has started and will be finished by a later frame.
    /// </summary>
    [JsonPropertyName("in_progress")]
    public bool InProgress { get; init; }

    /// <summary>
    ///     The inventory slot a bank item operation moved an item into, or null when it moved no item. The server picks the
    ///     slot when the emit names none, which is how a withdraw folds into a stack the inventory already holds.
    /// </summary>
    [JsonPropertyName("inv")]
    public int? InventorySlot { get; init; }

    /// <summary>The item you calculated chance for.</summary>
    public ResponseItem? Item { get; init; } = null!;

    /// <summary>
    ///     The listing a correlated secondhands or lostandfound request asked for. Null on every other frame. The server
    ///     reverses it on the way out, so this is newest-first where the bare secondhands event is oldest-first.
    /// </summary>
    [JsonIgnore]
    public TradeItem[]? Items { get; init; }

    /// <summary>
    ///     If populated, the items a door that costs items still needs, by item name, off <c>transport_cant_item</c>.
    /// </summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, int>? NeededItems { get; init; }

    /// <summary>
    ///     The <c>items</c> key: an array on a listing reply, filling <see cref="Items" />, and an object of item name to
    ///     count on <c>transport_cant_item</c>, filling <see cref="NeededItems" />.
    /// </summary>
    [JsonPropertyName("items")]
    [JsonInclude]
    private JsonElement ItemsJson
    {
        init
        {
            if (value.ValueKind == JsonValueKind.Array)
                Items = value.Deserialize<TradeItem[]>(SocketJson.Options);
            else if (value.ValueKind == JsonValueKind.Object)
                NeededItems = value.Deserialize<Dictionary<string, int>>(SocketJson.Options);
        }
    }

    /// <summary>
    ///     The level of the item that was upgraded, compounded, or dismantled.
    /// </summary>
    [JsonPropertyName("level")]
    public int Level { get; init; }

    /// <summary>
    ///     On a correlated tavern info reply, the largest net win the bank will cover on one dice bet. Zero on every other
    ///     frame; see <see cref="TavernData.Max" />, which is the same number off the uncorrelated tavern event.
    /// </summary>
    [JsonPropertyName("max")]
    public long MaxPayout { get; init; }

    /// <summary>
    ///     The name of the monster that defeated the player.
    /// </summary>
    [JsonPropertyName("monster")]
    public string? MonsterName { get; set; }

    /// <summary>
    ///     The name of the character already in the bank.
    ///     <br />
    ///     The name of the item bought, crafted, or sent
    ///     <br />
    ///     The name of the condition expiring
    ///     <br />
    ///     The name of the person you sent gold or items to
    ///     <br />
    ///     The name of the skill that succeeded or failed
    ///     <br />
    ///     The name of person you received gold or items from
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    ///     The change a settled wager made to the character's gold, on a correlated slots settlement: <see cref="Payout" />
    ///     less <see cref="Cost" />, negative on a loss.
    /// </summary>
    /// <remarks>
    ///     The server applies the payout before it sends the settlement, so reading this and watching the balance counts the
    ///     same win twice.
    /// </remarks>
    [JsonPropertyName("net")]
    public long Net { get; init; }

    /// <summary>
    ///     The bank pack key echoed by an unlock success (<c>bank_new_pack</c>), e.g. <c>items3</c>.
    /// </summary>
    [JsonPropertyName("pack")]
    public string? Pack { get; init; }

    /// <summary>
    ///     The gold a settled wager paid, on a correlated slots settlement. Zero on a loss.
    /// </summary>
    [JsonPropertyName("payout")]
    public long Payout { get; init; }

    /// <summary>
    ///     Extra information about the response. Often the name of a skill or action.
    /// </summary>
    public string? Place { get; init; }

    /// <summary>The quantity of the item bought or sent.</summary>
    [JsonPropertyName("q")]
    public int Quantity { get; init; } = 1;

    /// <summary>
    ///     Why the operation was refused: the bank entry refusal, a cave entry error, or the code a <c>data</c> response
    ///     hides.
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>
    ///     The correlation token this frame's emit supplied, echoed back verbatim. Null on every frame the server produced on
    ///     its own, and on every handler that does not support correlation.
    /// </summary>
    [JsonPropertyName("request_id")]
    public string? RequestId { get; init; }

    /// <summary>
    ///     The type of the response. A refusal (<see cref="Failed" />) whose <c>response</c> is <c>data</c> or missing carries
    ///     its real code in <see cref="Reason" /> (a failed transport, interaction or cave entry), and that code is returned
    ///     when it names a <see cref="GameResponseType" />. A reason on any other frame is only text.
    /// </summary>
    [JsonPropertyName("response")]
    public GameResponseType ResponseType
    {
        get
            => field is GameResponseType.Data or GameResponseType.Unknown && Failed && TryGetReasonType(out var reasonType)
                ? reasonType
                : field;

        init;
    }

    /// <summary>The name of the skill the cooldown is for.</summary>
    [JsonPropertyName("skill")]
    public string? SkillName { get; init; }

    /// <summary>
    ///     The raw <c>num</c>: an inventory slot on most responses, but the fractional number a dice bet was placed on on a
    ///     dice settlement.
    /// </summary>
    [JsonPropertyName("num")]
    public double Num { get; init; }

    /// <summary>The slot the bought item went into.</summary>
    [JsonIgnore]
    public int SlotNum => (int)Num;

    /// <summary>
    ///     Whether this frame is a replay of an already-settled operation. A stale frame must not complete an await.
    /// </summary>
    [JsonPropertyName("stale")]
    public bool Stale { get; init; }

    /// <summary>The attribute a stat scroll granted.</summary>
    [JsonPropertyName("stat_type")]
    public ALAttribute StatType { get; init; }

    /// <summary>
    ///     Whether the operation succeeded. Not set by the skills that answer with a collapsed action frame; see
    ///     <see cref="Place" />.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; init; }

    /// <summary>TODO: something to do with seashells</summary>
    public string? Suffix { get; init; }

    /// <summary>
    ///     The ID of the target the skill was used on
    ///     <br />
    ///     The ID of the player the magiport offer was sent to
    ///     <br />
    ///     The ID of the target you tried to attack, but are too far away from
    /// </summary>
    [JsonPropertyName("id")]
    public string? TargetId { get; init; }

    /// <summary>
    ///     The account's standing with the daily dungeon, on the reply to a cave info request.
    /// </summary>
    [JsonPropertyName("visit")]
    public CaveVisit? Visit { get; init; }

    /// <summary>
    ///     Whether a settled wager won, on a correlated slots settlement. <see cref="Success" /> only says the pull was
    ///     accepted.
    /// </summary>
    [JsonPropertyName("won")]
    public bool Won { get; init; }

    /// <summary>
    ///     The amount of XP lost from being defeated by a monster.
    /// </summary>
    [JsonPropertyName("xp")]
    public long XPLost { get; init; }

    /// <summary>
    ///     The projectile ids of a multi-target skill, one per target, in the same order as <see cref="Targets" />.
    /// </summary>
    [JsonPropertyName("pids")]
    public string[]? Pids { get; init; }

    /// <summary>
    ///     The ids of the entities a multi-target skill actually hit.
    /// </summary>
    [JsonPropertyName("targets")]
    public string[]? Targets { get; init; }

    /// <summary>
    ///     The bank operation a bank response settled: <c>deposit</c>, <c>withdraw</c> or <c>swap</c>.
    /// </summary>
    [JsonPropertyName("operation")]
    public string? Operation { get; init; }

    /// <summary>
    ///     The direction of a bank item swap: <c>store</c>, <c>retrieve</c> or <c>swap</c>.
    /// </summary>
    [JsonPropertyName("bank_action")]
    public string? BankAction { get; init; }

    /// <summary>
    ///     Whether the response only previews the chance of an upgrade or compound.
    /// </summary>
    [JsonPropertyName("calculate")]
    public bool Calculate { get; init; }

    /// <summary>The name of the scroll used.</summary>
    [JsonPropertyName("scroll")]
    public string? Scroll { get; init; }

    /// <summary>The name of the offering used.</summary>
    [JsonPropertyName("offering")]
    public string? Offering { get; init; }

    /// <summary>The grace an offering would add to the item.</summary>
    [JsonPropertyName("grace_added")]
    public float GraceAdded { get; init; }

    /// <summary>
    ///     The number a dice roll landed on, on a correlated dice settlement.
    /// </summary>
    [JsonPropertyName("roll")]
    public float? Roll { get; init; }

    /// <summary>
    ///     The direction of a dice bet, <c>up</c> or <c>down</c>.
    /// </summary>
    [JsonPropertyName("direction")]
    public string? Direction { get; init; }

    /// <summary>The gold staked on a settled wager.</summary>
    [JsonPropertyName("wager")]
    public long Wager { get; init; }

    /// <summary>The side a wheel bet was placed on.</summary>
    [JsonPropertyName("side")]
    public string? Side { get; init; }

    /// <summary>
    ///     The color of the wheel slice the pointer stopped on.
    /// </summary>
    [JsonPropertyName("slice")]
    public string? Slice { get; init; }

    /// <summary>
    ///     The side the wheel slice belongs to, which is the winning side.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; init; }

    /// <summary>The symbols the slot reels stopped on.</summary>
    [JsonPropertyName("symbols")]
    public string[]? Symbols { get; init; }

    /// <summary>
    ///     The gross prize of a settled slots pull, before the house's cut.
    /// </summary>
    [JsonPropertyName("prize")]
    public long Prize { get; init; }

    /// <summary>
    ///     The gold a tavern closing handed back on a refused wager.
    /// </summary>
    [JsonPropertyName("refund")]
    public long Refund { get; init; }

    /// <summary>The house's cut of a settled win.</summary>
    [JsonPropertyName("cut")]
    public long Cut { get; init; }

    /// <summary>The tavern game a gold charge was for.</summary>
    [JsonPropertyName("game")]
    public string? Game { get; init; }

    /// <summary>
    ///     The kind of interaction a correlated interaction reply answers.
    /// </summary>
    [JsonPropertyName("interaction")]
    public string? Interaction { get; init; }

    /// <summary>The cave run state, on a cave interaction reply.</summary>
    [JsonPropertyName("state")]
    public CaveState? State { get; init; }

    /// <summary>Whether a cave exit succeeded.</summary>
    [JsonPropertyName("exited")]
    public bool Exited { get; init; }

    /// <summary>
    ///     The id of the cave run a cave entry opened or resumed.
    /// </summary>
    [JsonPropertyName("run")]
    public string? Run { get; init; }

    /// <summary>
    ///     When the cave run entered ends, in UTC unix milliseconds.
    /// </summary>
    [JsonPropertyName("expires")]
    public long? Expires { get; init; }

    /// <summary>
    ///     Whether a cave entry resumed a run already in progress.
    /// </summary>
    [JsonPropertyName("resumed")]
    public bool Resumed { get; init; }

    /// <summary>
    ///     The correlation token of the secondhands listing a trade request named, echoed back.
    /// </summary>
    [JsonPropertyName("rid")]
    public string? ListingId { get; init; }

    /// <summary>The title now set on an inventory item.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Whether a title change altered the item's title.</summary>
    [JsonPropertyName("changed")]
    public bool Changed { get; init; }

    /// <summary>The multiplier a donation earned on xp.</summary>
    [JsonPropertyName("xprate")]
    public float XPRate { get; init; }

    /// <summary>The characters a code message reached.</summary>
    [JsonPropertyName("receivers")]
    public string[]? Receivers { get; init; }

    /// <summary>
    ///     The same-account characters a code message reached.
    /// </summary>
    [JsonPropertyName("locals")]
    public string[]? Locals { get; init; }

    /// <summary>The item a <c>use</c> consumed.</summary>
    [JsonPropertyName("used")]
    public string? Used { get; init; }

    /// <summary>
    ///     How many respawns a temporal surge sped up, or how many mails arrived.
    /// </summary>
    [JsonPropertyName("count")]
    public int Count { get; init; }

    /// <summary>The respawn times a temporal surge moved up.</summary>
    [JsonPropertyName("times")]
    public double[]? Times { get; init; }

    /// <summary>The speed a cruise was set to.</summary>
    [JsonPropertyName("speed")]
    public float? Speed { get; init; }

    /// <summary>
    ///     Whether the refusal is because the character is sick as a goblin.
    /// </summary>
    [JsonPropertyName("goblin")]
    public bool Goblin { get; init; }

    /// <summary>
    ///     The sender of an item or cosmetic, the source slot of an inventory move, or the caster of a skill that was
    ///     resisted.
    /// </summary>
    [JsonPropertyName("from")]
    public string? From { get; init; }

    /// <summary>
    ///     The destination slot of an inventory move, or the target of a resisted skill.
    /// </summary>
    [JsonPropertyName("to")]
    public string? To { get; init; }

    /// <summary>
    ///     The trade slot or equipment slot a response concerns.
    /// </summary>
    [JsonPropertyName("slot")]
    public string? Slot { get; init; }

    /// <summary>The cosmetic sent or received.</summary>
    [JsonPropertyName("cx")]
    public string? Cosmetic { get; init; }

    /// <summary>The character who challenged to a duel.</summary>
    [JsonPropertyName("challenger")]
    public string? Challenger { get; init; }

    /// <summary>The character a duel is against.</summary>
    [JsonPropertyName("vs")]
    public string? Versus { get; init; }

    /// <summary>What a swap or mail response received.</summary>
    [JsonPropertyName("received")]
    public JsonNode? Received { get; init; }

    /// <summary>
    ///     The quantity a purchase or deposit asked for, echoed from the emit.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? RequestedQuantity { get; init; }

    /// <summary>Whether a monster hunt was started.</summary>
    [JsonPropertyName("started")]
    public bool Started { get; init; }

    /// <summary>The smallest amount a poker buy-in accepts.</summary>
    [JsonPropertyName("min")]
    public long? Min { get; init; }

    /// <summary>
    ///     The name of the entity that attacked, on an attack response.
    /// </summary>
    [JsonPropertyName("attacker")]
    public string? Attacker { get; init; }

    /// <summary>
    ///     The id of the entity targeted, on an attack or skill response.
    /// </summary>
    [JsonPropertyName("target")]
    public string? Target { get; init; }

    /// <summary>The skill or attack type, on an attack response.</summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>The skill that produced the attack.</summary>
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>The target's x position, on an attack response.</summary>
    [JsonPropertyName("x")]
    public float? X { get; init; }

    /// <summary>The target's y position, on an attack response.</summary>
    [JsonPropertyName("y")]
    public float? Y { get; init; }

    /// <summary>The milliseconds until the projectile lands.</summary>
    [JsonPropertyName("eta")]
    public float? ETA { get; init; }

    /// <summary>
    ///     The target's map change count, on an attack response.
    /// </summary>
    [JsonPropertyName("m")]
    public float? M { get; init; }

    /// <summary>The projectile id of an attack.</summary>
    [JsonPropertyName("pid")]
    public string? ProjectileId { get; init; }

    /// <summary>The projectile an attack fired.</summary>
    [JsonPropertyName("projectile")]
    public string? Projectile { get; init; }

    /// <summary>The damage of an attack.</summary>
    [JsonPropertyName("damage")]
    public float? Damage { get; init; }

    /// <summary>The healing of an attack.</summary>
    [JsonPropertyName("heal")]
    public float? Heal { get; init; }

    /// <summary>Whether the attack was a positive one.</summary>
    [JsonPropertyName("positive")]
    public bool Positive { get; init; }

    /// <summary>The conditions an attack applies.</summary>
    [JsonPropertyName("conditions")]
    public string[]? Conditions { get; init; }

    private bool TryGetReasonType(out GameResponseType reasonType)
    {
        reasonType = GameResponseType.Unknown;

        return !string.IsNullOrEmpty(Reason) && EnumHelper.TryParse(Reason, out reasonType) && (reasonType != GameResponseType.Unknown);
    }
}
