#region
using System.Runtime.Serialization;
using StjConverters = AL.Core.Json.SystemTextJson;
using StjJson = System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.Definitions;

[StjJson.JsonConverter(typeof(StjConverters.TolerantStringEnumConverterFactory))]
public enum GameResponseType
{
    Unknown,

    [EnumMember(Value = "buy_cant_npc")]
    BuyCantNPC,

    [EnumMember(Value = "buy_cant_space")]
    BuyCantSpace,

    [EnumMember(Value = "buy_cost")]
    BuyCost,

    [EnumMember(Value = "cant_escape")]
    CantEscape,

    /// <summary>The generic <c>data</c> response.</summary>
    [EnumMember(Value = "data")]
    Data,

    [EnumMember(Value = "dismantle_cant")]
    DismantleCant,

    [EnumMember(Value = "upgrade_incompatible_scroll")]
    UpgradeIncompatibleScroll,

    [EnumMember(Value = "upgrade_in_progress")]
    UpgradeInProgress,

    [EnumMember(Value = "upgrade_chance")]
    UpgradeChance, //Emit calculate: true

    [EnumMember(Value = "upgrade_success")]
    UpgradeSuccess,

    [EnumMember(Value = "upgrade_fail")]
    UpgradeFail,

    [EnumMember(Value = "upgrade_no_item")]
    UpgradeNoItem,

    [EnumMember(Value = "upgrade_mismatch")]
    UpgradeMismatch,

    [EnumMember(Value = "upgrade_cant")]
    UpgradeCant,

    [EnumMember(Value = "upgrade_invalid_offering")]
    UpgradeInvalidOffering,

    /// <summary>
    ///     An upgrade attempted with no scroll. The compound equivalent to this is <c>exception</c> (omegalul).
    /// </summary>
    [EnumMember(Value = "upgrade_no_scroll")]
    UpgradeNoScroll,

    [EnumMember(Value = "compound_incompatible_scroll")]
    CompoundIncompatibleScroll,

    [EnumMember(Value = "compound_in_progress")]
    CompoundInProgress,

    [EnumMember(Value = "compound_chance")]
    CompoundChance, //EmitAsync calculate: true

    [EnumMember(Value = "compound_success")]
    CompoundSuccess,

    [EnumMember(Value = "compound_fail")]
    CompoundFail,

    [EnumMember(Value = "compound_mismatch")]
    CompoundMismatch,

    [EnumMember(Value = "compound_cant")]
    CompoundCant,

    [EnumMember(Value = "compound_invalid_offering")]
    CompoundInvalidOffering,

    [EnumMember(Value = "misc_fail")]
    MiscFail,

    [EnumMember(Value = "exception")]
    Exception,

    [EnumMember(Value = "emotion_cant")]
    EmotionCant,

    [EnumMember(Value = "emotion_cooldown")]
    EmotionCooldown,

    [EnumMember(Value = "exchange_existing")]
    ExchangeExisting,

    [EnumMember(Value = "exchange_notenough")]
    ExchangeNotEnough,

    [EnumMember(Value = "monsterhunt_merchant")]
    MonsterHuntMerchant,

    [EnumMember(Value = "monsterhunt_started")]
    MonsterHuntStarted,

    [EnumMember(Value = "no_level")]
    NoLevel,

    [EnumMember(Value = "no_target")]
    NoTarget,

    [EnumMember(Value = "send_no_space")]
    SendNoSpace,

    [EnumMember(Value = "send_no_item")]
    SendNoItem,

    [EnumMember(Value = "skill_cant_incapacitated")]
    SkillCantIncapacitated,

    [EnumMember(Value = "skill_cant_wtype")]
    SkillCantWType,

    [EnumMember(Value = "trade_bspace")]
    TradeBSpace,

    [EnumMember(Value = "attack_failed")]
    AttackFailed,

    [EnumMember(Value = "bank_opx")]
    BankOperation,

    [EnumMember(Value = "blink_failed")]
    BlinkFailed,

    [EnumMember(Value = "buy_success")]
    BuySuccess,

