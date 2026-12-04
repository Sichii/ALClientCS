#region
using System.Text.Json.Serialization;
using AL.Core.Definitions;
#endregion

namespace AL.SocketClient.Model;

/// <summary>
///     Represents the daily dungeon's run state as the server last sent it: the clock, the party's shared purse, where the
///     stairs and objectives are, and the vote in progress if the run is paused for one. Times are server epoch
///     milliseconds.
/// </summary>
public sealed record CaveState
{
    /// <summary>Cave amber in the party's shared purse.</summary>
    [JsonPropertyName("amber")]
    public int Amber { get; init; }

    /// <summary>
    ///     The vote in progress or just resolved, if any. The run is paused while one is open.
    /// </summary>
    [JsonPropertyName("choice")]
    public CaveChoice? Choice { get; init; }

    /// <summary>The stairs and the exit on the current floor.</summary>
    [JsonPropertyName("doors")]
    public IReadOnlyList<CaveDoor> Doors { get; init; } = [];

    /// <summary>When the run's clock runs out, unless paused.</summary>
    [JsonPropertyName("expires")]
    public long Expires { get; init; }

    /// <summary>The floor the character is on, from zero.</summary>
    [JsonPropertyName("floor")]
    public int Floor { get; init; }

    /// <summary>
    ///     Cave gold in the party's shared purse. It is spent inside and never becomes carried gold.
    /// </summary>
    [JsonPropertyName("gold")]
    public long Gold { get; init; }

    /// <summary>
    ///     Timed hunts a traveler set: kill the marked monsters before the deadline.
    /// </summary>
    [JsonPropertyName("hunts")]
    public IReadOnlyList<CaveHunt> Hunts { get; init; } = [];

    /// <summary>
    ///     If populated, the run's caps on the gold and Amber it pays out and how much it has produced so far.
    /// </summary>
    [JsonPropertyName("limits")]
    public CaveLimits? Limits { get; init; }

    /// <summary>
    ///     The rooms to settle, across every floor. The required ones on the current floor unlock its stairs.
    /// </summary>
    [JsonPropertyName("objectives")]
    public IReadOnlyList<CaveObjective> Objectives { get; init; } = [];

    /// <summary>
    ///     Whether the run is paused for a vote. Nothing moves or fights while it is.
    /// </summary>
    [JsonPropertyName("paused")]
    public bool Paused { get; init; }

    /// <summary>
    ///     If populated, the Unix time in milliseconds the pause began at. Null whenever the run is not paused.
    /// </summary>
    [JsonPropertyName("paused_at")]
    public long? PausedAt { get; init; }

    /// <summary>
    ///     Practice bouts a duelist set: bring the named sparring partner down to the marked hp before the deadline.
    /// </summary>
    [JsonPropertyName("practice")]
    public IReadOnlyList<CavePractice> Practice { get; init; } = [];

    /// <summary>
    ///     Time left on the clock while paused; read <see cref="Expires" /> against the server clock otherwise.
    /// </summary>
    [JsonPropertyName("remaining_ms")]
    public long RemainingMs { get; init; }

    /// <summary>
    ///     Everything the party has been paid so far, newest last.
    /// </summary>
    [JsonPropertyName("rewards")]
    public IReadOnlyList<CaveReward> Rewards { get; init; } = [];

    /// <summary>
    ///     The run's id. Every floor of the run is filed under a map key spelled from it.
    /// </summary>
    [JsonPropertyName("run")]
    public string Run { get; init; } = null!;

    /// <summary>
    ///     The server's clock when this state was sent, for reading the deadlines against.
    /// </summary>
    [JsonPropertyName("server_time")]
    public long ServerTime { get; init; }

    /// <summary>
    ///     Supplies the party picked up, which some choices need: <c>tool</c>, <c>lamp</c>, <c>decoy</c> and the like.
    /// </summary>
    [JsonPropertyName("supplies")]
    public IReadOnlyList<string> Supplies { get; init; } = [];
}

/// <summary>
///     Represents a stair or the exit on the current floor.
/// </summary>
public sealed record CaveDoor
{
    /// <summary>Whether the door leads a floor deeper.</summary>
    [JsonPropertyName("down")]
    public bool Down { get; init; }

    /// <summary>
    ///     Whether the door is sealed until the floor's required objectives are done.
    /// </summary>
    [JsonPropertyName("locked")]
    public bool Locked { get; init; }

    /// <summary>
    ///     The map the door stands on, when it is not the current floor.
    /// </summary>
    [JsonPropertyName("map")]
    public string? Map { get; init; }

