#region
using AL.Data.Monsters;
using FluentAssertions;
#endregion

namespace AL.Tests.Data.Tests;

/// <summary>
///     The shape a monster keeps whatever the payload leaves out or blanks.
/// </summary>
public class GMonsterTests
{
    /// <summary>
    ///     The cave monsters arrive with the abilities key present and set to null. Every reader indexes the dictionary
    ///     without a null check, so the record must keep an empty one rather than let the deserializer write null over the
    ///     default.
    /// </summary>
    [Test]
    public void AnAbilitiesKeySetToNullReadsAsNoAbilities()
    {
        var monster = TestJson.Data<GMonster>("""{"name":"Cave Bat","abilities":null,"spawns":null}""")!;

        monster.Abilities
               .Should()
               .NotBeNull()
               .And
               .BeEmpty();
    }

    [Test]
    public void SpawnsReadBothTimedAndHealthTriggeredEntries()
    {
        var monster = TestJson.Data<GMonster>("""{"name":"Mr. Pumpkin","spawns":[[30000,"bee"],["hp:0.75","jr",5],"junk"]}""")!;

        monster.Spawns
               .Should()
               .BeEquivalentTo(
                   [
                       new GMonsterSpawn
                       {
                           Monster = "bee",
                           Interval = 30000
                       },
                       new GMonsterSpawn
                       {
                           Monster = "jr",
                           HpThreshold = 0.75f,
                           Count = 5
                       },
                       null
                   ]);
    }

    [Test]
    public void ARescueBlockReadsAsTheRescueTuning()
    {
        var monster = TestJson.Data<GMonster>(
            """{"name":"Reindeer","rescue":{"start":0.08,"drain":0.00025,"floor":0.03,"color":"#E0493E"}}""")!;

        monster.Rescue
               .Should()
               .BeEquivalentTo(
                   new GMonsterRescue
                   {
                       Start = 0.08f,
                       Drain = 0.00025f,
                       Floor = 0.03f
                   });
    }

    [Test]
    public void AMonsterWithoutARescueBlockHasNoRescue()
    {
        var monster = TestJson.Data<GMonster>("""{"name":"Crab"}""")!;

        monster.Rescue
               .Should()
               .BeNull();
    }
}
