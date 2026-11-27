namespace BossMod.Heavensward.Trial.T06Sophia;

public enum OID : uint
{
    Boss = 0x178A, // R5.000, x1
    Helper = 0x19A, // R0.500, x8
    Helper2 = 0x1B2, // R0.500, x21, Helper type
    Barbelo = 0x178B, // R5.000, x1
    TheSecondDemiurge = 0x178D, // R0.750, x1
    TheThirdDemiurge = 0x178E, // R0.750, x1
    TheFirstDemiurge = 0x178F, // R0.750, x1
    Actor1EA199 = 0x1EA199, // R0.500, x1, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // TheFirstDemiurge->player, no cast, single-target
    AutoAttack1 = 871, // TheThirdDemiurge->player, no cast, single-target
    AutoAttack2 = 872, // TheSecondDemiurge->player, no cast, single-target
    Quasar = 6510, // Boss->self, 2.7s cast, single-target
    Quasar1 = 6511, // Helper2->location, 5.2s cast, range 1 circle
    Ability6512 = 6512, // Helper->player, no cast, single-target
    ThunderIII = 6514, // Boss->self, 3.0s cast, range 15+R circle
    AeroIII = 6515, // Boss->self, 3.0s cast, range 5+R circle
    ThunderII = 6516, // Boss->self, 3.0s cast, range 15+R 90-degree cone
    DischordantDamnation = 6517, // Helper2->self, no cast, range 40 circle
    DischordantDamnation1 = 6519, // Helper2->self, no cast, range 40 circle
    RingOfPain = 6524, // TheThirdDemiurge->self, 3.0s cast, range 5 circle
    HorizontalKenoma = 6526, // TheFirstDemiurge->self, 2.0s cast, single-target
    Revengeance = 6527, // Helper2->player, no cast, single-target
    CloudyHeavens = 6528, // Boss->self, 3.0s cast, range 50+R circle
    TheScalesOfWisdom = 6529, // Boss->self, no cast, range 60 circle
    LightDew = 6530, // Barbelo->self, 1.0s cast, range 50+R width 18 rect
    Ability6531 = 6531, // Boss->self, no cast, single-target
    Ability6532 = 6532, // Boss->self, no cast, single-target
    Onrush = 6533, // Boss->self, 1.0s cast, range 50+R width 16 rect
    AutoAttack3 = 6534, // Boss->player, no cast, single-target
    Cintamani = 6535, // Boss->self, no cast, range 45+R circle
    Ability6732 = 6732, // Helper2->self, no cast, range 80 circle
    Quasar2 = 6792, // Helper2->location, 5.0s cast, range 15 circle
    TheScalesOfWisdom1 = 6881, // Helper2->self, no cast, range 80+R circle
}

public enum IconID : uint
{
    Icon77 = 77, // player
    Icon78 = 78, // player
}

public enum TetherID : uint
{
    Tether17 = 17, // Helper2->Boss
}

class ThunderIII(BossModule module) : Components.StandardAOEs(module, AID.ThunderIII, 20);
class AeroIII(BossModule module) : Components.StandardAOEs(module, AID.AeroIII, 10);
class ThunderII(BossModule module) : Components.StandardAOEs(module, AID.ThunderII, new AOEShapeCone(20, 45.Degrees()));
class RingOfPain(BossModule module) : Components.StandardAOEs(module, AID.RingOfPain, 5);
class CloudyHeavens(BossModule module) : Components.RaidwideCast(module, AID.CloudyHeavens);
class LightDew(BossModule module) : Components.StandardAOEs(module, AID.LightDew, new AOEShapeRect(55, 9));
class Onrush(BossModule module) : Components.StandardAOEs(module, AID.Onrush, new AOEShapeRect(55, 8));
class Quasar2(BossModule module) : Components.StandardAOEs(module, AID.Quasar2, 15);

// TODO: Icon77 -> DischordantDamnation1 (cast type 2, range 40): 2/2 marks, 5.2s later, 6 hit, 2 marked at once
// TODO: Icon78 -> DischordantDamnation1 (cast type 2, range 40): 1/2 marks, 5.2s later, 6 hit, 2 marked at once

class TheSecondDemiurgeAdds(BossModule module) : Components.Adds(module, (uint)OID.TheSecondDemiurge);
class TheThirdDemiurgeAdds(BossModule module) : Components.Adds(module, (uint)OID.TheThirdDemiurge);
class TheFirstDemiurgeAdds(BossModule module) : Components.Adds(module, (uint)OID.TheFirstDemiurge);

class T06SophiaStates : StateMachineBuilder
{
    public T06SophiaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<TheSecondDemiurgeAdds>()
            .ActivateOnEnter<TheThirdDemiurgeAdds>()
            .ActivateOnEnter<TheFirstDemiurgeAdds>()
            .ActivateOnEnter<ThunderIII>()
            .ActivateOnEnter<AeroIII>()
            .ActivateOnEnter<ThunderII>()
            .ActivateOnEnter<RingOfPain>()
            .ActivateOnEnter<CloudyHeavens>()
            .ActivateOnEnter<LightDew>()
            .ActivateOnEnter<Onrush>()
            .ActivateOnEnter<Quasar2>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 183, NameID = 5199, Incomplete = true)]
public class T06Sophia(ModuleInit init) : BossModule(init, new(-0.2f, 1.3f), new ArenaBoundsCircle(19)); // TODO: arena from where players stood, not traced
