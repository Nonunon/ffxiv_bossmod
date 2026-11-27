namespace BossMod.RealmReborn.Dungeon.D23HullbreakerIsle.D232Sjoorm;

public enum OID : uint
{
    Boss = 0xBB2, // R3.000, x1
    Geyser = 0x1B2, // R0.500, x13
    Nykk = 0xBB3, // R1.000, x8
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    Upwell = 2228, // Boss->self, 2.0s cast, range 40+R width 4 rect
    Spittle = 2229, // Boss->self, no cast, single-target
    SpittleSplatter = 2230, // Geyser->location, 3.0s cast, range 8 circle
    Riptide = 2231, // Nykk->player, no cast, single-target
    WateryGrave = 2232, // Nykk->player, no cast, single-target
    WateryGrave1 = 2233, // Nykk->self, no cast, range 50+R circle
    Waterwhirl = 2234, // Geyser->location, no cast, range 4 circle
    SurfaceBreach = 2235, // Boss->self, no cast, range 8+R circle
    Whirlpool = 2236, // Geyser->self, no cast, range 65 ???
}

class Upwell(BossModule module) : Components.StandardAOEs(module, AID.Upwell, new AOEShapeRect(43, 2));
class SpittleSplatter(BossModule module) : Components.StandardAOEs(module, AID.SpittleSplatter, 8);

class D232SjoormStates : StateMachineBuilder
{
    public D232SjoormStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Upwell>()
            .ActivateOnEnter<SpittleSplatter>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 23, NameID = 2903, Incomplete = true)]
public class D232Sjoorm(ModuleInit init) : BossModule(init, new(-77.9f, -123.2f), new ArenaBoundsCircle(20)); // TODO: arena from where players stood, not traced
