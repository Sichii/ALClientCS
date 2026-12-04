#region
using System.Text.Json.Serialization;
using AL.APIClient.Interfaces;
using AL.Core.Definitions;
using AL.Core.Json.SystemTextJson;
#endregion

namespace AL.SocketClient.Model;

/// <summary>Represents an item looted out of a chest.</summary>
public sealed class ChestItem : ISimpleItem
{
    /// <summary>Whether the item is account-locked.</summary>
    [JsonPropertyName("acl")]
    public bool AccountLocked { get; set; }

    /// <summary>
    ///     If populated, the remaining charges on a charge-consuming item.
    /// </summary>
    public int? Charges { get; set; }

    /// <summary>
    ///     If populated, free-form data carried by the item, such as a jar's cosmetic name.
    /// </summary>
    public string? Data { get; set; }

    /// <summary>If populated, when the item expires.</summary>
    [JsonConverter(typeof(LenientDateTimeConverter))]
    public DateTime? Expires { get; set; }

    public float Extra { get; set; }

    public float Gift { get; set; }

    public int Level { get; set; }

    /// <summary>The lock the item carries.</summary>
    [JsonPropertyName("l")]
    public ItemLockType LockType { get; set; }

    /// <summary>
    ///     The name of the character that looted the item, or <c>null</c> for an item sent to lost-and-found.
    /// </summary>
    [JsonPropertyName("looter")]
    public string? LooterName { get; set; }

    /// <summary>
    ///     Whether the item could not be placed and was sent to lost-and-found.
    /// </summary>
    [JsonPropertyName("lostandfound")]
    public bool LostAndFound { get; set; }

    /// <summary>
    ///     If populated, the name of the merchant whose mluck produced this drop.
    /// </summary>
    [JsonPropertyName("m")]
    public string? MerchantName { get; set; }

    public string Name { get; set; } = null!;

    /// <summary>
    ///     If populated, the item's title (such as <c>shiny</c>), which is the stat scroll's attribute on a stat-scroll drop.
    /// </summary>
    [JsonPropertyName("p")]
    public Prediction? Prediction { get; set; }

    /// <summary>Whether the item is a PvP-loot award.</summary>
    [JsonPropertyName("pvp_loot")]
    public bool PvpLoot { get; set; }

    [JsonPropertyName("q")]
    public int Quantity { get; set; } = 1;

    /// <summary>Whether the item is rented.</summary>
    [JsonPropertyName("r")]
    public bool Rented { get; set; }

    /// <summary>
    ///     If populated, a cosmetic skin override for the item.
    /// </summary>
    public string? Skin { get; set; }

    /// <summary>The attribute a stat scroll adds.</summary>
    [JsonPropertyName("stat_type")]
    public ALAttribute StatType { get; set; }

    /// <summary>If populated, the item's volatile marker.</summary>
    [JsonPropertyName("v")]
    public string? Volatile { get; set; }
}
