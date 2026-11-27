namespace BossMod.Shadowbringers.Foray.CriticalEngagement.CE34TrampledUnderHoof;

public enum OID : uint
{
    Boss = 0x2ECF, // R6.44
    DemonicEye1 = 0x2ED0, // R2.0
    DemonicEye2 = 0x2ED1, // R1.0
    FourthThLegionAquilifer = 0x2D8A, // R0.5
    EalesGolem = 0x2D89, // R2.2
    Deathwall = 0x1EB030, // R0.5
    DeathwallHelper = 0x2EE8, // R0.5
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttackBoss = 6497, // Boss->player, no cast, single-target
    AutoAttackGolem = 6499, // EalesGolem->player, no cast, single-target

    BullHorn = 20968, // Boss->player, 5.0s cast, single-target
    BestialRoar = 20969, // Boss->self, no cast, range 50 circle, tiny raidwide
    DeadlyToxin = 20958, // DeathwallHelper->self, no cast, range 20-25 donut
    ShiftingGaze1 = 20959, // Boss->DemonicEye1, 5.0s cast, single-target
    ShiftingGaze2 = 20960, // Boss->DemonicEye1, no cast, single-target
    FalseDemonEye = 20962, // DemonicEye1->self, 5.0s cast, range 50 circle
    DemonEye = 20961, // Boss->self, 7.0s cast, range 50 circle
    GlimmerInTheDark = 20963, // DemonicEye2->self, no cast, range 6 circle
    BalefulGlintVisual = 20965, // Boss->self, 5.0s cast, single-target
    BalefulGlint = 20966, // Helper->location, 5.0s cast, range 8 circle
    ArrestingGaze = 20964, // Boss->self, 3.0s cast, range 40 90-degree cone
    MagickedMark = 21252, // FourthThLegionAquilifer->player, 2.5s cast, single-target
    ShudderingImpact = 21253, // EalesGolem->self, 3.0s cast, range 40 circle
    AccursedLight = 20967 // Boss->players, 5.0s cast, range 8 circle, stack
}

class ArenaChange(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeDonut donut = new(20f, 25f);
    private AOEInstance[] _aoe = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.BullHorn)
        {
            _aoe = [new(donut, Arena.Center, default, Module.CastFinishAt(spell, 6f))];
        }
    }

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.Deathwall)
        {
            Arena.Bounds = new ArenaBoundsCircle(20f); // default arena got no extra collision, just a donut aoe
            Arena.Center = Arena.Center;
            _aoe = [];
        }
    }
}

class BullHorn(BossModule module) : Components.SingleTargetDelayableCast(module, AID.BullHorn);
class BalefulGlint(BossModule module) : Components.StandardAOEs(module, AID.BalefulGlint, 8f);
class ArrestingGaze(BossModule module) : Components.StandardAOEs(module, AID.ArrestingGaze, new AOEShapeCone(40f, 45f.Degrees()));

// TODO: GlimmerInTheDark (BMR GenericAOEs) not ported

// TODO: DemonEye (BMR GenericGaze) not ported

class AccursedLight(BossModule module) : Components.StackWithCastTargets(module, AID.AccursedLight, 8f, 8);

class CE34TrampledUnderHoofStates : StateMachineBuilder
{
    public CE34TrampledUnderHoofStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ArenaChange>()
            .ActivateOnEnter<BullHorn>()
            .ActivateOnEnter<AccursedLight>()
            .ActivateOnEnter<BalefulGlint>()
            .ActivateOnEnter<ArrestingGaze>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 735, NameID = 11, Incomplete = true)]
public class CE34TrampledUnderHoof(ModuleInit init) : BossModule(init, StartingArenaCenter, startingArena)
{
    private static readonly WPos StartingArenaCenter = new(-450f, 262f);
    private static readonly ArenaBounds startingArena = new ArenaBoundsCircle(24.5f);

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.EalesGolem), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.FourthThLegionAquilifer), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.Boss => 0,
                _ => 1
            };
        }
    }

    protected override bool CheckPull() => base.CheckPull() && Raid.Player()!.Position.InCircle(Arena.Center, 25f);
}