    /// <summary>
    ///     The map the door leads to: a floor's key, or <c>main</c> for the exit.
    /// </summary>
    [JsonPropertyName("to")]
    public string To { get; init; } = null!;

    [JsonPropertyName("x")]
    public float X { get; init; }

    [JsonPropertyName("y")]
    public float Y { get; init; }
}

/// <summary>
///     Represents the run's payout caps. Once the run has produced a cap, no kill, chest or reply pays any more of it.
/// </summary>
public sealed record CaveLimits
{
    /// <summary>The most cave gold the run can produce.</summary>
    [JsonPropertyName("gold")]
    public long Gold { get; init; }

    /// <summary>
    ///     The cave gold the run has produced so far, spent or not.
    /// </summary>
    [JsonPropertyName("gold_spawned")]
    public long GoldSpawned { get; init; }

    /// <summary>The most Amber the run can produce.</summary>
    [JsonPropertyName("amber")]
    public int Amber { get; init; }

    /// <summary>
    ///     The Amber the run has produced so far, spent or not.
    /// </summary>
    [JsonPropertyName("amber_spawned")]
    public int AmberSpawned { get; init; }
}

/// <summary>
///     Represents a room to settle: a monster camp, a floor keeper or an encounter.
/// </summary>
public sealed record CaveObjective
{
    /// <summary>Whether the room is settled.</summary>
    [JsonPropertyName("done")]
    public bool Done { get; init; }

    /// <summary>The floor the room is on, from zero.</summary>
    [JsonPropertyName("floor")]
    public int Floor { get; init; }

    /// <summary>
    ///     The room's id, which is what a talk or a purchase names.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = null!;

    /// <summary>
    ///     What kind of room the server built: <c>fight</c>, <c>boss</c>, <c>encounter</c>, <c>farm</c> or <c>citizen</c>. An
    ///     encounter's own kind is on <see cref="CaveChoice.Kind" />; <see cref="Name" /> carries its title.
    /// </summary>
    [JsonPropertyName("kind")]
    public string Kind { get; init; } = null!;

    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <summary>
    ///     Whether the floor's stairs stay sealed until this room is done.
    /// </summary>
    [JsonPropertyName("required")]
    public bool Required { get; init; }

    /// <summary>
    ///     On a camp, how many of its packs have been sent; the one alive is unpaid.
    /// </summary>
    [JsonPropertyName("waves")]
    public int Waves { get; init; }

    [JsonPropertyName("x")]
    public float X { get; init; }

    [JsonPropertyName("y")]
    public float Y { get; init; }
}

/// <summary>Represents something the party was paid.</summary>
public sealed record CaveReward
{
    [JsonPropertyName("amber")]
    public int Amber { get; init; }

    [JsonPropertyName("gold")]
    public long Gold { get; init; }

    /// <summary>
    ///     Rises with every reward in the run, so a state can be compared against the last one seen.
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("item")]
    public CaveItem? Item { get; init; }

    /// <summary>
    ///     Who received it, for a reward that went to one character rather than the purse.
    /// </summary>
    [JsonPropertyName("recipient")]
    public string? Recipient { get; init; }

    /// <summary>
    ///     The inventory slot the item landed in, when it went to a bag.
    /// </summary>
    [JsonPropertyName("slot")]
    public int? Slot { get; init; }

    /// <summary>
    ///     Where it went: <c>purse</c> for the shared purse, <c>inventory</c>, <c>gold</c>, <c>mail</c>, or pending mail.
    /// </summary>
    [JsonPropertyName("where")]
    public string Where { get; init; } = null!;
}

/// <summary>
///     Represents an item named in a reward or carried by a person in a scene.
/// </summary>
public sealed record CaveItem
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    [JsonPropertyName("q")]
    public int Quantity { get; init; } = 1;
}

/// <summary>Represents a timed hunt a traveler set.</summary>
public sealed record CaveHunt
{
    /// <summary>How many kills the hunt asks for.</summary>
    [JsonPropertyName("count")]
    public int Count { get; init; }

    [JsonPropertyName("deadline")]
    public long Deadline { get; init; }

    /// <summary>Kills so far.</summary>
    [JsonPropertyName("kills")]
    public int Kills { get; init; }
}

/// <summary>Represents a practice bout a duelist set.</summary>
public sealed record CavePractice
{
    [JsonPropertyName("deadline")]
    public long Deadline { get; init; }

    /// <summary>The sparring partner's hp to bring it down to.</summary>
    [JsonPropertyName("hp")]
    public int Hp { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;
}

/// <summary>
///     Represents a vote: an encounter put to the party, one vote each, a minute to choose, majority settles it early.
/// </summary>
public sealed record CaveChoice
{
    /// <summary>When the vote closes and the fallback applies.</summary>
    [JsonPropertyName("deadline")]
    public long Deadline { get; init; }

