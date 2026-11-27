namespace BossMod.Shadowbringers.TreasureHunt.ShiftingOubliettesOfLyheGhiah.DaenOseTheAvariciousUltros;

public enum OID : uint
{
    DaenOseTheAvariciousUltros = 0x3030, // R0.75-5.1
    StylishTentacle = 0x3031, // R7.2
    SecretQueen = 0x3021, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    SecretGarlic = 0x301F, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    SecretTomato = 0x3020, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    SecretOnion = 0x301D, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    SecretEgg = 0x301E, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    FuathTrickster = 0x3033, // R0.75
    KeeperOfKeys = 0x3034, // R3.23
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 872, // DaenOseTheAvariciousUltros/BonusAdds->player, no cast, single-target
    Change = 21741, // DaenOseTheAvariciousUltros->self, 6.0s cast, single-target, boss morphs into Ultros

    TentacleVisual = 21753, // DaenOseTheAvariciousUltros->self, no cast, single-target
    Tentacle = 21754, // StylishTentacle->self, 3.0s cast, range 8 circle
    Megavolt = 21752, // DaenOseTheAvariciousUltros->self, 3.5s cast, range 11 circle
    Wallop = 21755, // StylishTentacle->self, 5.0s cast, range 20 width 10 rect
    ThunderIII = 21743, // DaenOseTheAvariciousUltros->player, 4.0s cast, single-target, tankbuster

    WaveOfTurmoilVisual = 21748, // DaenOseTheAvariciousUltros->self, 5.0s cast, single-target
    WaveOfTurmoil = 21749, // Helper->self, 5.0s cast, range 40 circle, knockback 20, away from source

    SoakingSplatter = 21750, // Helper->location, 6.5s cast, range 10 circle
    AquaBreath = 21751, // Boss->self, 3.0s cast, range 13 90-degree cone

    FallingWaterVisual = 21746, // Boss->self, 5.0s cast, single-target
    FallingWater = 21747, // Helper->player, 5.0s cast, range 8 circle, spread

    WaterspoutVisual = 21744, // Boss->self, 3.0s cast, single-target
    Waterspout = 21745, // Helper->location, 3.0s cast, range 4 circle

    Pollen = 6452, // SecretQueen->self, 3.5s cast, range 6+R circle
    TearyTwirl = 6448, // SecretOnion->self, 3.5s cast, range 6+R circle
    HeirloomScream = 6451, // SecretTomato->self, 3.5s cast, range 6+R circle
    PluckAndPrune = 6449, // SecretEgg->self, 3.5s cast, range 6+R circle
    PungentPirouette = 6450, // SecretGarlic->self, 3.5s cast, range 6+R circle
    Mash = 21767, // KeeperOfKeys->self, 3.0s cast, range 13 width 4 rect
    Inhale = 21770, // KeeperOfKeys->self, no cast, range 20 120-degree cone, attract 25 between hitboxes, shortly before Spin
    Spin = 21769, // KeeperOfKeys->self, 4.0s cast, range 11 circle
    Scoop = 21768, // KeeperOfKeys->self, 4.0s cast, range 15 120-degree cone
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

class AquaBreath(BossModule module) : Components.StandardAOEs(module, AID.AquaBreath, new AOEShapeCone(13f, 45f.Degrees()));
class Tentacle(BossModule module) : Components.StandardAOEs(module, AID.Tentacle, 8f);
class Wallop(BossModule module) : Components.StandardAOEs(module, AID.Wallop, new AOEShapeRect(20f, 5f));
class Megavolt(BossModule module) : Components.StandardAOEs(module, AID.Megavolt, 11f);
class Waterspout(BossModule module) : Components.StandardAOEs(module, AID.Waterspout, 4f);
class SoakingSplatter(BossModule module) : Components.StandardAOEs(module, AID.SoakingSplatter, 10f);
class FallingWater(BossModule module) : Components.SpreadFromCastTargets(module, AID.FallingWater, 8f);
class ThunderIII(BossModule module) : Components.SingleTargetCast(module, AID.ThunderIII);

// TODO: WaveOfTurmoil (BMR KnockbackFromCastTarget) not ported

// TODO: MandragoraAOEs (BMR GroupedAOEs) not ported
class Spin(BossModule module) : Components.StandardAOEs(module, AID.Spin, 11f);
class Mash(BossModule module) : Components.StandardAOEs(module, AID.Mash, new AOEShapeRect(13f, 2f));
class Scoop(BossModule module) : Components.StandardAOEs(module, AID.Scoop, new AOEShapeCone(15f, 60f.Degrees()));

class DaenOseTheAvariciousUltrosStates : StateMachineBuilder
{
    public DaenOseTheAvariciousUltrosStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<AquaBreath>()
            .ActivateOnEnter<Tentacle>()
            .ActivateOnEnter<Wallop>()
            .ActivateOnEnter<Megavolt>()
            .ActivateOnEnter<Waterspout>()
            .ActivateOnEnter<SoakingSplatter>()
            .ActivateOnEnter<FallingWater>()
            .ActivateOnEnter<ThunderIII>()
            .ActivateOnEnter<Spin>()
            .ActivateOnEnter<Mash>()
            .ActivateOnEnter<Scoop>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.DaenOseTheAvariciousUltros, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 745, NameID = 9808, Incomplete = true)]

public class DaenOseTheAvariciousUltros(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
