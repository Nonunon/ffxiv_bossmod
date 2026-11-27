namespace BossMod.Dawntrail.TreasureHunt.CenoteJaJaGural.Room1;

public enum OID : uint
{
    Boss = 0x1EBAA4, // R0.5
    CenoteWoodsman = 0x4310, // R1.9
    CenotePitcherWeed = 0x4311, // R2.4
    CenoteNetzach = 0x4312, // R3.18
    CenoteSilverLobo = 0x4307, // R4.0
    CenoteGedan = 0x4308, // R2.2
    CenoteBandercoeurl = 0x4309, // R2.5
    CenoteTohtson = 0x430A, // R1.75
    Cenotekeeper = 0x430B, // R1.7
    CenoteTohsoq = 0x430C, // R2.0
    CenoteTomaton = 0x430D, // R2.04
    CenoteTomatuxmool = 0x430E, // R2.04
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
    AutoAttack1 = 872, // UolonOfFortune/CenoteTomaton/CenoteTomatuxmool/CenoteTohtson/Cenotekeeper/CenoteGedan/CenoteWoodsman/CenoteNetzach->player, no cast, single-target
    AutoAttack2 = 870, // CenoteTohsoq/CenoteSilverLobo/CenoteBandercoeurl/CenotePitcherWeed->player, no cast, single-target
    AutoAttack3 = 871, // CenoteNecrosis->player, no cast, single-target

    NepenthicPlunge = 38291, // CenotePitcherWeed->self, 3.0s cast, range 10 90-degree cone
    CreepingHush = 38292, // CenoteNetzach->self, 3.0s cast, range 12 120-degree cone
    Ovation = 38290, // CenoteWoodsman->self, 3.0s cast, range 14 width 4 rect
    BestialFire = 38283, // CenoteBandercoeurl->location, 3.0s cast, range 5 circle
    HeadButt = 38284, // CenoteTohtson->self, 2.5s cast, range 6 120-degree cone
    AetherialBlast = 38287, // CenoteTohsoq->self, 3.0s cast, range 20 width 4 rect
    IsleDrop = 38285, // Cenotekeeper->location, 3.0s cast, range 6 circle
    Envenomate = 38281, // CenoteSilverLobo->players, 4.0s cast, width 3 rect charge
    SyrupSpout = 38288, // CenoteTomatuxmool/CenoteTomaton->self, 3.0s cast, range 10 120-degree cone
    SpinningAttack = 38289, // CenoteNecrosis->self, 3.0s cast, range 10 width 4 rect
    NeckRip = 38282, // CenoteGedan->player, no cast, single-target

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

class NepenthicPlunge(BossModule module) : Components.StandardAOEs(module, AID.NepenthicPlunge, new AOEShapeCone(10f, 45f.Degrees()));
class CreepingHush(BossModule module) : Components.StandardAOEs(module, AID.CreepingHush, new AOEShapeCone(12f, 60f.Degrees()));
class Ovation(BossModule module) : Components.StandardAOEs(module, AID.Ovation, new AOEShapeRect(14f, 2f));
class BestialFire(BossModule module) : Components.StandardAOEs(module, AID.BestialFire, 5f);
class HeadButt(BossModule module) : Components.StandardAOEs(module, AID.HeadButt, new AOEShapeCone(6f, 60f.Degrees()));
class AetherialBlast(BossModule module) : Components.StandardAOEs(module, AID.AetherialBlast, new AOEShapeRect(20f, 2f));
class Envenomate(BossModule module) : Components.BaitAwayChargeCast(module, AID.Envenomate, 1.5f);
class SyrupSpout(BossModule module) : Components.StandardAOEs(module, AID.SyrupSpout, new AOEShapeCone(10f, 60f.Degrees()));
class SpinningAttack(BossModule module) : Components.StandardAOEs(module, AID.SpinningAttack, new AOEShapeRect(10f, 2f));
class IsleDropRottenSpores(BossModule module) : Components.GroupedAOEs(module, [AID.IsleDrop, AID.RottenSpores], new AOEShapeCircle(6f));

class Spin(BossModule module) : Components.StandardAOEs(module, AID.Spin, 11f);
class Scoop(BossModule module) : Components.StandardAOEs(module, AID.Scoop, new AOEShapeCone(15f, 60f.Degrees()));
class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));

class Room1States : StateMachineBuilder
{
    public Room1States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<NepenthicPlunge>()
            .ActivateOnEnter<CreepingHush>()
            .ActivateOnEnter<Ovation>()
            .ActivateOnEnter<BestialFire>()
            .ActivateOnEnter<HeadButt>()
            .ActivateOnEnter<AetherialBlast>()
            .ActivateOnEnter<IsleDropRottenSpores>()
            .ActivateOnEnter<Envenomate>()
            .ActivateOnEnter<SyrupSpout>()
            .ActivateOnEnter<SpinningAttack>()
            .ActivateOnEnter<Spin>()
            .ActivateOnEnter<Scoop>()
            .ActivateOnEnter<MandragoraAOEs>()
            .Raw.Update = () => module.PrimaryActor.IsDestroyed || module.PrimaryActor.EventState == 7;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 993, NameID = 5057, Incomplete = true)]
public class Room1(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