    /// <summary>What happens if no option wins.</summary>
    [JsonPropertyName("fallback")]
    public string? Fallback { get; init; }

    [JsonPropertyName("id")]
    public string Id { get; init; } = null!;

    /// <summary>
    ///     The encounter's own kind: <c>rescue</c>, <c>dice</c>, <c>merchant</c> and the like. The room the vote belongs to
    ///     reports only <c>encounter</c>.
    /// </summary>
    [JsonPropertyName("kind")]
    public string? Kind { get; init; }

    /// <summary>The replies on offer.</summary>
    [JsonPropertyName("options")]
    public IReadOnlyList<CaveOption> Options { get; init; } = [];

    /// <summary>
    ///     Who is speaking and who else is in the room, with their strength and what they carry.
    /// </summary>
    [JsonPropertyName("people")]
    public IReadOnlyList<CavePerson> People { get; init; } = [];

    /// <summary>
    ///     Whether the vote is settled. The run resumes when it is.
    /// </summary>
    [JsonPropertyName("resolved")]
    public bool Resolved { get; init; }

    /// <summary>
    ///     The living characters and monsters of the vote's room, at most ten.
    /// </summary>
    [JsonPropertyName("scene")]
    public IReadOnlyList<CaveSceneActor> Scene { get; init; } = [];

    /// <summary>
    ///     If populated, the id of the reply that won, once resolved. <c>fallback</c> when nothing won and
    ///     <see cref="Fallback" /> applied.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; init; }

    /// <summary>The reply that won, once resolved.</summary>
    [JsonPropertyName("result_label")]
    public string? ResultLabel { get; init; }

    /// <summary>
    ///     A service the resolved choice opened: <c>recipes</c> for the collector's recipe list.
    /// </summary>
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    /// <summary>
    ///     A merchant's one item, when the encounter is a shop.
    /// </summary>
    [JsonPropertyName("shop")]
    public CaveShop? Shop { get; init; }

    /// <summary>What the resolution did, once resolved.</summary>
    [JsonPropertyName("summary")]
    public IReadOnlyList<string> Summary { get; init; } = [];

    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    ///     Each character's vote so far, by name, as an option id.
    /// </summary>
    [JsonPropertyName("votes")]
    public IReadOnlyDictionary<string, string> Votes { get; init; } = new Dictionary<string, string>();
}

/// <summary>Represents one reply to a vote.</summary>
public sealed record CaveOption
{
    /// <summary>What it costs from the purse's amber.</summary>
    [JsonPropertyName("amber")]
    public int Amber { get; init; }

    /// <summary>What it costs from the purse's gold.</summary>
    [JsonPropertyName("cost")]
    public long Cost { get; init; }

    [JsonPropertyName("id")]
    public string Id { get; init; } = null!;

    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>
    ///     Why the party cannot pick it, or null when it can.
    /// </summary>
    [JsonPropertyName("unavailable")]
    public string? Unavailable { get; init; }
}

/// <summary>Represents someone in an encounter's room.</summary>
public sealed record CavePerson
{
    [JsonPropertyName("attack")]
    public float Attack { get; init; }

    /// <summary>
    ///     What they carry, which is what a fight over them would pay.
    /// </summary>
    [JsonPropertyName("cargo")]
    public IReadOnlyList<CaveItem>? Cargo { get; init; }

    [JsonPropertyName("hp")]
    public int Hp { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;
}

/// <summary>
///     Represents one of a vote's room's actors, by its entity id.
/// </summary>
public sealed record CaveSceneActor
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = null!;

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    ///     If populated, what this actor is wielding, as <see cref="Monster.Slots" /> carries it; a rare rogue's dagger shows
    ///     here while he is out of sight.
    /// </summary>
    [JsonPropertyName("slots")]
    public IReadOnlyDictionary<Slot, SlotItem?>? Slots { get; init; }
}

/// <summary>
///     Represents a merchant's one item. Bought from the purse, once, by whoever stands near enough.
/// </summary>
public sealed record CaveShop
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <summary>
    ///     Whether this character stands close enough to buy.
    /// </summary>
    [JsonPropertyName("nearby")]
    public bool Nearby { get; init; }

    [JsonPropertyName("price")]
    public long Price { get; init; }

    /// <summary>The room to name when buying.</summary>
    [JsonPropertyName("room")]
    public string Room { get; init; } = null!;

    [JsonPropertyName("sold")]
    public bool Sold { get; init; }
}

