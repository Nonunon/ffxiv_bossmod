namespace BossMod.Stormblood.Dungeon.D11FractalContinuumHard.D112UltimaWarrior;

public enum OID : uint
{
    Boss = 0x20C4, // R3.000, x1
    Motherbit = 0x18D6, // R0.500, x42
    Actor1EA8C5 = 0x1EA8C5, // R0.500, x1, EventObj type
    Actor1EA8C6 = 0x1EA8C6, // R0.500, x1, EventObj type
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    CitadelBuster = 10130, // Boss->self, 4.0s cast, range 40+R width 6 rect
    Aetheroplasm = 10131, // Boss->player, 3.0s cast, single-target
    CeruleumVent = 10132, // Boss->self, 3.0s cast, range 40+R circle
    PrimordialAether = 10134, // Boss->self, 6.0s cast, single-target
    DischordantCleansing = 10138, // Motherbit->player, no cast, single-target
    DischordantCleansing1 = 10140, // Motherbit->player, no cast, single-target
    InfiniteFire = 10141, // Motherbit->player, no cast, single-target
    InfiniteIce = 10142, // Motherbit->player, no cast, single-target
}

public enum IconID : uint
{
    Icon77 = 77, // player
    Icon78 = 78, // player
}

public enum TetherID : uint
{
    Tether74 = 74, // Boss->Motherbit
}

class CitadelBuster(BossModule module) : Components.StandardAOEs(module, AID.CitadelBuster, new AOEShapeRect(43, 3));
class Aetheroplasm(BossModule module) : Components.SingleTargetCast(module, AID.Aetheroplasm);
class CeruleumVent(BossModule module) : Components.RaidwideCast(module, AID.CeruleumVent);

// TODO: Icon77 -> CitadelBuster (cast type 4, range 40): 1/2 marks, 4.3s later, 1 hit, 1 marked at once
// TODO: Icon78 -> DischordantCleansing1 (cast type 1, range 0): 2/2 marks, 5.1s later, 1 hit, 1 marked at once

class D112UltimaWarriorStates : StateMachineBuilder
{
    public D112UltimaWarriorStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<CitadelBuster>()
            .ActivateOnEnter<Aetheroplasm>()
            .ActivateOnEnter<CeruleumVent>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 285, NameID = 7055, Incomplete = true)]
public class D112UltimaWarrior(ModuleInit init) : BossModule(init, new(-340.2f, 248.0f), new ArenaBoundsCircle(17)); // TODO: arena from where players stood, not traced
