namespace BossMod.Heavensward.Raid.A6NSwindler;

public enum OID : uint
{
    Boss = 0x15CF, // R2.250, x1
    Vortexer = 0x15D0, // R2.250, x1
    Helper = 0x15D3, // R0.500, x49, Helper type
    Exit = 0x1E850B, // R0.500, x1, EventObj type
    Exit1 = 0x1E9941, // R2.000, x1, EventObj type
}

public enum AID : uint
{
    AutoAttack = 5914, // Boss->player, no cast, single-target
    MagickedMark = 5915, // Boss->player, no cast, single-target
    Height = 5916, // Boss->self, 5.0s cast, single-target
    HeightError = 5917, // Helper->player, no cast, single-target
    Enumeration = 5918, // Helper->self, no cast, range 5 ???
    BioArithmeticks = 5919, // Boss->self, 3.0s cast, range 80+R circle
}

public enum IconID : uint
{
    Icon37 = 37, // player
    Icon64 = 64, // player
    Icon66 = 66, // player
}

class BioArithmeticks(BossModule module) : Components.RaidwideCast(module, AID.BioArithmeticks);

// TODO: Icon37 -> HeightError (cast type 1, range 0): 1/24 marks, 5.1s later, 1 hit, 8 marked at once
// TODO: Icon64 -> Enumeration (cast type 6, range 5): 1/1 marks, 5.1s later, 1 hit, 1 marked at once
// TODO: Icon66 -> Enumeration (cast type 6, range 5): 1/1 marks, 5.1s later, 1 hit, 1 marked at once

class A6NSwindlerStates : StateMachineBuilder
{
    public A6NSwindlerStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BioArithmeticks>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 137, NameID = 4705, Incomplete = true)]
public class A6NSwindler(ModuleInit init) : BossModule(init, new(-0.9f, -248.9f), new ArenaBoundsCircle(17)); // TODO: arena from where players stood, not traced
