namespace BossMod.Heavensward.Raid.A5NHummelfaust;

public enum OID : uint
{
    Boss = 0x150F, // R3.000, x1, spawns as the two Fausts die
}

public enum AID : uint
{
    AutoAttack = 871, // Boss->player, no cast, single-target
    Kaltstrahl = 5607, // Boss->self, no cast, range 6+R ?-degree cone, in pairs on the tank
    PanzerVor = 5611, // Boss->self, 5.0s cast, range 50 circle, damage falls off with distance
}

class PanzerVor(BossModule module) : Components.ProximityAOEs(module, AID.PanzerVor, 15f);

class A5NHummelfaustStates : StateMachineBuilder
{
    public A5NHummelfaustStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<PanzerVor>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 136, NameID = 4709, Incomplete = true)]
public class A5NHummelfaust(ModuleInit init) : BossModule(init, new(0f, -46f), new ArenaBoundsRect(12f, 18f));