    [EnumMember(Value = "cooldown")]
    Cooldown,

    [EnumMember(Value = "craft")]
    Craft,

    [EnumMember(Value = "craft_cant")]
    CraftCant,

    [EnumMember(Value = "craft_cant_quantity")]
    CraftCantQuantity,

    [EnumMember(Value = "defeated_by_a_monster")]
    DefeatedByAMonster,

    [EnumMember(Value = "disabled")]
    Disabled,

    [EnumMember(Value = "ex_condition")]
    ConditionExpired,

    [EnumMember(Value = "gold_sent")]
    GoldSent,

    [EnumMember(Value = "item_sent")]
    ItemSent,

    [EnumMember(Value = "mail_item_taken")]
    MailItemTaken,

    [EnumMember(Value = "magiport_failed")]
    MagiportFailed,

    [EnumMember(Value = "magiport_sent")]
    MagiportSent,

    [EnumMember(Value = "no_mp")]
    NoMP,

    [EnumMember(Value = "seashell_success")]
    SeashellSuccess,

    [EnumMember(Value = "too_far")]
    TooFar,

    [EnumMember(Value = "gold_received")]
    GoldReceived,

    [EnumMember(Value = "item_placeholder")]
    ItemPlaceholder,

    [EnumMember(Value = "item_received")]
    ItemReceived,

    [EnumMember(Value = "transport_cant_reach")]
    TransportCantReach,

    [EnumMember(Value = "transport_cant_item")]
    TransportCantItem,

    [EnumMember(Value = "transport_cant_invalid")]
    TransportCantInvalid,

    [EnumMember(Value = "transport_failed")]
    TransportFailed,

    /// <summary>
    ///     A daily dungeon stair whose floor is not yet cleared refuses the transport with this.
    /// </summary>
    [EnumMember(Value = "seal_closed")]
    SealClosed,

    /// <summary>The generic <c>invalid</c> refusal.</summary>
    [EnumMember(Value = "invalid")]
    Invalid,

    [EnumMember(Value = "non_friendly_target")]
    NonFriendlyTarget,

    [EnumMember(Value = "no_item")]
    NoItem,

    [EnumMember(Value = "slot_occuppied")]
    SlotOccupied,

    /// <summary>
    ///     The single code that replaced every <c>*_get_closer</c>. Nine of its emit sites send a bare string rather than an
    ///     object, so it must be matched without requiring <c>failed</c> or <c>place</c>.
    /// </summary>
    [EnumMember(Value = "distance")]
    Distance,

    [EnumMember(Value = "cant_in_bank")]
    CantInBank,

    /// <summary>
    ///     A bank door opened while the previous one is still loading or saving the bank. The load or save failing afterwards
    ///     is <see cref="BankOperation" />, which carries the reason and no <c>failed</c> flag.
    /// </summary>
    [EnumMember(Value = "bank_opi")]
    BankOperationInProgress,

    [EnumMember(Value = "condition")]
    Condition,

    [EnumMember(Value = "gold_not_enough")]
    GoldNotEnough,

    [EnumMember(Value = "not_ready")]
    NotReady,

    [EnumMember(Value = "cant_equip")]
    CantEquip,

    [EnumMember(Value = "cant_respawn")]
    CantRespawn,

    [EnumMember(Value = "item_locked")]
    ItemLocked,

    [EnumMember(Value = "item_blocked")]
    ItemBlocked,

    [EnumMember(Value = "inventory_full")]
    InventoryFull,

    /// <summary>
    ///     A bank store into a pack with no empty slot and no pile the item stacks onto.
    /// </summary>
    [EnumMember(Value = "storage_full")]
    StorageFull,

    [EnumMember(Value = "no_space")]
    NoSpace,

    [EnumMember(Value = "inv_size")]
    InvSize,

    [EnumMember(Value = "max_level")]
    MaxLevel,

    [EnumMember(Value = "dismantle")]
    Dismantle,

    [EnumMember(Value = "upgrade_offering_success")]
    UpgradeOfferingSuccess,

    [EnumMember(Value = "upgrade_success_stat")]
    UpgradeSuccessStat,

