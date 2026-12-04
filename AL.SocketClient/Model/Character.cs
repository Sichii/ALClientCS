#region
using System.Text.Json.Serialization;
using AL.Core.Attributes;
using AL.Core.Extensions;
using AL.Core.Geometry;
using AL.Core.Interfaces;
using AL.SocketClient.SocketModel;
#endregion

namespace AL.SocketClient.Model;

/// <summary>
///     Represents a character. Contains additional information that the owner of a player would have.
/// </summary>
/// <remarks>
///     Mutated by <see cref="NewMapData" />, <see cref="ILocation" />
/// </remarks>
/// <seealso cref="Player" />
public class Character : Player, IEquatable<Character>
{
    /// <summary>
    ///     The number of entities currently targeting this player.
    /// </summary>
    [JsonPropertyName("targets")]
    [JsonInclude]
    public int AggroTargets { get; protected set; }

    /// <summary>
    ///     The server's answer on whether this character's next anniversary kiss pays, or null outside a round. The game's own
    ///     kiss button is enabled on nothing else.
    /// </summary>
    [JsonPropertyName("anniversary")]
    [JsonInclude]
    public AnniversaryStatus? Anniversary { get; protected set; }

    /// <summary>
    ///     If populated, this character's Trick or Treat day. The server sends it only while Halloween runs.
    /// </summary>
    [JsonPropertyName("trickortreat")]
    [JsonInclude]
    public TrickOrTreatStatus? TrickOrTreat { get; protected set; }

    /// <summary>
    ///     If populated, the account's Witch's Cipher day. The server sends it only while a round runs.
    /// </summary>
    [JsonPropertyName("witchcipher")]
    [JsonInclude]
    public WitchCipherStatus? WitchCipher { get; protected set; }

    /// <summary>
    ///     If populated, this character is inside of a bank.
    ///     <br />
    ///     This property only populates while you are inside of a bank, and hold information about gold and items this
    ///     character has in the bank.
    /// </summary>
    [JsonPropertyName("user")]
    [JsonInclude]
    public BankInfo? Bank { get; protected set; }

    /// <summary>The account's premium currency (shells) balance.</summary>
    [JsonPropertyName("cash")]
    [JsonInclude]
    public int Cash { get; protected set; }

    /// <summary>
    ///     The daily dungeon's run state while this character is inside one, or null. Set from the cave event, never from a
    ///     character frame.
    /// </summary>
    [JsonIgnore]
    [ShallowMergeIgnore]
    public CaveState? Cave { get; set; }

    /// <summary>
    ///     What the network calls this character has made are costing it. Not all calls are equal, and this is not a count -
    ///     see <see cref="Definitions.CallCost" /> for the table the server prices them from.
    ///     <br />
    ///     Nearly a sliding window over <see cref="Definitions.CallCost.WINDOW" />, except that consecutive calls to one
    ///     method fold into one entry and clear together, measured from the first.
    ///     <br />
    ///     <b>
    ///         Above <see cref="Definitions.CallCost.LIMIT" /> the server sends a <c>limitdcreport</c> and disconnects.
    ///     </b>
    /// </summary>
    [JsonPropertyName("cc")]
    [JsonInclude]
    public float CodeCost { get; protected set; }

    /// <summary>
    ///     The number of physically-attacking monsters this character can face before gaining fear. Sent on every character
    ///     frame; the server counts physical attackers against this one, magical against <see cref="MCourage" /> and pure
    ///     against <see cref="PCourage" />.
    /// </summary>
    [JsonPropertyName("courage")]
    [JsonInclude]
    public int Courage { get; protected set; }

    /// <summary>
    ///     The number of empty slots in this character's inventory.
    /// </summary>
    [JsonPropertyName("esize")]
    [JsonInclude]
    public int EmptySlots { get; protected set; }

    /// <summary>
    ///     The account-wide reward bonuses this character is earning, or null on a server that reports none.
    /// </summary>
    /// <remarks>
    ///     Not folded into <see cref="GoldMultiplier" /> , <see cref="XPMultiplier" /> or <see cref="LuckMultiplier" /> ,
    ///     which carry gear and party effects alone. Use <see cref="EffectiveGoldMultiplier" /> and its two neighbours for the
    ///     figure a reward actually lands on.
    /// </remarks>
    [JsonPropertyName("encouragement")]
    [JsonInclude]
    public EncouragementStatus? Encouragement { get; protected set; }

