namespace BossMod.Heavensward.Raid.A10NLamebrix;

public enum OID : uint
{
    Boss = 0x1802, // R1.750, x1
    GobpressRVI = 0x1803, // R9.000, x1
    BlizzardArrow = 0x1804, // R3.800, x2
    GoblinOfFortune = 0x1806, // R0.700, x1
    Helper = 0x1807, // R0.500, x21, Helper type
    Actor1EA1A1 = 0x1EA1A1, // R0.500-2.000, x18, EventObj type
    Actor1EA209 = 0x1EA209, // R0.500, x1, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss/GoblinOfFortune->player, no cast, single-target
    GoblinRush = 6679, // Boss->players, no cast, single-target
    SingleCharge = 6807, // Boss->self, 4.3s cast, single-target
    CriticalWrath = 6812, // Boss->self, no cast, single-target
    Ability6818 = 6818, // Boss->location, no cast, ???
    Trap = 6832, // Boss->location, 2.8s cast, ???
    Trap1 = 6833, // Boss->location, 2.8s cast, ???
    SteamRoller = 6836, // Helper->self, 14.7s cast, range 15+R width 20 rect
    Ability6840 = 6840, // Helper->self, no cast, single-target
    Ability6841 = 6841, // Helper->self, no cast, single-target
    Impact = 6854, // Helper->location, no cast, range 4 circle
    Frostbite = 6855, // BlizzardArrow->self, no cast, range 50+R width 4 rect
    Laceration = 6856, // Helper->self, no cast, range 10+R width 4 rect
    SteamRoller1 = 6857, // GobpressRVI->self, 14.0s cast, single-target
    SteamRoller2 = 6858, // Helper->self, no cast, range 23+R width 20 rect
    GobswipeConklops = 6859, // Boss->self, no cast, range 50 circle
    GobspinWhooshdrops = 6860, // Boss->self, no cast, range 8 circle
    CriticalWrath1 = 6861, // Helper->players, no cast, range 4 circle
    BombToss = 6862, // Boss->players, 5.0s cast, range 6 circle
    GobrushRushgob = 6863, // Boss->players, 5.0s cast, single-target
    GobswayRumblerocks = 6864, // Boss->self, no cast, range 50 circle
    GobslashSlicetops = 6865, // Boss->self, no cast, range 50+R width 4 rect
    IlluminatiHandCannon = 6866, // Boss->self, 3.0s cast, range 50+R width 6 rect
    GobslashSlicetops1 = 7629, // Helper->player, no cast, single-target
}

public enum IconID : uint
{
    Icon23 = 23, // player
    Icon25 = 25, // player
    Icon62 = 62, // player
}

public enum TetherID : uint
{
    Tether57 = 57, // Boss->player
}

class SteamRoller(BossModule module) : Components.StandardAOEs(module, AID.SteamRoller, new AOEShapeRect(15.5f, 10));
class GobrushRushgob(BossModule module) : Components.SingleTargetCast(module, AID.GobrushRushgob);
class IlluminatiHandCannon(BossModule module) : Components.StandardAOEs(module, AID.IlluminatiHandCannon, new AOEShapeRect(51.75f, 3));

class CriticalWrath1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon25, AID.CriticalWrath1, 4, 5.1f);
class BombTossStack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon62, AID.BombToss, 6, 5.2f);
// TODO: Icon23 -> GobslashSlicetops1 (cast type 1, range 0): 4/4 marks, 6.6s later, 1 hit, 1 marked at once

class GobpressRVIAdds(BossModule module) : Components.Adds(module, (uint)OID.GobpressRVI);

class A10NLamebrixStates : StateMachineBuilder
{
    public A10NLamebrixStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<GobpressRVIAdds>()
            .ActivateOnEnter<CriticalWrath1Spread>()
            .ActivateOnEnter<BombTossStack>()
            .ActivateOnEnter<SteamRoller>()
            .ActivateOnEnter<GobrushRushgob>()
            .ActivateOnEnter<IlluminatiHandCannon>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 187, NameID = 5180, Incomplete = true)]
public class A10NLamebrix(ModuleInit init) : BossModule(init, new(0.7f, -2.2f), new ArenaBoundsCircle(18)); // TODO: arena from where players stood, not traced