    [EnumMember(Value = "upgrade_scroll_q")]
    UpgradeScrollQ,

    [EnumMember(Value = "compound_no_scroll")]
    CompoundNoScroll,

    [EnumMember(Value = "skill_immune")]
    SkillImmune,

    [EnumMember(Value = "invalid_target")]
    InvalidTarget,

    [EnumMember(Value = "target_invincible")]
    TargetInvincible,

    [EnumMember(Value = "target_alive")]
    TargetAlive,

    /// <summary>
    ///     Revive's rejection for a gravestone below full hp. Built by hand rather than by <c>fail_response</c>, so it carries
    ///     neither place nor failed - the response code is the only discriminator it has.
    /// </summary>
    [EnumMember(Value = "revive_failed")]
    ReviveFailed,

    [EnumMember(Value = "not_in_pvp")]
    NotInPvP,

    [EnumMember(Value = "friendly")]
    Friendly,

    [EnumMember(Value = "no_skill")]
    NoSkill,

    [EnumMember(Value = "skill_cant_use")]
    SkillCantUse,

    [EnumMember(Value = "skill_cant_safe")]
    SkillCantSafe,

    [EnumMember(Value = "skill_cant_slot")]
    SkillCantSlot,

    [EnumMember(Value = "skill_cant_charges")]
    SkillCantCharges,

    [EnumMember(Value = "skill_cant_item")]
    SkillCantItem,

    [EnumMember(Value = "skill_cant_requirements")]
    SkillCantRequirements,

    [EnumMember(Value = "skill_cant_pve")]
    SkillCantPvE,

    [EnumMember(Value = "skill_no_item")]
    SkillNoItem,

    [EnumMember(Value = "loot_failed")]
    LootFailed,

    [EnumMember(Value = "loot_no_space")]
    LootNoSpace,

    [EnumMember(Value = "party_full")]
    PartyFull,

    [EnumMember(Value = "player_gone")]
    PlayerGone,

    /// <summary>
    ///     Sent by <c>success_response</c>, so this arrives with Success set even though nothing happened.
    /// </summary>
    [EnumMember(Value = "already_in_party")]
    AlreadyInParty,

    [EnumMember(Value = "invitation_expired")]
    InvitationExpired,

    [EnumMember(Value = "request_expired")]
    RequestExpired,

    [EnumMember(Value = "receiver_unavailable")]
    ReceiverUnavailable,

    [EnumMember(Value = "seller_gone")]
    SellerGone,

    [EnumMember(Value = "insufficient_q")]
    InsufficientQuantity,

    [EnumMember(Value = "item_gone")]
    ItemGone,

    [EnumMember(Value = "cant_enter")]
    CantEnter,

    [EnumMember(Value = "monsterhunt_already")]
    MonsterHuntAlready,

    [EnumMember(Value = "magiport_gone")]
    MagiportGone,

    [EnumMember(Value = "inviter_gone")]
    InviterGone,

    /// <summary>
    ///     The response code, distinct from the GameResponseData.InProgress flag: blessing is already running.
    /// </summary>
    [EnumMember(Value = "in_progress")]
    InProgressResponse,

    /// <summary>
    ///     The lost-and-found gold reserve read. Needs no prior donation and no distance check.
    /// </summary>
    [EnumMember(Value = "lostandfound_info")]
    LostAndFoundInfo,

    /// <summary>
    ///     The lost-and-found listing's refusal for an account that has not donated on this connection. The uncorrelated
    ///     branch carries neither <c>place</c> nor <c>failed</c>; the correlated one goes through <c>fail_response</c> and
    ///     carries both, plus reason <c>donation_required</c>.
    /// </summary>
    [EnumMember(Value = "lostandfound_donate")]
    LostAndFoundDonate,

    /// <summary>
    ///     Hopsickness refusing a lost-and-found buy. Ponty shares the handler but is not refused, so this arrives only from
    ///     the lost-and-found branch.
    /// </summary>
    [EnumMember(Value = "cant_when_sick")]
    CantWhenSick,

