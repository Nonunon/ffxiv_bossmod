namespace BossMod.Stormblood.Dungeon.D14SaintMociannesArboretumHard.D142Lakhamu;

public enum OID : uint
{
    Boss = 0x2429, // R2.000, x1
    Helper = 0x233C, // R0.500, x24
    SiltGolem = 0x242A, // R2.200, x6
    Actor1EA1A1 = 0x1EA1A1, // R2.000, x16, EventObj type
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    StoneII = 12586, // Boss->player, 3.5s cast, single-target
    EmptyGaze = 12587, // Boss->self, 3.5s cast, range 65 circle
    Tectonics = 12588, // Boss->self, 3.5s cast, range 70 circle
    Earthquake = 12589, // Boss->self, 3.0s cast, single-target
    Earthquake1 = 12590, // Helper->self, 3.0s cast, range 10+R circle
    Earthquake2 = 12591, // Helper->self, 2.5s cast, range 20+R circle
    EarthShaker = 12592, // Boss->self, 4.0s cast, single-target
    EarthShaker1 = 12593, // Helper->self, no cast, range 75+R ?-degree cone
    Landslip = 12594, // Boss->self, 10.0s cast, single-target
    Landslip1 = 12595, // Helper->self, 10.0s cast, range 45 width 10 rect
    Rockslide = 12596, // SiltGolem->self, 8.0s cast, range 45 width 10 rect
    Landslip2 = 12607, // Helper->self, 10.0s cast, range 45 width 13 rect
}

public enum IconID : uint
{
    Icon40 = 40, // player
}

class StoneII(BossModule module) : Components.SingleTargetCast(module, AID.StoneII);
class EmptyGaze(BossModule module) : Components.RaidwideCast(module, AID.EmptyGaze);
class Tectonics(BossModule module) : Components.RaidwideCast(module, AID.Tectonics);
class Earthquake1(BossModule module) : Components.StandardAOEs(module, AID.Earthquake1, 10.5f);
class Earthquake2(BossModule module) : Components.StandardAOEs(module, AID.Earthquake2, 20.5f);
class Landslip1(BossModule module) : Components.StandardAOEs(module, AID.Landslip1, new AOEShapeRect(45, 5));
class Rockslide(BossModule module) : Components.StandardAOEs(module, AID.Rockslide, new AOEShapeRect(45, 5));
class Landslip2(BossModule module) : Components.StandardAOEs(module, AID.Landslip2, new AOEShapeRect(45, 6.5f));

// TODO: Icon40 -> EarthShaker1 (cast type 3, range 75): 3/4 marks, 4.1s later, 1 hit, 2 marked at once

class D142LakhamuStates : StateMachineBuilder
{
    public D142LakhamuStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<StoneII>()
            .ActivateOnEnter<EmptyGaze>()
            .ActivateOnEnter<Tectonics>()
            .ActivateOnEnter<Earthquake1>()
            .ActivateOnEnter<Earthquake2>()
            .ActivateOnEnter<Landslip1>()
            .ActivateOnEnter<Rockslide>()
            .ActivateOnEnter<Landslip2>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 584, NameID = 7660, Incomplete = true)]
public class D142Lakhamu(ModuleInit init) : BossModule(init, new(87.2f, -83.3f), new ArenaBoundsCircle(20)); // TODO: arena from where players stood, not traced
