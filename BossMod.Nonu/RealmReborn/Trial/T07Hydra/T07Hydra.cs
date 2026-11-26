namespace BossMod.RealmReborn.Trial.T07Hydra;

public enum OID : uint
{
    Boss = 0x6A1, // R4.000, x1
    Wyvern = 0x6A2, // R2.880, x1
    Actor1E8D9C = 0x1E8D9C, // R0.500, x1, EventObj type
}

public enum AID : uint
{
    WhiteBreath = 683, // Boss->self, 2.5s cast, range 10+R 120-degree cone
    BallOfIce = 687, // Boss->location, 3.0s cast, range 6 circle
    AutoAttack = 870, // Wyvern->player, no cast, single-target
    FearItself = 1280, // Boss->self, 6.0s cast, range 54+R circle
    SpikedTail = 1309, // Wyvern->player, no cast, single-target
}

class WhiteBreath(BossModule module) : Components.StandardAOEs(module, AID.WhiteBreath, new AOEShapeCone(14, 60.Degrees()));
class BallOfIce(BossModule module) : Components.StandardAOEs(module, AID.BallOfIce, 6);
class FearItself(BossModule module) : Components.RaidwideCast(module, AID.FearItself);

class T07HydraStates : StateMachineBuilder
{
    public T07HydraStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<WhiteBreath>()
            .ActivateOnEnter<BallOfIce>()
            .ActivateOnEnter<FearItself>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 75, NameID = 2161, Incomplete = true)]
public class T07Hydra(ModuleInit init) : BossModule(init, new(-255.2f, 21.4f), new ArenaBoundsCircle(20)); // TODO: arena from a 15s burn; the floor runs past 30y