    /// <summary>
    ///     The locksmith's generic refusal. Five of its nine codes arrive as a bare string rather than an object, like
    ///     <see cref="Distance" />, so nothing here may require <c>place</c> or <c>failed</c>.
    /// </summary>
    [EnumMember(Value = "locksmith_cant")]
    LocksmithCant,

    [EnumMember(Value = "locksmith_locked")]
    LocksmithLocked,

    [EnumMember(Value = "locksmith_sealed")]
    LocksmithSealed,

    [EnumMember(Value = "locksmith_unlocked")]
    LocksmithUnlocked,

    [EnumMember(Value = "locksmith_unsealed")]
    LocksmithUnsealed,

    [EnumMember(Value = "locksmith_unseal_complete")]
    LocksmithUnsealComplete,

    /// <summary>
    ///     Sent through <c>success_response</c> with <c>success</c> false and <c>in_progress</c> true, so nothing has happened
    ///     yet. <c>hours</c> is how long is left.
    /// </summary>
    [EnumMember(Value = "locksmith_unsealing")]
    LocksmithUnsealing,

    /// <summary>
    ///     A <c>fail_response</c> with reason <c>already_unlocked</c>.
    /// </summary>
    [EnumMember(Value = "locksmith_aunlocked")]
    LocksmithAlreadyUnlocked,

    /// <summary>
    ///     A <c>fail_response</c> with reason <c>already_locked</c>.
    /// </summary>
    [EnumMember(Value = "locksmith_alocked")]
    LocksmithAlreadyLocked,

    [EnumMember(Value = "scrollsmith_cant")]
    ScrollsmithCant,

    /// <summary>
    ///     Carries <c>gold</c>: the amount actually spent, and the only place the destat cost is reported.
    /// </summary>
    [EnumMember(Value = "scrollsmith_success")]
    ScrollsmithSuccess,

    [EnumMember(Value = "cx_not_found")]
    CosmeticNotFound,

    /// <summary>
    ///     This, <c>cx_sent</c> and <c>cx_received</c> each carry a whole replacement <c>acx</c> dictionary rather than a
    ///     delta.
    /// </summary>
    [EnumMember(Value = "cx_new")]
    CosmeticNew,

    [EnumMember(Value = "cx_sent")]
    CosmeticSent,

    [EnumMember(Value = "cx_received")]
    CosmeticReceived,

    [EnumMember(Value = "send_no_cx")]
    SendNoCosmetic,

    /// <summary>
    ///     A cosmetic sent to a character on another account. Items and gold may cross accounts; cosmetics may not.
    /// </summary>
    [EnumMember(Value = "send_diff_owner")]
    SendDifferentOwner,

    [EnumMember(Value = "home_set")]
    HomeSet,

    [EnumMember(Value = "sh_time")]
    SetHomeCooldown,

    [EnumMember(Value = "tavern_not_yet")]
    TavernNotYet,

    [EnumMember(Value = "tavern_too_late")]
    TavernTooLate,

    [EnumMember(Value = "tavern_dice_exist")]
    TavernDiceExist,

    [EnumMember(Value = "tavern_gold_not_enough")]
    TavernGoldNotEnough,

    [EnumMember(Value = "bet_xshot")]
    BetXShot,

    [EnumMember(Value = "gold_use")]
    GoldUse,

    [EnumMember(Value = "slots_success")]
    SlotsSuccess,

    [EnumMember(Value = "slots_fail")]
    SlotsFail,

    [EnumMember(Value = "door_unlocked")]
    DoorUnlocked,

    [EnumMember(Value = "bank_pack_unlocked")]
    BankPackUnlocked,

    [EnumMember(Value = "bank_new_pack")]
    BankNewPack,

    [EnumMember(Value = "only_in_bank")]
    OnlyInBank,

    /// <summary>
    ///     Activate's own already-unlocked refusal, distinct from <c>locksmith_aunlocked</c>'s reason string of the same text.
    /// </summary>
    [EnumMember(Value = "already_unlocked")]
    AlreadyUnlocked,

