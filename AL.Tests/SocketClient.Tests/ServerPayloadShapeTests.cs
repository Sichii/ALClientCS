#region
using AL.Client.Helpers;
using AL.Core.Helpers;
using AL.SocketClient.Definitions;
using AL.SocketClient.Model;
using AL.SocketClient.SocketModel;
using FluentAssertions;
#endregion

namespace AL.Tests.SocketClient.Tests;

/// <summary>
///     Payload shapes the server sends that an earlier model rejected or misread.
/// </summary>
public class ServerPayloadShapeTests
{
    [Test]
    public void ADiceSettlementOnAFractionalNumberParses()
    {
        const string RESPONSE = """{ "response": "data", "place": "dice", "num": 49.5, "dir": "down", "payout": 100 }""";

        var data = TestJson.Socket<GameResponseData>(RESPONSE)!;

        data.Num
            .Should()
            .Be(49.5);
    }

    [Test]
    public void AReflectHitCarriesNoSource()
    {
        const string HIT = """{ "hid": "monsterId", "id": "playerId", "reflect": 12 }""";

        var data = TestJson.Socket<HitData>(HIT)!;

        data.Source
            .Should()
            .BeNull();
    }

    [Test]
    public void AServerInfoWithOnlyNonBossObjectsHoldsNoBosses()
    {
        const string SERVER_INFO = """
                                   {
                                     "schedule": { "monday": ["goo"] },
                                     "witchcipher": { "live": false },
                                     "duels": { "a": { "live": true } },
                                     "event_flags": { "x": true },
                                     "franky": { "live": true, "hp": 10, "max_hp": 20, "x": 1, "y": 2, "map": "main", "target": null }
                                   }
                                   """;

        var info = TestJson.Socket<EventAndBossData>(SERVER_INFO)!;

        info.BossInfo
            .Keys
            .Should()
            .BeEquivalentTo("franky");
    }

    [Test]
    public void ABossWithoutCoordinatesKeepsThemNull()
    {
        var info = TestJson.Socket<EventAndBossData>("""{ "franky": { "live": false } }""")!;

        info.BossInfo["franky"]
            .X
            .Should()
            .BeNull();
    }

    [Test]
    [Arguments("cant_enter", GameResponseType.CantEnter)]
    [Arguments("cant_escape", GameResponseType.CantEscape)]
    public void AReasonBorneCodeClassifies(string reason, GameResponseType expected)
    {
        var data = TestJson.Socket<GameResponseData>(
            $$"""{ "response": "data", "place": "enter", "failed": true, "reason": "{{reason}}" }""")!;

        data.ResponseType
            .Should()
            .Be(expected);
    }

    [Test]
    public void AReasonOnASuccessfulDataFrameIsNotACode()
    {
        var data = TestJson.Socket<GameResponseData>(
            """{ "response": "data", "place": "enter", "success": true, "reason": "cant_enter" }""")!;

        data.ResponseType
            .Should()
            .Be(GameResponseType.Data);
    }

    [Test]
    public void ATrickOrTreatKnockParsesWithBareBooleansAndAnIndexedDoor()
    {
        const string UI
            = """{ "type": "trickortreat", "name": "a", "door": 3, "parcel": true, "laugh": true, "event": true, "cevent": true }""";

        var data = TestJson.Socket<UIData>(UI)!;

        data.Door
            .Should()
            .Be(3);

        data.Parcel
            .Should()
            .BeTrue();

        data.Laugh
            .Should()
            .BeTrue();

        data.Event
            .Should()
            .Be("True");

        data.CEvent
            .Should()
            .Be("True");
    }

    [Test]
    public void ABareDataResponseWithoutAKnownReasonStaysData()
    {
        var data = TestJson.Socket<GameResponseData>("""{ "response": "data", "place": "x", "reason": "nonsense" }""")!;

        data.ResponseType
            .Should()
            .Be(GameResponseType.Data);
    }

    [Test]
    public void TheLastPredictionsSurviveAMerge()
    {
        var character = TestJson.Socket<Character>("""{ "id": "Ranger", "x": 0, "y": 0 }""")!;
        var prediction = new Prediction();

        typeof(Character).GetProperty(nameof(Character.LastPredictions))!.SetValue(
            character,
            new Dictionary<int, Prediction>
            {
                [3] = prediction
            });

        ShallowMerge<Character>.Merge(TestJson.Socket<Character>("""{ "id": "Ranger", "x": 5, "y": 5 }""")!, character);

        character.LastPredictions
                 .Should()
                 .ContainKey(3);
    }

    [Test]
    [Arguments("emote", ALSocketMessageType.Emote)]
    [Arguments("game_chat", ALSocketMessageType.GameChat)]
    [Arguments("map_info", ALSocketMessageType.MapInfo)]
    [Arguments("partym", ALSocketMessageType.PartyChat)]
    [Arguments("pvp_list", ALSocketMessageType.PvpList)]
    [Arguments("server_message", ALSocketMessageType.ServerMessage)]
    public void NewMessageTypesParse(string wireName, ALSocketMessageType expected)
    {
        EnumHelper.TryParse(wireName, out ALSocketMessageType actual)
                  .Should()
                  .BeTrue();

        actual.Should()
              .Be(expected);
    }
}