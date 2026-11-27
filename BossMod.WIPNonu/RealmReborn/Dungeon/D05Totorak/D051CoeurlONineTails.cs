namespace BossMod.RealmReborn.Dungeon.D05Totorak.D051CoeurlONineTails;

public enum OID : uint
{
    Boss = 0x10E, // R1.600, x2
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    AcidMist = 1014, // Boss->self, no cast, range 6+R circle
}

public enum SID : uint
{
    Poison = 2089, // Boss->player, extra=0x0
}

class D051CoeurlONineTailsStates : StateMachineBuilder
{
    public D051CoeurlONineTailsStates(BossModule module) : base(module)
    {
        // TODO: Acid Mist is an instant 7.6y circle every ~6.3s; decide whether ranged should be kept out of it
        TrivialPhase();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1, NameID = 442, Incomplete = true)]
public class D051CoeurlONineTails(ModuleInit init) : SimpleBossModule(init);