    /// <summary>
    ///     Activate's refusal when the class or level requirement for a cosmetic toggle is not met.
    /// </summary>
    [EnumMember(Value = "nothing")]
    Nothing,

    /// <summary>
    ///     The only answer the signup emit gets. Nothing consumes it; it keeps the frame from resolving to
    ///     <see cref="Unknown" />.
    /// </summary>
    [EnumMember(Value = "signed_up")]
    SignedUp,

    /// <summary>
    ///     This and <see cref="MailFailed" /> are the mail emit's two terminal answers. <c>mail_sending</c> is not a member:
    ///     it only says the send started, so nothing may settle on it.
    /// </summary>

    //appended at the end, like every other late addition: members carry no explicit values, so inserting
    //above would renumber every later ordinal
    [EnumMember(Value = "mail_sent")]
    MailSent,

    [EnumMember(Value = "mail_failed")]
    MailFailed,

    /// <summary>
    ///     This and <see cref="MailTakeItemFailed" /> are <c>mail_take_item</c>'s two failure answers; the success answer is
    ///     <see cref="MailItemTaken" />.
    /// </summary>
    [EnumMember(Value = "mail_item_already_taken")]
    MailItemAlreadyTaken,

    [EnumMember(Value = "mail_take_item_failed")]
    MailTakeItemFailed,

    /// <summary>
    ///     This and <see cref="NotInTavern" /> are the bet handler's two refusals before any game's own branch: the tavern has
    ///     no running instance, and the character is not standing in it.
    /// </summary>

    //appended rather than filed beside the other tavern codes, because inserting above would renumber every
    //later ordinal
    [EnumMember(Value = "tavern_unavailable")]
    TavernUnavailable,

    [EnumMember(Value = "not_in_tavern")]
    NotInTavern,

    /// <summary>
    ///     A trade offer whose wanted item the server will not accept: an unknown name, a placeholder, or a title that does
    ///     not exist.
    /// </summary>
    [EnumMember(Value = "trade_offer_invalid")]
    TradeOfferInvalid,

    /// <summary>
    ///     A swap whose given item does not satisfy the offer, or is no longer the item the client chose.
    /// </summary>
    [EnumMember(Value = "trade_swap_match")]
    TradeSwapMatch,

    /// <summary>
    ///     A swap the offering merchant has no bag space to receive.
    /// </summary>
    [EnumMember(Value = "trade_swap_space")]
    TradeSwapSpace,

    /// <summary>
    ///     A sell or destroy whose slot no longer holds the item the client named.
    /// </summary>
    [EnumMember(Value = "item_changed")]
    ItemChanged,

    /// <summary>Thanks for a donation to the lost-and-found.</summary>
    [EnumMember(Value = "donate_thx")]
    DonateThx,

    /// <summary>A donation reply that carries gum.</summary>
    [EnumMember(Value = "donate_gum")]
    DonateGum,

    /// <summary>A donation too small to be accepted.</summary>
    [EnumMember(Value = "donate_low")]
    DonateLow,

    //every code the server sends that the members above lack, appended for the same ordinal reason as ALSocketMessageType.Pm
    [EnumMember(Value = "add_item")]
    AddItem,

    [EnumMember(Value = "already_dueling")]
    AlreadyDueling,

    [EnumMember(Value = "bank_new_pack_failed")]
    BankNewPackFailed,

    [EnumMember(Value = "bank_store")]
    BankStore,

    [EnumMember(Value = "bank_unavailable")]
    BankUnavailable,

    [EnumMember(Value = "bank_withdraw")]
    BankWithdraw,

    [EnumMember(Value = "bless_result")]
    BlessResult,

    Blessed,

    [EnumMember(Value = "blessed_fail")]
    BlessedFail,

    [EnumMember(Value = "buyer_gold")]
    BuyerGold,

    [EnumMember(Value = "buyer_gone")]
    BuyerGone,

    Cant,

    [EnumMember(Value = "cant_consume")]
    CantConsume,

    [EnumMember(Value = "cant_join")]
    CantJoin,

    [EnumMember(Value = "cant_kick")]
    CantKick,

