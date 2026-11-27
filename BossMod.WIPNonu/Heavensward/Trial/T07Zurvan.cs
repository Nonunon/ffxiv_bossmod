namespace BossMod.Heavensward.Trial.T07Zurvan;

public enum OID : uint
{
    Boss = 0x1996, // R7.440, x1
    ZurvanP2 = 0x1997, // R5.270, x1
    Helper = 0x199D, // R0.500, x10, Helper type
}

public enum AID : uint
{
    AutoAttack = 872, // ZurvanP2->player, no cast, single-target
    FlareStar = 7710, // Boss->self, 3.0s cast, single-target
    FlareStar1 = 7711, // Helper->location, 3.6s cast, range 6 circle
    ThePurge = 7712, // Boss->self, no cast, range 100 circle
    MetalCutter = 7744, // Boss->self, no cast, range 30+R ?-degree cone
}

class FlareStar1(BossModule module) : Components.StandardAOEs(module, AID.FlareStar1, 6);

class T07ZurvanStates : StateMachineBuilder
{
    public T07ZurvanStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<FlareStar1>()
            .Raw.Update = () => module.Enemies(OID.ZurvanP2).Any(e => e.IsDeadOrDestroyed);
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 223, NameID = 5567, Incomplete = true)]
public class T07Zurvan(ModuleInit init) : BossModule(init, new(1.9f, 8.0f), new ArenaBoundsCircle(20)) // TODO: one unsynced solo burn spent next to him, so the spot is his and the radius a guess
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.ZurvanP2), ArenaColor.Enemy);
    }
}
