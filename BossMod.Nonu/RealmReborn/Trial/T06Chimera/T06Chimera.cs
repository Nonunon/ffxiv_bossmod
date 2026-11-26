namespace BossMod.RealmReborn.Trial.T06Chimera;

public enum OID : uint
{
    Boss = 0x6A3, // R3.700, x1
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    GelidCharge = 1284, // Boss->self, no cast, single-target
}

class T06ChimeraStates : StateMachineBuilder
{
    public T06ChimeraStates(BossModule module) : base(module)
    {
        TrivialPhase();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 74, NameID = 2162, Incomplete = true)]
public class T06Chimera(ModuleInit init) : BossModule(init, new(547.4f, -748.1f), new ArenaBoundsCircle(20)); // TODO: placeholder on his spawn point, no real log yet