    [EnumMember(Value = "cant_space")]
    CantSpace,

    [EnumMember(Value = "cave_rescuer")]
    CaveRescuer,

    [EnumMember(Value = "challenge_accepted")]
    ChallengeAccepted,

    [EnumMember(Value = "challenge_expired")]
    ChallengeExpired,

    [EnumMember(Value = "challenge_received")]
    ChallengeReceived,

    [EnumMember(Value = "challenge_sent")]
    ChallengeSent,

    [EnumMember(Value = "charm_failed")]
    CharmFailed,

    [EnumMember(Value = "chat_slowdown")]
    ChatSlowdown,

    [EnumMember(Value = "craft_atleast2")]
    CraftAtleast2,

    Cruise,

    [EnumMember(Value = "dash_failed")]
    DashFailed,

    Destroyed,

    [EnumMember(Value = "dont_have_enough")]
    DontHaveEnough,

    [EnumMember(Value = "duel_expired")]
    DuelExpired,

    [EnumMember(Value = "duel_started")]
    DuelStarted,

    Error,

    [EnumMember(Value = "friend_already")]
    FriendAlready,

    [EnumMember(Value = "friend_complete")]
    FriendComplete,

    [EnumMember(Value = "friend_expired")]
    FriendExpired,

    [EnumMember(Value = "friend_failed")]
    FriendFailed,

    [EnumMember(Value = "friend_rleft")]
    FriendRleft,

    [EnumMember(Value = "friend_rsent")]
    FriendRsent,

    Giveaway,

    [EnumMember(Value = "giveaway_join")]
    GiveawayJoin,

    [EnumMember(Value = "got_picked")]
    GotPicked,

    Hmm,

    [EnumMember(Value = "join_too_late")]
    JoinTooLate,

    [EnumMember(Value = "mail_received")]
    MailReceived,

    [EnumMember(Value = "mail_sending")]
    MailSending,

    [EnumMember(Value = "merge_complete")]
    MergeComplete,

    [EnumMember(Value = "merge_mismatch")]
    MergeMismatch,

    Monsterhunt,

    Muted,

    [EnumMember(Value = "need_auth")]
    NeedAuth,

    [EnumMember(Value = "no_merchants")]
    NoMerchants,

    [EnumMember(Value = "not_connected")]
    NotConnected,

    [EnumMember(Value = "not_enough")]
    NotEnough,

    [EnumMember(Value = "not_enough_gold")]
    NotEnoughGold,

    [EnumMember(Value = "not_in_a_party")]
    NotInAParty,

    [EnumMember(Value = "not_in_this_server")]
    NotInThisServer,

    [EnumMember(Value = "not_your_duel")]
    NotYourDuel,

    [EnumMember(Value = "pick_failed")]
    PickFailed,

    Picked,

    [EnumMember(Value = "poker_broke")]
    PokerBroke,

    [EnumMember(Value = "poker_buyin")]
    PokerBuyin,

    [EnumMember(Value = "poker_far")]
    PokerFar,

    [EnumMember(Value = "poker_full")]
    PokerFull,

    [EnumMember(Value = "poker_in_hand")]
    PokerInHand,

    [EnumMember(Value = "poker_invalid_action")]
    PokerInvalidAction,

    [EnumMember(Value = "poker_not_seated")]
    PokerNotSeated,

    [EnumMember(Value = "poker_not_your_turn")]
    PokerNotYourTurn,

    [EnumMember(Value = "poker_saving")]
    PokerSaving,

    [EnumMember(Value = "poker_seat_taken")]
    PokerSeatTaken,

    [EnumMember(Value = "poker_seated")]
    PokerSeated,

    [EnumMember(Value = "poker_stool_far")]
    PokerStoolFar,

    [EnumMember(Value = "poker_unavailable")]
    PokerUnavailable,

    [EnumMember(Value = "reward_already")]
    RewardAlready,

    [EnumMember(Value = "reward_notverified")]
    RewardNotverified,

    [EnumMember(Value = "reward_received")]
    RewardReceived,