/// <summary>
///     Represents a line a traveler said, on a chat frame or a talk reply.
/// </summary>
public sealed record CaveChat
{
    /// <summary>If populated, the speaker's cosmetics.</summary>
    [JsonPropertyName("cx")]
    public CosmeticInfo? Cosmetics { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    /// <summary>If populated, the speaker's skin.</summary>
    [JsonPropertyName("skin")]
    public string? Skin { get; init; }

    /// <summary>
    ///     If populated, the line's phrase, for translating it.
    /// </summary>
    [JsonPropertyName("text_message")]
    public PhraseMessage? TextMessage { get; init; }

    [JsonPropertyName("text")]
    public string? Text { get; init; }
}

/// <summary>Represents a line an actor said in a room.</summary>
public sealed record CaveCue
{
    /// <summary>The entity id of the speaker.</summary>
    [JsonPropertyName("actor")]
    public string? Actor { get; init; }

    /// <summary>The cue's serial number within the run.</summary>
    [JsonPropertyName("id")]
    public int Id { get; init; }

    /// <summary>If populated, what kind of cue this is.</summary>
    [JsonPropertyName("kind")]
    public string? Kind { get; init; }

    [JsonPropertyName("map")]
    public string? Map { get; init; }

    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>
    ///     If populated, the line's phrase, for translating it.
    /// </summary>
    [JsonPropertyName("text_message")]
    public PhraseMessage? TextMessage { get; init; }

    /// <summary>The x position of the actor that spoke.</summary>
    [JsonPropertyName("x")]
    public float X { get; init; }

    /// <summary>The y position of the actor that spoke.</summary>
    [JsonPropertyName("y")]
    public float Y { get; init; }
}

/// <summary>
///     Represents the account's standing with the dungeon: one visit a day, shared by every character on the account.
/// </summary>
public sealed record CaveVisit
{
    /// <summary>Whether the account can enter now.</summary>
    [JsonPropertyName("available")]
    public bool Available { get; init; }

    /// <summary>The home server whose midnight resets the visit.</summary>
    [JsonPropertyName("home")]
    public string? Home { get; init; }

    /// <summary>When the visit comes back.</summary>
    [JsonPropertyName("resets")]
    public long Resets { get; init; }

    /// <summary>
    ///     If populated, a run this character walked out of and can still walk back into, even while the visit is spent.
    /// </summary>
    [JsonPropertyName("resume")]
    public CaveResume? Resume { get; init; }

    [JsonPropertyName("server_time")]
    public long ServerTime { get; init; }

    /// <summary>
    ///     Whether visits are unlimited, as on a dev server.
    /// </summary>
    [JsonPropertyName("unlimited")]
    public bool Unlimited { get; init; }
}

/// <summary>
///     Represents an interrupted run this character can return to. Re-entering is the ordinary pull-in at the keeper, sent
///     by this character for itself rather than by the party's first.
/// </summary>
public sealed record CaveResume
{
    /// <summary>
    ///     Time left on the run's clock, absent when the run is on another server.
    /// </summary>
    [JsonPropertyName("remaining_ms")]
    public long? RemainingMs { get; init; }

    [JsonPropertyName("run")]
    public string Run { get; init; } = null!;

    /// <summary>
    ///     The server the run is on, without its region prefix. Returning means being logged in there.
    /// </summary>
    [JsonPropertyName("server")]
    public string? Server { get; init; }
}

/// <summary>
///     Represents what a cave chest added to the party's shared purse.
/// </summary>
public sealed record CavePurse
{
    [JsonPropertyName("amber")]
    public int Amber { get; init; }

    [JsonPropertyName("gold")]
    public long Gold { get; init; }

    /// <summary>
    ///     Whether the amount went into the shared purse. The server always sets it on a cave chest.
    /// </summary>
    [JsonPropertyName("shared")]
    public bool Shared { get; init; }
}

/// <summary>
///     Represents a monster's part in the dungeon: the travelers and actors are monsters with a side.
/// </summary>
public sealed record MonsterCave
{
    /// <summary>
    ///     Whether it is a passing traveler, who stops for a chat that pauses nothing.
    /// </summary>
    [JsonPropertyName("citizen")]
    public bool Citizen { get; init; }

    /// <summary>
    ///     The room it belongs to, to name when talking to it.
    /// </summary>
    [JsonPropertyName("room")]
    public string? Room { get; init; }

    /// <summary>
    ///     The monster's side: <c>neutral</c>, <c>ally</c> or <c>victim</c> can be talked to; <c>enemy</c> and <c>predator</c>
    ///     fight.
    /// </summary>
    [JsonPropertyName("side")]
    public string? Side { get; init; }
}
