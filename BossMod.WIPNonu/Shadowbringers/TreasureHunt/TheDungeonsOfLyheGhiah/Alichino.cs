namespace BossMod.Shadowbringers.TreasureHunt.DungeonsOfLyheGhiah.Alichino;

public enum OID : uint
{
    Alichino = 0x2BA7, //R=3.3
    SweetSong = 0x2BAA, // R1.0
    Alich = 0x2BA8, // R0.9
    Ino = 0x2BA9, // R0.9
    DungeonQueen = 0x2A0A, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    DungeonGarlic = 0x2A08, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    DungeonTomato = 0x2A09, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    DungeonOnion = 0x2A06, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    DungeonEgg = 0x2A07, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    KeeperOfKeys = 0x2A05, // R3.23
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 872, // Alichino/Ino/Alich->player, no cast, single-target

    Knockout = 17880, // Alichino->player, 4.0s cast, single-target, tankbuster
    ManiacalLaughter = 17884, // Alichino->self, 3.0s cast, single-target
    HeatGazeDonut1 = 17883, // Alichino->self, 3.0s cast, range 5-10 donut
    HeatGazeDonut2 = 17887, // Ino->self, 3.0s cast, range 5-10 donut
    HeatGazeCone1 = 17881, // Alichino->self, 3.0s cast, range 40+R 120-degree cone
    HeatGazeCone2 = 17886, // Alich->self, 3.0s cast, range 19+R 60-degree cone
    DiscordantEcho = 17885, // SweetSong->self, 3.0s cast, range 6 circle
    Slapstick = 17882, // Alichino->self, 3.0s cast, range 50 circle

    Pollen = 6452, // DungeonQueen->self, 3.5s cast, range 6+R circle
    TearyTwirl = 6448, // DungeonOnion->self, 3.5s cast, range 6+R circle
    HeirloomScream = 6451, // DungeonTomato->self, 3.5s cast, range 6+R circle
    PluckAndPrune = 6449, // DungeonEgg->self, 3.5s cast, range 6+R circle
    PungentPirouette = 6450, // DungeonGarlic->self, 3.5s cast, range 6+R circle
    Mash = 17852, // KeeperOfKeys->self, 2.5s cast, range 12+R width 4 rect
    Scoop = 17853, // KeeperOfKeys->self, 4.0s cast, range 15 120-degree cone
    Inhale = 17855, // KeeperOfKeys->self, no cast, range 20 120-degree cone, attract 25 between hitboxes, shortly before Spin
    Spin = 17854, // KeeperOfKeys->self, 2.5s cast, range 11 circle
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

class DiscordantEcho(BossModule module) : Components.StandardAOEs(module, AID.DiscordantEcho, 6f);
class HeatGazeDonut(BossModule module) : Components.GroupedAOEs(module, [AID.HeatGazeDonut1, AID.HeatGazeDonut2], new AOEShapeDonut(5f, 10f));
class HeatGazeConeBig(BossModule module) : Components.StandardAOEs(module, AID.HeatGazeCone1, new AOEShapeCone(43.3f, 60f.Degrees()));
class HeatGazeConeSmall(BossModule module) : Components.StandardAOEs(module, AID.HeatGazeCone2, new AOEShapeCone(19.9f, 30f.Degrees()));
class Slapstick(BossModule module) : Components.RaidwideCast(module, AID.Slapstick);
class Knockout(BossModule module) : Components.SingleTargetCast(module, AID.Knockout);

class Spin(BossModule module) : Components.StandardAOEs(module, AID.Spin, 11f);
class Mash(BossModule module) : Components.StandardAOEs(module, AID.Mash, new AOEShapeRect(15.23f, 2f));
class Scoop(BossModule module) : Components.StandardAOEs(module, AID.Scoop, new AOEShapeCone(15f, 60f.Degrees()));

// TODO: MandragoraAOEs (BMR GroupedAOEs) not ported

class AlichinoStates : StateMachineBuilder
{
    public AlichinoStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DiscordantEcho>()
            .ActivateOnEnter<HeatGazeDonut>()
            .ActivateOnEnter<HeatGazeConeBig>()
            .ActivateOnEnter<HeatGazeConeSmall>()
            .ActivateOnEnter<Slapstick>()
            .ActivateOnEnter<Knockout>()
            .ActivateOnEnter<HeatGazeConeSmall>()
            .ActivateOnEnter<Spin>()
            .ActivateOnEnter<Mash>()
            .ActivateOnEnter<Scoop>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.Alichino, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 688, NameID = 8955, Incomplete = true)]
public class Alichino(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