    [EnumMember(Value = "reward_unavailable")]
    RewardUnavailable,

    [EnumMember(Value = "safety_check")]
    SafetyCheck,

    [EnumMember(Value = "shell_purchase_complete")]
    ShellPurchaseComplete,

    [EnumMember(Value = "shell_purchase_failed")]
    ShellPurchaseFailed,

    [EnumMember(Value = "slots_spinning")]
    SlotsSpinning,

    Sneaky,

    [EnumMember(Value = "target_lock")]
    TargetLock,

    [EnumMember(Value = "tarot_exists")]
    TarotExists,

    [EnumMember(Value = "tavern_closing")]
    TavernClosing,

    [EnumMember(Value = "tavern_too_many_bets")]
    TavernTooManyBets,

    Temporalsurge,

    [EnumMember(Value = "temporalsurge_none")]
    TemporalsurgeNone,

    [EnumMember(Value = "title_not_unlocked")]
    TitleNotUnlocked,

    [EnumMember(Value = "transport_cant_dampened")]
    TransportCantDampened,

    [EnumMember(Value = "transport_cant_locked")]
    TransportCantLocked,

    [EnumMember(Value = "transport_cant_protection")]
    TransportCantProtection,

    [EnumMember(Value = "unfriend_complete")]
    UnfriendComplete,

    [EnumMember(Value = "unfriend_failed")]
    UnfriendFailed,

    [EnumMember(Value = "wheel_side")]
    WheelSide,

    [EnumMember(Value = "wheel_spinning")]
    WheelSpinning
}

[StjJson.JsonConverter(typeof(StjConverters.TolerantStringEnumConverterFactory))]
public enum ALSocketMessageType
{
    Unknown,
    Invite,
    Welcome,

    [EnumMember(Value = "player")]
    Character,
    Correction,
    Players,

    [EnumMember(Value = "server_info")]
    ServerInfo,
    Entities,

    [EnumMember(Value = "ping_ack")]
    PingAck,
    Action,

    [EnumMember(Value = "chat_log")]
    ChatLog,
    Hit,
    SecondHands,
    Disappear,

    [EnumMember(Value = "new_map")]
    NewMap,

    [EnumMember(Value = "chest_opened")]
    ChestOpened,

    [EnumMember(Value = "chests_removed")]
    ChestsRemoved,

    [EnumMember(Value = "achievement_progress")]
    AchievementProgress,
    Drop,
    Eval,

    [EnumMember(Value = "game_error")]
    GameError,

    [EnumMember(Value = "game_response")]
    GameResponse,
    Start,

    [EnumMember(Value = "skill_timeout")]
    SkillTimeout,

    [EnumMember(Value = "party_update")]
    PartyUpdate,

    [EnumMember(Value = "q_data")]
    QueuedActionData,

    [EnumMember(Value = "upgrade")]
    QueuedActionResult,

    [EnumMember(Value = "game_log")]
    GameLog,
    Death,

    [EnumMember(Value = "disappearing_text")]
    DisappearingText,
    UI,

    [EnumMember(Value = "disconnect_reason")]
    DisconnectReason,

    [EnumMember(Value = "limitdcreport")]
    LimitDcReport,

    //members whose wire name equals the lowercased C# name carry no [EnumMember]; only underscore wire names do
    Cm,
    Magiport,
    Request,
    Track,
    Tracker,
    LostAndFound,

    [EnumMember(Value = "kill_credit")]
    KillCredit,

    [EnumMember(Value = "trade_history")]
    TradeHistory,

    [EnumMember(Value = "game_event")]
    GameEvent,

    /// <summary>Private chat.</summary>

    //appended rather than filed beside ChatLog: no member carries an explicit value, so inserting above renumbers every
    //later ordinal and fails enum-tolerance-matrix.json
    Pm,

    /// <summary>
    ///     The tavern's info reply and its bet, won and lost broadcasts all share this one event name, so the frame's own
    ///     <c>event</c> field is what tells them apart.
    /// </summary>

    //appended for the same ordinal reason as Pm
    Tavern,

    /// <summary>One transition of the tavern's dice round.</summary>

