namespace BossMod.Dawntrail.TreasureHunt.CenoteJaJaGural.Room3;

public enum OID : uint
{
    Boss = 0x1EBAA6, // R0.5
    BirdOfTheCenote1 = 0x431D, // R1.61
    BirdOfTheCenote2 = 0x431E, // R1.61
    CenoteTocoToco = 0x4324, // R0.72
    CenoteToucalibri = 0x4323, // R0.72
    CenoteSarracenia1 = 0x4319, // R2.0
    CenoteSarracenia2 = 0x431A, // R2.0
    CenoteFlytrap = 0x4320, // R0.8
    CenoteRoselet = 0x431F, // R0.8
    CenoteBloodglider = 0x431B, // R1.6
    CenoteWamoura = 0x431C, // R1.6
    CenoteMorpho = 0x4321, // R1.0
    CenoteWamouracampa = 0x4322, // R1.6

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
    AutoAttack1 = 871, // BirdOfTheCenote2->player, no cast, single-target
    AutoAttack2 = 872, // UolonOfFortune/CenoteBloodglider/CenoteWamoura/CenoteMorpho/CenoteSarracenia1/CenoteSarracenia2/CenoteRoselet/CenoteFlytrap/BirdOfTheCenote1->player, no cast, single-target
    AutoAttack3 = 870, // CenoteWamouracampa/CenoteToucalibri/CenoteTocoToco->player, no cast, single-target

    Wingbeat = 38307, // BirdOfTheCenote1/BirdOfTheCenote2->self, 3.0s cast, range 18 60-degree cone
    Feathercut = 38308, // BirdOfTheCenote2->self, 3.0s cast, range 40 width 8 rect
    BloodyCaress = 38304, // CenoteSarracenia1/CenoteSarracenia2->self, 3.0s cast, range 12 120-degree cone
    GoldDust = 38303, // CenoteSarracenia1->location, 4.0s cast, range 8 circle
    SwiftSough = 38310, // CenoteFlytrap->self, 3.0s cast, range 13 60-degree cone
    BitterNectar = 38309, // CenoteRoselet->location, 3.0s cast, range 5 circle
    Proboscis = 38305, // CenoteBloodglider/CenoteWamoura->player, no cast, single-target
    FireBreak = 38306, // CenoteWamoura->self, 2.5s cast, range 8 90-degree cone
    Tornado = 38313, // CenoteTocoToco/CenoteToucalibri->location, 3.0s cast, range 6 circle
    Incubus = 38311, // CenoteMorpho->location, 3.0s cast, range 6 circle
    FireII = 38312, // CenoteWamouracampa->location, 3.0s cast, range 5 circle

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

class Wingbeat(BossModule module) : Components.StandardAOEs(module, AID.Wingbeat, new AOEShapeCone(18f, 30f.Degrees()));
class Feathercut(BossModule module) : Components.StandardAOEs(module, AID.Feathercut, new AOEShapeRect(40f, 4f));
class GoldDust(BossModule module) : Components.StandardAOEs(module, AID.GoldDust, 8f);
class BloodyCaress(BossModule module) : Components.StandardAOEs(module, AID.BloodyCaress, new AOEShapeCone(12f, 60f.Degrees()));
class SwiftSough(BossModule module) : Components.StandardAOEs(module, AID.SwiftSough, new AOEShapeCone(13f, 30f.Degrees()));
class FireBreak(BossModule module) : Components.StandardAOEs(module, AID.FireBreak, new AOEShapeCone(8f, 45f.Degrees()));

class TornadoIncubusRottenSpores(BossModule module) : Components.GroupedAOEs(module, [AID.Tornado, AID.Incubus, AID.RottenSpores], new AOEShapeCircle(6f));
class FireIIBitterNectar(BossModule module) : Components.GroupedAOEs(module, [AID.FireII, AID.BitterNectar], new AOEShapeCircle(5f));

class Spin(BossModule module) : Components.StandardAOEs(module, AID.Spin, 11f);
class Scoop(BossModule module) : Components.StandardAOEs(module, AID.Scoop, new AOEShapeCone(15f, 60f.Degrees()));
class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));

class Room3States : StateMachineBuilder
{
    public Room3States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Feathercut>()
            .ActivateOnEnter<Wingbeat>()
            .ActivateOnEnter<GoldDust>()
            .ActivateOnEnter<BloodyCaress>()
            .ActivateOnEnter<SwiftSough>()
            .ActivateOnEnter<TornadoIncubusRottenSpores>()
            .ActivateOnEnter<FireBreak>()
            .ActivateOnEnter<FireIIBitterNectar>()
            .ActivateOnEnter<Spin>()
            .ActivateOnEnter<Scoop>()
            .ActivateOnEnter<MandragoraAOEs>()
            .Raw.Update = () => module.PrimaryActor.IsDestroyed || module.PrimaryActor.EventState == 7;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 993, NameID = 5057, Incomplete = true)]
public class Room3(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
