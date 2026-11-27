namespace BossMod.Shadowbringers.Foray.CriticalEngagement.CE23FiresOfWar;

public enum OID : uint
{
    Boss = 0x2E75, // R2.55, pyrobolus pater
    ImperialPyromancer1 = 0x2E72, // R0.5
    ImperialPyromancer2 = 0x2E73, // R0.5
    TowerVisual1 = 0x1EB040, // R0.5
    TowerVisual2 = 0x1EB041, // R0.5
    PyrobolusSoror = 0x2E76, // R0.9
    WanderingFlame = 0x2E78, // R1.5
    PyrobolusMater = 0x2E74, // R3.75
    PyrobolusFrater = 0x2E77, // R0.6
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    Fire = 21256, // ImperialPyromancer1->player, 2.5s cast, single-target
    MagickedMark = 21258, // ImperialPyromancer2->player, 2.5s cast, single-target
    ScaldingScolding = 21255, // Boss->self, no cast, range 8 120-degree cone
    Pyrokinesis = 21257, // ImperialPyromancer1->player, 4.5s cast, single-target

    Pyroplexy = 20659, // ImperialPyromancer1->location, 12.0s cast, range 4 circle, tower
    Pyroclysm = 20660, // Helper->location, no cast, range 40 circle, tower fail

    CantTouchThis = 20661, // PyrobolusSoror->self, no cast, range 6 circle, stack
    OutWithABang = 20662, // PyrobolusSoror->self, no cast, range 40 circle, stack fail

    ExplosiveCountdown1 = 20665, // Helper->self, 2.0s cast, range 11-18 donut
    ExplosiveCountdown2 = 20664, // Helper->self, 2.0s cast, range 5-12 donut
    ExplosiveCountdown3 = 20663, // Helper->self, 2.0s cast, range 6 circle

    CatchingFire = 20666, // WanderingFlame->self, 5.0s cast, range 40 circle, small raidwide
    TooHotToHandle = 20667, // PyrobolusFrater->self, 15.0s cast, range 10 circle
    HotTemper = 20668, // PyrobolusMater->self, 15.0s cast, range 30 circle, proximity AOE

    SlowDeflagration = 20669, // PyrobolusMater->self, 75.0s cast, range 40 circle, enrage
    RapidDeflagration = 20670 // PyrobolusMater->self, no cast, range 40 circle, enrage repeat
}

public enum SID : uint
{
    CantTouchThis = 2056 // none->PyrobolusSoror, extra=0xB9
}

class ScaldingScolding(BossModule module) : Components.Cleave(module, AID.ScaldingScolding, new AOEShapeCone(8f, 60f.Degrees()));

// TODO: CantTouchThis (BMR GenericStackSpread) not ported

// TODO: Pyroplexy (BMR CastTowersOpenWorld) not ported
class CatchingFire(BossModule module) : Components.RaidwideCast(module, AID.CatchingFire);

// TODO: TooHotToHandle (BMR GenericAOEs) not ported

class ExplosiveCountdown(BossModule module) : Components.ConcentricAOEs(module, _shapes)
{
    private static readonly AOEShape[] _shapes = [new AOEShapeDonut(11f, 18f), new AOEShapeDonut(5f, 12f), new AOEShapeCircle(6f)];

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.ExplosiveCountdown1)
            AddSequence(spell.LocXZ, Module.CastFinishAt(spell));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (Sequences.Count != 0)
        {
            var order = spell.Action.ID switch
            {
                (uint)AID.ExplosiveCountdown1 => 0,
                (uint)AID.ExplosiveCountdown2 => 1,
                (uint)AID.ExplosiveCountdown3 => 2,
                _ => -1
            };
            AdvanceSequence(order, spell.LocXZ, WorldState.FutureTime(4f));
        }
    }

    public override void OnActorDestroyed(Actor actor)
    {
        if (actor.OID == (uint)OID.WanderingFlame)
        {
            Sequences.Clear();
        }
    }
}

class HotTemper(BossModule module) : Components.StandardAOEs(module, AID.HotTemper, 24f);
class SlowDeflagration(BossModule module) : Components.CastHint(module, AID.SlowDeflagration, "Enrage!", true);

class CE23FiresOfWarStates : StateMachineBuilder
{
    public CE23FiresOfWarStates(CE23FiresOfWar module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<CatchingFire>()
            .ActivateOnEnter<ExplosiveCountdown>()
            .ActivateOnEnter<HotTemper>()
            .ActivateOnEnter<SlowDeflagration>()
            .ActivateOnEnter<ScaldingScolding>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
        ;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 735, NameID = 9, Incomplete = true)]
public class CE23FiresOfWar(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos ArenaCenter = new(83f, 563f);
    private static readonly ArenaBounds arena = new ArenaBoundsCircle(19.5f);
    public static readonly uint[] Trash = [(uint)OID.Boss, (uint)OID.ImperialPyromancer1, (uint)OID.ImperialPyromancer2, (uint)OID.PyrobolusFrater];
    private Actor? _bossMater;
    public Actor? BossMater() => _bossMater;

    protected override bool CheckPull() => base.CheckPull() && Raid.Player()!.Position.InCircle(Arena.Center, 20f);

    protected override void UpdateModule()
    {
        _bossMater ??= Enemies(OID.PyrobolusMater).FirstOrDefault();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(_bossMater, ArenaColor.Enemy);
        foreach (var oid in Trash)
            Arena.Actors(Enemies(oid), ArenaColor.Enemy);
    }
}
