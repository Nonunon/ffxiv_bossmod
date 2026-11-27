namespace BossMod.RealmReborn.Dungeon.D18CopperbellHard.D183Ouranos;

public enum OID : uint
{
    Boss = 0x952, // R3.420, x1
    AbyssWorm = 0x953, // R4.500, x2
    AbyssWorm1 = 0x954, // R0.500, x3
    HecatoncheirRocksplitter = 0xA7A, // R1.900, x4
    Actor1E9004 = 0x1E9004, // R2.000, x6, EventObj type
    CrystallizedRock = 0x1E90CE, // R0.500, x2, EventObj type
    CrystallizedRock1 = 0x1E90D1, // R0.500, x2, EventObj type
    CrystallizedRock2 = 0x1E90D2, // R0.500, x2, EventObj type
}

public enum AID : uint
{
    SmiteOfRage = 421, // HecatoncheirRocksplitter->self, no cast, single-target
    TrueThrust = 722, // HecatoncheirRocksplitter->player, no cast, single-target
    AutoAttack = 871, // HecatoncheirRocksplitter->player, no cast, single-target
    AutoAttack1 = 872, // Boss->player, no cast, single-target
    GrandSlam = 989, // Boss->self, no cast, range 6+R ?-degree cone
    MercurialStrike = 1686, // Boss->self, 3.0s cast, range 6+R circle
    PowerAttack = 1687, // Boss->location, 2.0s cast, range 8 circle
    ImpactRoar = 1688, // Boss->self, 4.0s cast, range 40 ???
    SandPillar = 1689, // AbyssWorm1->location, no cast, range 4 circle
    Earthbreak = 1835, // AbyssWorm->self, no cast, range 6+R circle
}

public enum IconID : uint
{
    Icon1 = 1, // player
}

class ImpactRoar(BossModule module) : Components.RaidwideCast(module, AID.ImpactRoar);
class MercurialStrike(BossModule module) : Components.StandardAOEs(module, AID.MercurialStrike, 9.42f);
class PowerAttack(BossModule module) : Components.StandardAOEs(module, AID.PowerAttack, 8);

// TODO: Icon1 (19 marks) not followed by a known action on the marked player

class HecatoncheirRocksplitterAdds(BossModule module) : Components.Adds(module, (uint)OID.HecatoncheirRocksplitter);

class D183OuranosStates : StateMachineBuilder
{
    public D183OuranosStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HecatoncheirRocksplitterAdds>()
            .ActivateOnEnter<ImpactRoar>()
            .ActivateOnEnter<MercurialStrike>()
            .ActivateOnEnter<PowerAttack>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 18, NameID = 2289, Incomplete = true)]
public class D183Ouranos(ModuleInit init) : BossModule(init, new(-99.8f, 13.9f), new ArenaBoundsCircle(27)); // TODO: arena from where players stood, not traced