    //appended for the same ordinal reason as Pm
    Dice,

    /// <summary>
    ///     One piece of a generated map bundle. A daily dungeon's floors reach the client this way, not through G.
    /// </summary>

    //appended for the same ordinal reason as Pm
    [EnumMember(Value = "map_chunk")]
    MapChunk,

    /// <summary>
    ///     The daily dungeon's run state: timer, purse, doors, objectives and the vote in progress.
    /// </summary>

    //appended for the same ordinal reason as Pm
    Cave,

    //every other event the server sends a logged-in character, appended for the same ordinal reason
    [EnumMember(Value = "achievement_success")]
    AchievementSuccess,

    Bet,

    Blocker,

    CcReport,

    Citizen,

    Duel,

    Emote,

    Friend,

    [EnumMember(Value = "game_chat")]
    GameChat,

    [EnumMember(Value = "hardcore_info")]
    HardcoreInfo,

    Light,

    [EnumMember(Value = "map_info")]
    MapInfo,

    [EnumMember(Value = "merrit_gift")]
    MerritGift,

    [EnumMember(Value = "merrit_status")]
    MerritStatus,

    Notice,

    Online,

    [EnumMember(Value = "partym")]
    PartyChat,

    Poke,

    Poker,

    [EnumMember(Value = "pvp_list")]
    PvpList,

    Reloaded,

    [EnumMember(Value = "server_message")]
    ServerMessage
}

[StjJson.JsonConverter(typeof(StjConverters.TolerantStringEnumConverterFactory))]
public enum ALSocketEmitType
{
    Unknown,
    Attack,
    Auth,
    Bank,
    Booster,
    Buy,

    [EnumMember(Value = "cm")]
    Command,
    Compound,
    Convert,
    Craft,
    Dismantle,
    Emotion,
    Equip,
    Exchange,
    Heal,

    [EnumMember(Value = "imove")]
    InventoryMove,

    [EnumMember(Value = "leave")]
    LeaveMap,
    Loaded,
    Magiport,
    MonsterHunt,
    Move,

    [EnumMember(Value = "open_chest")]
    OpenChest,
    Party,

    [EnumMember(Value = "ping_trig")]
    Ping,
    Players,
    Property,

    [EnumMember(Value = "town")]
    ReturnToTown,
    Respawn,
    SecondHands,

    [EnumMember(Value = "sbuy")]
    SecondHandsBuy,
    Sell,
    Send,

    [EnumMember(Value = "send_updates")]
    SendUpdates,
    Skill,

    [EnumMember(Value = "stop")]
    Stop,

    [EnumMember(Value = "mail_take_item")]
    TakeMailItem,
    Tracker,

    [EnumMember(Value = "trade_buy")]
    TradeBuy,

    [EnumMember(Value = "trade_wishlist")]
    TradeWishlist,
    Transport,
    Unequip,
    Upgrade,
    Use,
    Merchant,

    //members whose wire name is just the lowercased C# name carry no [EnumMember]; only underscore names do. New members
    //go here and not in the alphabetical run above: no member carries an explicit value, so inserting up there
    //renumbers every later ordinal
    Bet,
    Cruise,
    Destroy,
    Donate,
    Enter,

    [EnumMember(Value = "equip_batch")]
    EquipBatch,

    [EnumMember(Value = "exchange_buy")]
    ExchangeBuy,
    Friend,
    Interaction,
    Join,

    [EnumMember(Value = "join_giveaway")]
    JoinGiveaway,
    LostAndFound,
    Mail,
    Pet,
    Pets,
    Say,

    [EnumMember(Value = "set_home")]
    SetHome,
    Split,
    Throw,

    [EnumMember(Value = "trade_history")]
    TradeHistory,

    [EnumMember(Value = "trade_sell")]
    TradeSell,
    Whistle,

    //appended for the same ordinal reason as the block above
    Activate,
    Blend,
    Cx,
    Destat,
    Harakiri,
    Locksmith,
    Signup,
    Tavern,

    [EnumMember(Value = "trade_swap")]
    TradeSwap
}