    /// <summary>
    ///     A lag allowance the server spends on your behalf: one budget per character, shared by every skill including attack.
    ///     It starts at 25 and refills 5 per second back to that cap, unconditionally - attacking does not hold it back.
    ///     <br />
    ///     A cast lands within <c>range + xrange</c> and drains whatever of the allowance it used. A cast past that is refused
    ///     with <c>too_far</c> and costs nothing.
    /// </summary>
    [JsonPropertyName("xrange")]
    [JsonInclude]
    public float ExtraRange { get; protected set; }

    /// <summary>
    ///     When the number of monsters you are attacking exceeds the courage value for that type of monster, you start to gain
    ///     fear.
    ///     <br />
    ///     This value is the number of monsters you are exceeding your courage by.
    /// </summary>
    [JsonInclude]
    public float Fear { get; protected set; }

    /// <summary>
    ///     The character's gold-find multiplier (1 + xgold/100).
    /// </summary>
    [JsonPropertyName("goldm")]
    [JsonInclude]
    public float GoldMultiplier { get; protected set; }

    /// <summary>
    ///     A percentage bonus applied to incoming damage (0 for most classes).
    /// </summary>
    [JsonPropertyName("incdmgamp")]
    [JsonInclude]
    public int IncomingDamageAmp { get; protected set; }

    /// <summary>The character's inventory.</summary>
    [JsonPropertyName("items")]
    [JsonInclude]
    public Inventory Inventory { get; internal set; } = null!;

    /// <summary>The maximum size of this character's inventory.</summary>
    [JsonPropertyName("isize")]
    [JsonInclude]
    public int InventorySize { get; protected set; }

    /// <summary>
    ///     The character's luck multiplier (1 + xluck/100). Gear, mluck, potions and party luck all fold into this; the frame
    ///     never carries flat luck or xluck separately.
    /// </summary>
    [JsonPropertyName("luckm")]
    [JsonInclude]
    public float LuckMultiplier { get; protected set; }

    /// <summary>
    ///     The number of magical monsters this character can face before gaining fear.
    /// </summary>
    [JsonPropertyName("mcourage")]
    [JsonInclude]
    public int MCourage { get; protected set; }

    /// <summary>The mp cost of the character's basic attack.</summary>
    [JsonPropertyName("mp_cost")]
    [JsonInclude]
    public new int MPCost { get; protected set; }

    /// <summary>
    ///     The number of times this character has changed maps.
    /// </summary>
    [JsonPropertyName("m")]
    [JsonInclude]
    public ulong MapChangeCount { get; protected set; }

    /// <summary>
    ///     The total xp required to reach the next level. (large enough to overflow <see cref="int" /> at high level)
    /// </summary>
    [JsonPropertyName("max_xp")]
    [JsonInclude]
    public long MaxXP { get; protected set; }

    /// <summary>
    ///     The number of pure-damage monsters this character can face before gaining fear. Pure only - a physical attacker
    ///     counts against <see cref="Courage" /> instead.
    /// </summary>
    [JsonPropertyName("pcourage")]
    [JsonInclude]
    public int PCourage { get; protected set; }

    /// <summary>
    ///     When you buy or sell an item, there is a fraction of that item's value you pay in taxes.
    ///     <br />
    ///     For merchants, this tax is converted into earned xp.
    /// </summary>
    [JsonInclude]
    public float Tax { get; protected set; }

    /// <summary>The character's xp multiplier (1 + xxp/100).</summary>
    [JsonPropertyName("xpm")]
    [JsonInclude]
    public float XPMultiplier { get; protected set; }

    /// <summary>
    ///     <see cref="GoldMultiplier" /> with the encouragement bonuses folded in, which is the rate gold from a monster this
    ///     character killed alone lands at.
    /// </summary>
    [JsonIgnore]
    public float EffectiveGoldMultiplier => GoldMultiplier * (Encouragement?.Totals.Gold ?? 1f);

    /// <summary>
    ///     <see cref="LuckMultiplier" /> with the encouragement bonuses folded in.
    /// </summary>
    /// <remarks>
    ///     The bonus luck buys a second, separate drop roll rather than raising the odds on the first, and that roll skips the
    ///     global, home-server and konami tables. Close enough for an estimate, wrong for anything that models a table.
    /// </remarks>
    [JsonIgnore]
    public float EffectiveLuckMultiplier => LuckMultiplier * (Encouragement?.Totals.Luck ?? 1f);

    /// <summary>
    ///     <see cref="XPMultiplier" /> with the encouragement bonuses folded in.
    /// </summary>
    /// <remarks>
    ///     The New Player share of this stops at level 80, and the server clamps its extra so it cannot carry a character past
    ///     that level in one kill.
    /// </remarks>
    [JsonIgnore]
    public float EffectiveXPMultiplier => XPMultiplier * (Encouragement?.Totals.Xp ?? 1f);

