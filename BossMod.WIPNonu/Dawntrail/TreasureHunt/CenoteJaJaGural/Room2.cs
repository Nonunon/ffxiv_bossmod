namespace BossMod.Dawntrail.TreasureHunt.CenoteJaJaGural.Room2;

public enum OID : uint
{
    Boss = 0x1EBAA5, // R0.5
    CenoteWoodsman = 0x4310, // R1.9
    CenoteBranchbearer = 0x4313, // R3.375
    CenoteSlammer = 0x4316, // R4.169
    CenoteAlligator = 0x4318, // R2.97
    CenoteMonstera = 0x4314, // R2.8
    CenotePitcherWeed = 0x4311, // R2.4
    CenoteMourner = 0x4315, // R1.56
    CenoteLeafkin = 0x4317, // R1.4

    UolonOfFortune = 0x42FF, // R3.5
    AlpacaOfFortune = 0x42FE, // R1.8
    TuraliOnion = 0x4300, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    TuraliEggplant = 0x4301, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    TuraliGarlic = 0x4302, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    TuraliTomato = 0x4303, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    TuligoraQueen = 0x4304, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
}

public enum AID : uint
{
    AutoAttack1 = 872, // UolonOfFortune/CenoteMourner/CenoteLeafkin/CenoteMonstera/CenoteWoodsman/UolonOfFortune->player, no cast, single-target
    AutoAttack2 = 871, // CenoteBranchbearer->player, no cast, single-target
    AutoAttack3 = 870, // CenotePitcherWeed/CenoteSlammer/CenoteAlligator->player, no cast, single-target

    TornadicSerenade = 38294, // CenoteBranchbearer->location, 3.0s cast, range 6 circle
    SwiftwindSerenade = 38293, // CenoteBranchbearer->self, 3.0s cast, range 40 width 8 rect
    Ovation = 38290, // CenoteWoodsman->self, 3.0s cast, range 14 width 4 rect
    GravelShower = 38300, // CenoteSlammer->self, 3.0s cast, range 10 width 4 rect
    Flatten = 38299, // CenoteSlammer->self, 2.5s cast, range 8 90-degree cone
    CriticalBite = 38302, // CenoteAlligator->self, 3.0s cast, range 10 120-degree cone
    WaterIII = 38296, // CenoteMonstera->location, 4.0s cast, range 8 circle
    NepenthicPlunge = 38291, // CenotePitcherWeed->self, 3.0s cast, range 10 90-degree cone
    Dissever = 38295, // CenoteMonstera->self, 3.0s cast, range 10 90-degree cone
    PollenCorona = 38298, // CenoteMourner->self, 4.0s cast, range 8 circle
    Tornado = 38301, // CenoteLeafkin->location, 3.0s cast, range 6 circle
    DoubleSmash = 38297, // CenoteMourner->self, 3.0s cast, range 10 120-degree cone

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

class SwiftwindSerenade(BossModule module) : Components.StandardAOEs(module, AID.SwiftwindSerenade, new AOEShapeRect(40f, 4f));
class Ovation(BossModule module) : Components.StandardAOEs(module, AID.Ovation, new AOEShapeRect(14f, 2f));
class GravelShower(BossModule module) : Components.StandardAOEs(module, AID.GravelShower, new AOEShapeRect(10f, 2f));
class Flatten(BossModule module) : Components.StandardAOEs(module, AID.Flatten, new AOEShapeCone(8f, 45f.Degrees()));

class WaterIIIPollenCorona(BossModule module) : Components.GroupedAOEs(module, [AID.WaterIII, AID.PollenCorona], new AOEShapeCircle(8f));
class DisseverNepenthicPlunge(BossModule module) : Components.GroupedAOEs(module, [AID.Dissever, AID.NepenthicPlunge], new AOEShapeCone(10f, 45f.Degrees()));
class DoubleSmashCriticalBite(BossModule module) : Components.GroupedAOEs(module, [AID.DoubleSmash, AID.CriticalBite], new AOEShapeCone(10f, 60f.Degrees()));
class TornadoTornadicSerenadeRottenSpores(BossModule module) : Components.GroupedAOEs(module, [AID.Tornado, AID.TornadicSerenade, AID.RottenSpores], new AOEShapeCircle(6f));

class Spin(BossModule module) : Components.StandardAOEs(module, AID.Spin, 11f);
class Scoop(BossModule module) : Components.StandardAOEs(module, AID.Scoop, new AOEShapeCone(15f, 60f.Degrees()));
class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));

class Room2States : StateMachineBuilder
{
    public Room2States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<WaterIIIPollenCorona>()
            .ActivateOnEnter<SwiftwindSerenade>()
            .ActivateOnEnter<Ovation>()
            .ActivateOnEnter<GravelShower>()
            .ActivateOnEnter<Flatten>()
            .ActivateOnEnter<DisseverNepenthicPlunge>()
            .ActivateOnEnter<DoubleSmashCriticalBite>()
            .ActivateOnEnter<TornadoTornadicSerenadeRottenSpores>()
            .ActivateOnEnter<Spin>()
            .ActivateOnEnter<Scoop>()
            .ActivateOnEnter<MandragoraAOEs>()
            .Raw.Update = () => module.PrimaryActor.IsDestroyed || module.PrimaryActor.EventState == 7;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 993, NameID = 5057, Incomplete = true)]
public class Room2(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
