namespace BossMod.RealmReborn.Dungeon.D23HullbreakerIsle.D231Sasquatch;

public enum OID : uint
{
    Boss = 0xB98, // R3.000, x1
    SmallfootSifaka = 0xB99, // R0.840, x2
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    AutoAttack1 = 872, // SmallfootSifaka->player, no cast, single-target
    RipeBanana = 2204, // Boss->self, no cast, single-target
    Browbeat = 2205, // Boss->player, no cast, single-target
    ChestThump = 2207, // Boss->self, no cast, range 50+R circle
}

public enum IconID : uint
{
    Icon1 = 1, // player
}

// TODO: Icon1 (1 marks) not followed by a known action on the marked player

class SmallfootSifakaAdds(BossModule module) : Components.Adds(module, (uint)OID.SmallfootSifaka);

class D231SasquatchStates : StateMachineBuilder
{
    public D231SasquatchStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<SmallfootSifakaAdds>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 23, NameID = 2901, Incomplete = true)]
public class D231Sasquatch(ModuleInit init) : BossModule(init, new(210.4f, -9.3f), new ArenaBoundsCircle(18)); // TODO: arena from where players stood, not traced