    public virtual bool Equals(Character? other) => base.Equals(other);

    public override bool Equals(object? obj) => Equals(obj as Character);

    public override int GetHashCode() => base.GetHashCode();

    /// <summary>
    ///     Sizes the inventory to <see cref="InventorySize" /> after the base slot fill.
    /// </summary>
    /// <remarks>
    ///     Skipped when the frame carries no <c>items</c> key, which leaves <see cref="Inventory" /> null.
    /// </remarks>
    public override void OnDeserialized()
    {
        base.OnDeserialized();

        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        Inventory?.SetCapacity(InventorySize);
    }

    /// <summary>Sets this character as moving to a point.</summary>
    /// <param name="point">Where to walk to.</param>
    /// <returns>
    ///     The movement block this left the character holding, including the move number the walk started with.
    /// </returns>
    /// <exception cref="ArgumentNullException">point</exception>
    public MovementBlock SetMoving(IPoint point)
    {
        ArgumentNullException.ThrowIfNull(point);

        //copied before the lock, so no foreign IPoint implementation is called while holding it
        var going = new Point(point.X, point.Y);

        lock (MovementLock)
        {
            var movement = ReadMovement() with
            {
                GoingX = going.X,
                GoingY = going.Y,
                Angle = going.AngularRelationTo(this),
                Moving = true
            };

            ApplyMovement(movement);

            return movement;
        }
    }

    /// <summary>
    ///     Sets this character as stopped wherever theyre currently standing.
    /// </summary>
    public void StopMoving()
    {
        lock (MovementLock)
        {
            var movement = ReadMovement();

            ApplyMovement(
                movement with
                {
                    GoingX = movement.X,
                    GoingY = movement.Y,
                    Moving = false
                });
        }
    }

    /// <summary>
    ///     Sets this character as stopped at the point the server corrected it to.
    /// </summary>
    /// <param name="point">The corrected point.</param>
    /// <exception cref="ArgumentNullException">point</exception>
    public void CorrectAndStop(IPoint point)
    {
        ArgumentNullException.ThrowIfNull(point);

        var x = point.X;
        var y = point.Y;

        lock (MovementLock)
            ApplyMovement(
                ReadMovement() with
                {
                    X = x,
                    Y = y,
                    GoingX = x,
                    GoingY = y,
                    Moving = false
                });
    }

    /// <summary>
    ///     The last prediction <c>q_data</c> sent for each inventory slot. Outlives the inventory frame that retires the
    ///     placeholder, which arrives straight after the <c>q_data</c> carrying the roll's last digits.
    /// </summary>
    [ShallowMergeIgnore]
    public IReadOnlyDictionary<int, Prediction> LastPredictions { get; private set; } = new Dictionary<int, Prediction>();

    /// <summary>
    ///     Forgets the last prediction for an inventory slot, so an attempt started there is never read with a finished
    ///     attempt's digits.
    /// </summary>
    /// <param name="inventorySlot">The slot the next attempt runs in.</param>
    public void ClearPrediction(int inventorySlot)
    {
        if (!LastPredictions.ContainsKey(inventorySlot))
            return;

        var predictions = new Dictionary<int, Prediction>(LastPredictions);
        predictions.Remove(inventorySlot);
        LastPredictions = predictions;
    }

    /// <summary>
    ///     Folds an in-progress upgrade or compound's detail onto the inventory slot it belongs to.
    /// </summary>
    /// <param name="inventorySlot">The slot holding the operation's placeholder.</param>
    /// <param name="prediction">The operation's current detail.</param>
    /// <exception cref="ArgumentNullException">prediction</exception>
    /// <remarks>
    ///     The server sends this only on <c>q_data</c>, never in a character frame.
    /// </remarks>
    public void Update(int inventorySlot, Prediction prediction)
    {
        ArgumentNullException.ThrowIfNull(prediction);

        LastPredictions = new Dictionary<int, Prediction>(LastPredictions)
        {
            [inventorySlot] = prediction
        };

        //null before the first character frame lands
        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        Inventory?.SetPrediction(inventorySlot, prediction);
    }

    /// <summary>Updates the map information of this entity.</summary>
    /// <param name="data">The new map information.</param>
    /// <exception cref="ArgumentNullException">data</exception>
    public void UpdateLocation(NewMapData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        MapChangeCount = data.MapChangeCount;

        //held across both so a reckoning tick cannot walk the character off the arrival spot; both calls re-enter it
        lock (MovementLock)
        {
            StopMoving();
            UpdateLocation((IInstancedLocation)data);
        }
    }
}