namespace BossMod.Shadowbringers.Foray.CriticalEngagement.CE32RiseOfTheRobots;

public enum OID : uint
{
    Boss = 0x2E8C, // R4.200, x1
    MathTowers = 0x1EB036, // R0.5
    Deathwall = 0x1EB032, // R0.5
    DeathwallHelper = 0x2EE8, // R0.5
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    ElectricEntrapment = 20688, // DeathwallHelper->self, no cast, range 18-30 donut

    BootCampMode = 20671, // Boss->self, 5.0s cast, single-target

    BasicTrainingFFirst = 20672, // Boss->self, 8.0s cast, range 100 60-degree cone, front
    BasicTrainingBFirst = 20674, // Helper->self, 8.0s cast, range 100 60-degree cone, back
    BasicTrainingBRest = 20675, // Helper->self, no cast, range 100 60-degree cone, back
    BasicTrainingFRest = 20673, // Boss->self, no cast, range 100 60-degree cone, front
    AnnihilationMode = 20682, // Boss->self, 5.0s cast, single-target
    TrainAnnhilationModeBFirst = 20685, // Helper->self, 8.0s cast, range 100 60-degree cone, back
    TrainAnnhilationModeFFirst = 20683, // Boss->self, 8.0s cast, range 100 60-degree cone, front
    TrainAnnhilationModeBRest = 20686, // Helper->self, no cast, range 100 60-degree cone, back
    TrainAnnhilationModeFRest = 20684, // Boss->self, no cast, range 100 60-degree cone, front

    Order = 20676, // Boss->self, 5.0s cast, range 100 circle
    Indivisible = 20680, // Boss->self, 16.0s cast, range 100 circle
    DivideByThree = 20677, // Boss->self, 16.0s cast, range 100 circle
    DivideByFour = 20678, // Boss->self, 16.0s cast, range 100 circle
    DivideByFive = 20679, // Boss->self, 16.0s cast, range 100 circle
    Incinerate1 = 20687, // Boss->self, 5.0s cast, range 100 circle
    Incinerate2 = 20681, // Boss->self, 10.0s cast, range 100 circle, 2+3 happen at the same time
    Incinerate3 = 21030 // Helper->self, 10.0s cast, range 100 circle
}

public enum IconID : uint
{
    RotateCW = 235, // Boss->self
    RotateCCW = 236 // Boss->self
}

public enum SID : uint
{
    LeftFace = 1295, // none->player, extra=0x0
    ForwardMarch = 1293, // none->player, extra=0x0
    AboutFace = 1294, // none->player, extra=0x0
    RightFace = 1296, // none->player, extra=0x0
    ForcedMarch = 1257 // none->player, extra=0x1/0x4/0x2/0x8
}

class ArenaChange(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeDonut donut = new(25f, 30f);
    private AOEInstance[] _aoe = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.BootCampMode)
        {
            _aoe = [new(donut, Arena.Center, default, Module.CastFinishAt(spell, 4.3f))];
        }
    }

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.Deathwall)
        {
            Arena.Bounds = new ArenaBoundsCircle(25f); // default arena got no extra collision, just a donut aoe
            Arena.Center = Arena.Center;
            _aoe = [];
        }
    }
}

// TODO: Train (BMR GenericRotatingAOE) not ported

// TODO: OrderTowers (BMR GenericAOEs) not ported

// TODO: OrderForcedMarch (BMR StatusDrivenForcedMarch) not ported

class Incinerate1(BossModule module) : Components.RaidwideCast(module, AID.Incinerate1);
class Incinerate2(BossModule module) : Components.RaidwideCast(module, AID.Incinerate2);

class CE32RiseOfTheRobotsStates : StateMachineBuilder
{
    public CE32RiseOfTheRobotsStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Incinerate1>()
            .ActivateOnEnter<Incinerate2>()
            .ActivateOnEnter<ArenaChange>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 735, NameID = 14, Incomplete = true)]
public class CE32RiseOfTheRobots(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
