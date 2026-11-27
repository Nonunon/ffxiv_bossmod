namespace BossMod.Dawntrail.TreasureHunt.CenoteJaJaGural.Room4;

public enum OID : uint
{
    Boss = 0x1EBAA7, // R0.5
    CenoteQeziigural = 0x4325, // R3.0
    CenoteTohsoq = 0x430C, // R2.0
    CenoteMegamaguey = 0x4327, // R3.2
    CenoteTyaitya = 0x4328, // R2.0
    CenoteTulichu = 0x4326, // R3.6
    CenoteTomaton = 0x430D, // R2.04
    CenoteNecrosis = 0x430F, // R2.88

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
    AutoAttack1 = 870, // CenoteMegamaguey/CenoteTyaitya/CenoteQeziigural/CenoteTohsoq->player, no cast, single-target
    AutoAttack2 = 872, // UolonOfFortune/CenoteTulichu/CenoteTomaton->player, no cast, single-target
    AutoAttack3 = 871, // CenoteNecrosis->player, no cast, single-target

    Lumisphere = 38286, // CenoteQeziigural->location, 3.0s cast, range 6 circle
    AetherialBlast = 38287, // CenoteTohsoq/CenoteQeziigural->self, 3.0s cast, range 20 width 4 rect
    SerratedSpin = 38317, // CenoteMegamaguey->self, 3.0s cast, range 8 circle
    RootsOfAtopy = 38314, // CenoteTulichu->location, 3.0s cast, range 6 circle
    SyrupSpout = 38288, // CenoteTomaton->self, 3.0s cast, range 10 120-degree cone
    SpinningAttack = 38289, // CenoteNecrosis->self, 3.0s cast, range 10 width 4 rect
    RightWingblade = 38318, // CenoteTyaitya->self, 3.0s cast, range 8 180-degree cone
    LeftWingblade = 38319, // CenoteTyaitya->self, 3.0s cast, range 8 180-degree cone
    Tornado = 38316, // CenoteMegamaguey->location, 3.0s cast, range 6 circle
    OdiousAir = 38315, // CenoteTulichu->self, 3.0s cast, range 12 120-degree cone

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

class LumisphereTornadoRootsOfAtopyRottenSpores(BossModule module) : Components.GroupedAOEs(module, [AID.Lumisphere, AID.Tornado, AID.RootsOfAtopy, AID.RottenSpores], new AOEShapeCircle(6f));
class AetherialBlast(BossModule module) : Components.StandardAOEs(module, AID.AetherialBlast, new AOEShapeRect(20f, 2f));
class SerratedSpin(BossModule module) : Components.StandardAOEs(module, AID.SerratedSpin, 8f);
class SyrupSpout(BossModule module) : Components.StandardAOEs(module, AID.SyrupSpout, new AOEShapeCone(10f, 60f.Degrees()));
class SpinningAttack(BossModule module) : Components.StandardAOEs(module, AID.SpinningAttack, new AOEShapeRect(10f, 2f));
class OdiousAir(BossModule module) : Components.StandardAOEs(module, AID.OdiousAir, new AOEShapeCone(12f, 60f.Degrees()));
class Wingblade(BossModule module) : Components.GroupedAOEs(module, [AID.LeftWingblade, AID.RightWingblade], new AOEShapeCone(8f, 90f.Degrees()));

class Spin(BossModule module) : Components.StandardAOEs(module, AID.Spin, 11f);
class Scoop(BossModule module) : Components.StandardAOEs(module, AID.Scoop, new AOEShapeCone(15f, 60f.Degrees()));
class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));

class Room4States : StateMachineBuilder
{
    public Room4States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<LumisphereTornadoRootsOfAtopyRottenSpores>()
            .ActivateOnEnter<AetherialBlast>()
            .ActivateOnEnter<SerratedSpin>()
            .ActivateOnEnter<Wingblade>()
            .ActivateOnEnter<SyrupSpout>()
            .ActivateOnEnter<SpinningAttack>()
            .ActivateOnEnter<OdiousAir>()
            .ActivateOnEnter<Spin>()
            .ActivateOnEnter<Scoop>()
            .ActivateOnEnter<MandragoraAOEs>()
            .Raw.Update = () => module.PrimaryActor.IsDestroyed || module.PrimaryActor.EventState == 7;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 993, NameID = 5057, Incomplete = true)]
public class Room4(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
