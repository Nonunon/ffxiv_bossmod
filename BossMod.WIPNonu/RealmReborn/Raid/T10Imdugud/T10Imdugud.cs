namespace BossMod.RealmReborn.Raid.T10Imdugud;

public enum OID : uint
{
    Boss = 0xCD5, // R5.040, x1
    Helper = 0xCD8, // R0.500, x13
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    Electrocharge = 2909, // Boss->self, 3.7s cast, single-target, visual (phase change)

    // TODO: the rest is from cactbot's timeline and the Action sheet, unseen in our logs
    CrackleHiss = 2901, // Boss->self, no cast, range 25 cone
    CriticalRip = 2902, // Boss->player, 3.0s cast, single-target
    WildCharge = 2907, // Boss->player, 3.0s cast, width 10 rect charge
    SpikeFlail = 2903, // Boss->self, 2.5s cast, range 25 60-degree cone (rear)
    ElectricBurst = 2910, // Boss->self, 3.0s cast, range 100, raidwide
    HeatLightning = 2911, // Boss->self, 4.0s cast, single-target, visual
    CyclonicChaos = 2913, // Boss->player, no cast, single-target, tether
}

class T10ImdugudStates : StateMachineBuilder
{
    public T10ImdugudStates(BossModule module) : base(module)
    {
        TrivialPhase();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 107, NameID = 3192, Incomplete = true)]
public class T10Imdugud(ModuleInit init) : BossModule(init, new(0, -300), new ArenaBoundsCircle(30)); // TODO: arena from the helpers' spot, size not measured
