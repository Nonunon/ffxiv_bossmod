namespace BossMod.Heavensward.Dungeon.D08FractalContinuum.D081PhantomRay;

public enum OID : uint
{
    Boss = 0x1012, // R2.8
    Helper = 0xD25
}

public enum AID : uint
{
    AutoAttack = 871, // Boss->player, no cast, single-target

    Overclock = 3967, // Boss->self, no cast, single-target
    DoubleSeverVisual1 = 3963, // Boss->self, 2.5s cast, single-target
    DoubleSeverVisual2 = 3964, // Boss->self, 2.5s cast, single-target
    DoubleSever = 3965, // Helper->self, 3.0s cast, range 30+R 90-degree cone
    AtmosphericCompression = 3968, // Helper->location, 3.0s cast, range 5 circle
    AtmosphericDisplacement = 3966, // Boss->self, no cast, range 80+R circle
    RapidSever = 3962 // Boss->players, 3.0s cast, single-target, tankbuster
}

class DoubleSever(BossModule module) : Components.StandardAOEs(module, AID.DoubleSever, new AOEShapeCone(30.5f, 45f.Degrees()))
{
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Casters.Count == 0)
            return;
        base.AddAIHints(slot, actor, assignment, hints);
        // stay close to the origin
        var c = Casters[0];
        hints.AddForbiddenZone(ShapeDistance.InvertedCircle(c.CastInfo!.LocXZ, 3f), Module.CastFinishAt(c.CastInfo));
    }
}
class AtmosphericCompression(BossModule module) : Components.StandardAOEs(module, AID.AtmosphericCompression, 5f);
class RapidSever(BossModule module) : Components.SingleTargetCast(module, AID.RapidSever);

class D081PhantomRayStates : StateMachineBuilder
{
    public D081PhantomRayStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DoubleSever>()
            .ActivateOnEnter<AtmosphericCompression>()
            .ActivateOnEnter<RapidSever>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 35, NameID = 3428, Incomplete = true)]
public class D081PhantomRay(ModuleInit init) : BossModule(init, new(121.858f, 45.368f), new ArenaBoundsCircle(19.5f)); // TODO: first shape of BMR's BuildArena; its cut-outs and unions not ported
