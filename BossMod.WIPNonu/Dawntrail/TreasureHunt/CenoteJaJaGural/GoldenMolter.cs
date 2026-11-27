namespace BossMod.Dawntrail.TreasureHunt.CenoteJaJaGural.GoldenMolter;

public enum OID : uint
{
    Boss = 0x4306, // R4.8
    VasoconstrictorPool = 0x1EBCB8, // R0.5

    TuraliOnion = 0x4300, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    TuraliEggplant = 0x4301, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    TuraliGarlic = 0x4302, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    TuraliTomato = 0x4303, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    TuligoraQueen = 0x4304, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    UolonOfFortune = 0x42FF, // R3.5
    AlpacaOfFortune = 0x42FE, // R1.8
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack1 = 870, // Boss->player, no cast, single-target
    AutoAttack2 = 872, // UolonOfFortune->player, no cast, single-target
    Teleport = 38264, // Boss->location, no cast, single-target

    Lap = 38274, // Boss->player, 5s cast, single-target tankbuster

    LightburstVisual = 38276, // Helper->location, no cast, range 40 circle visual
    Lightburst = 38275, // Boss->self, 5s cast, single-target raidwide

    Crypsis1 = 38265, // Boss->self, 3s cast, single-target
    Crypsis2 = 38266, // Boss->self, 3s cast, single-target
    GoldenGall = 38267, // Boss->self, 7s cast, range 40 180-degree cone

    GoldenRadianceVisual = 38272, // Boss->self, 2.7+0.3s cast, single-target visual
    GoldenRadiance = 38273, // Helper->location, 3s cast, range 5 circle

    BlindingLightVisual = 38248, // Boss->self, no cast, single-target
    BlindingLight = 38580, // Helper->players, 5s cast, range 6 circle spread

    AetherialLightVisual = 38270, // Boss->self, 4.7+0.3s cast, single-target visual
    AetherialLight = 38271, // Helper->self, 5s cast, range 40 60-degree cone

    VasoconstrictorVisual = 38269, // Boss->location, no cast, range 6 circle visual
    Vasoconstrictor1 = 38335, // Helper->self, 5.7s cast, range 6 circle
    Vasoconstrictor2 = 38336, // Helper->self, 7.3s cast, range 6 circle
    Vasoconstrictor3 = 38337, // Helper->self, 9.3s cast, range 6 circle
    VasoconstrictorPool = 38268, // Boss->location, 4+0.6s cast, range 6 circle

    Inhale = 38280, // UolonOfFortune->self, 0.5s cast, range 27 120-degree cone
    Spin = 38279, // UolonOfFortune->self, 3.0s cast, range 11 circle
    Scoop = 38278, // UolonOfFortune->self, 4.0s cast, range 15 120-degree cone
    RottenSpores = 38277, // UolonOfFortune->location, 3.0s cast, range 6 circle
    TearyTwirl = 32301, // TuraliOnion->self, 3.5s cast, range 7 circle
    HeirloomScream = 32304, // TuraliTomato->self, 3.5s cast, range 7 circle
    PungentPirouette = 32303, // TuraliGarlic->self, 3.5s cast, range 7 circle
    PluckAndPrune = 32302, // TuraliEggplant->self, 3.5s cast, range 7 circle
    Pollen = 32305, // TuligoraQueen->self, 3.5s cast, range 7 circle
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

public enum SID : uint
{
    Concealed = 3997, // Boss->Boss, extra=0x2
    Slime = 569 // Boss->player, extra=0x0
}

class Lap(BossModule module) : Components.SingleTargetCast(module, AID.Lap);
class Lightburst(BossModule module) : Components.RaidwideCast(module, AID.Lightburst);

// TODO: Crypsis (BMR BossComponent) not ported

class GoldenGall(BossModule module) : Components.StandardAOEs(module, AID.GoldenGall, new AOEShapeCone(40f, 90f.Degrees()));
class GoldenRadiance(BossModule module) : Components.StandardAOEs(module, AID.GoldenRadiance, 5f);
class BlindingLight(BossModule module) : Components.SpreadFromCastTargets(module, AID.BlindingLight, 6f);

// TODO: AetherialLight (BMR StandardAOEs) not ported

class Vasoconstrictor(BossModule module) : Components.GroupedAOEs(module, [AID.Vasoconstrictor1, AID.Vasoconstrictor2, AID.Vasoconstrictor3], new AOEShapeCircle(6f));

// TODO: VasoconstrictorPool (BMR GenericAOEs) not ported

class Spin(BossModule module) : Components.StandardAOEs(module, AID.Spin, 11f);
class RottenSpores(BossModule module) : Components.StandardAOEs(module, AID.RottenSpores, 6f);
class Scoop(BossModule module) : Components.StandardAOEs(module, AID.Scoop, new AOEShapeCone(15f, 60f.Degrees()));
class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));

class GoldenMolterStates : StateMachineBuilder
{
    public GoldenMolterStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Lap>()
            .ActivateOnEnter<Lightburst>()
            .ActivateOnEnter<GoldenGall>()
            .ActivateOnEnter<GoldenRadiance>()
            .ActivateOnEnter<BlindingLight>()
            .ActivateOnEnter<Vasoconstrictor>()
            .ActivateOnEnter<MandragoraAOEs>()
            .ActivateOnEnter<Spin>()
            .ActivateOnEnter<Scoop>()
            .ActivateOnEnter<RottenSpores>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "Kismet, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 993, NameID = 13248, Incomplete = true)]
public class GoldenMolter(ModuleInit init) : SharedBoundsBoss(init); // TODO: BMR arena and enemy drawing not ported
