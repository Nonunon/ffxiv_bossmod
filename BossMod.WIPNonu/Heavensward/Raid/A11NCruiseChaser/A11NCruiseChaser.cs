namespace BossMod.Heavensward.Raid.A11NCruiseChaser;

public enum OID : uint
{
    Boss = 0x17A5, // R4.998, x1
    Helper = 0x19A, // R0.500, x15, Helper type
    CruiseChaser1 = 0x17A6, // R0.850, x1
    EDD = 0x17A7, // R2.500, x2
    Claster = 0x17A8, // R0.600, x9
    LapisLazuli = 0x17A9, // R2.700, x2
    ElectromagneticCoil = 0x17AA, // R4.000, x3
    PlasmaShield = 0x17D5, // R2.550, x1, Part type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    AutoAttack1 = 871, // EDD->player, no cast, single-target
    EternalDarkness = 6681, // Boss->location, 8.0s cast, range 30 circle
    SelfDetonate = 6726, // EDD->self, 3.0s cast, range 50 circle
    Plummet = 6727, // ElectromagneticCoil->self, 3.0s cast, range 5 circle
    Blastoff = 6728, // Boss->self, no cast, range 15 circle
    Transform = 6729, // CruiseChaser1->self, no cast, single-target
    Ability6730 = 6730, // CruiseChaser1->self, no cast, single-target
    BlasstyBlaster = 6733, // CruiseChaser1->location, no cast, range 30 circle
    Transform1 = 6734, // CruiseChaser1->self, 3.0s cast, range 0 ???
    PerfectLanding = 6735, // Helper->self, 9.0s cast, range 15 circle
    OpticalSight = 6736, // Boss->self, 2.0s cast, single-target
    OpticalSight1 = 6737, // Boss->self, 2.0s cast, single-target
    OpticalSight2 = 6738, // Boss->self, 2.0s cast, single-target
    HawkBlaster = 6739, // Helper->location, 3.0s cast, range 10 circle
    SuperHawkBlaster = 6740, // Helper->players, no cast, range 10 circle
    HawkBlaster1 = 6741, // Helper->location, 4.0s cast, range 18 circle
    Photon = 6742, // Boss->self, 3.0s cast, single-target
    Photon1 = 6743, // Helper->player, no cast, single-target
    PropellerWind = 6744, // Boss->self, 7.0s cast, range 50 circle
    GA100 = 6745, // Boss->players, 8.0s cast, range 50 circle
    Ability6746 = 6746, // Boss->self, no cast, single-target
    Ability6747 = 6747, // Claster->location, no cast, ???
    AssaultCannon = 6748, // Claster->self, 2.5s cast, range 45+R width 2 rect
    RightLaserSword = 6749, // Boss->self, 2.5s cast, range 5+R 210-degree cone
    LeftLaserSword = 6750, // Boss->self, 2.5s cast, range 5+R 210-degree cone
    BlasstyCharge = 6751, // Boss->self/player, 3.0s cast, range 50+R width 10 rect
    SpinCrusher = 6752, // Boss->self, 2.5s cast, range 5+R 120-degree cone
    LimitCut = 6784, // Boss->self, 2.0s cast, single-target
    SelfDetonate1 = 6829, // ElectromagneticCoil->self, 3.0s cast, range 40 circle
}

public enum IconID : uint
{
    Icon30 = 30, // player
    Icon41 = 41, // player
    Icon87 = 87, // player
    Icon90 = 90, // player
}

class EternalDarkness(BossModule module) : Components.RaidwideCast(module, AID.EternalDarkness);
class SelfDetonate(BossModule module) : Components.RaidwideCast(module, AID.SelfDetonate);
class Plummet(BossModule module) : Components.StandardAOEs(module, AID.Plummet, 5);
class PerfectLanding(BossModule module) : Components.StandardAOEs(module, AID.PerfectLanding, 15);
class HawkBlaster(BossModule module) : Components.StandardAOEs(module, AID.HawkBlaster, 10);
class HawkBlaster1(BossModule module) : Components.StandardAOEs(module, AID.HawkBlaster1, 18);
class PropellerWind(BossModule module) : Components.RaidwideCast(module, AID.PropellerWind);
class AssaultCannon(BossModule module) : Components.StandardAOEs(module, AID.AssaultCannon, new AOEShapeRect(45.6f, 1));
class RightLaserSword(BossModule module) : Components.StandardAOEs(module, AID.RightLaserSword, new AOEShapeCone(10, 105.Degrees()));
class LeftLaserSword(BossModule module) : Components.StandardAOEs(module, AID.LeftLaserSword, new AOEShapeCone(10, 105.Degrees()));
class SpinCrusher(BossModule module) : Components.StandardAOEs(module, AID.SpinCrusher, new AOEShapeCone(10, 60.Degrees()));
class SelfDetonate1(BossModule module) : Components.RaidwideCast(module, AID.SelfDetonate1);

class GA100Stack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon87, AID.GA100, 50, 5.5f);
class SuperHawkBlasterSpread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon90, AID.SuperHawkBlaster, 10, 5.1f);
// TODO: Icon30 -> SuperHawkBlaster (cast type 2, range 10): 2/2 marks, 5.1s later, 1.5 hit, 1 marked at once
// TODO: Icon41 -> BlasstyCharge (cast type 4, range 50): 2/2 marks, 4.5s later, 1 hit, 1 marked at once

class EDDAdds(BossModule module) : Components.Adds(module, (uint)OID.EDD);
class LapisLazuliAdds(BossModule module) : Components.Adds(module, (uint)OID.LapisLazuli);

class A11NCruiseChaserStates : StateMachineBuilder
{
    public A11NCruiseChaserStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<EDDAdds>()
            .ActivateOnEnter<LapisLazuliAdds>()
            .ActivateOnEnter<GA100Stack>()
            .ActivateOnEnter<SuperHawkBlasterSpread>()
            .ActivateOnEnter<EternalDarkness>()
            .ActivateOnEnter<SelfDetonate>()
            .ActivateOnEnter<Plummet>()
            .ActivateOnEnter<PerfectLanding>()
            .ActivateOnEnter<HawkBlaster>()
            .ActivateOnEnter<HawkBlaster1>()
            .ActivateOnEnter<PropellerWind>()
            .ActivateOnEnter<AssaultCannon>()
            .ActivateOnEnter<RightLaserSword>()
            .ActivateOnEnter<LeftLaserSword>()
            .ActivateOnEnter<SpinCrusher>()
            .ActivateOnEnter<SelfDetonate1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 188, NameID = 5186, Incomplete = true)]
public class A11NCruiseChaser(ModuleInit init) : BossModule(init, new(0, 45), new ArenaBoundsCircle(25)); // TODO: core spot where players stood (~85% of samples), not traced; some samples 40-60y out
