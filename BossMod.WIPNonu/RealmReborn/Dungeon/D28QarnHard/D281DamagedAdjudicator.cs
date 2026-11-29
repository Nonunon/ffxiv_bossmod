namespace BossMod.RealmReborn.Dungeon.D28QarnHard.D281DamagedAdjudicator;

public enum OID : uint
{
    Boss = 0xCD4, // R1.350, x1
    HeadOfTheAdjudicator = 0xD16, // R1.350, Part type, x1 per phase
    ArmOfTheAdjudicator = 0xD17, // R1.350, Part type, x1 per phase
    TailOfTheAdjudicator = 0xD18, // R1.350, Part type, x1 per phase
    RuinsCrawler = 0xCFD, // R1.300, 3-4 after each break
    SandSphere = 0xCFC, // R1.000, dropped by Dust to Dust
    Whirlpool = 0x1E9679, // R0.500, EventObj type, sand whirlpool
}

public enum AID : uint
{
    AutoAttack = 870, // RuinsCrawler->player, no cast, single-target
    AutoAttack1 = 872, // Boss->player, no cast, single-target
    Sandblast = 2897, // Boss->self, no cast, range 8+R cone, at the tank
    DesertStorm = 2898, // Boss->self, 2.0s cast, range 40+R width 4 rect
    DustToDust = 2899, // Boss->player, no cast, single-target, ~2.5s after the icon; a Sand Sphere appears there
    Subduction = 3032, // SandSphere->self, no cast, range 8+R circle, every ~3.1s for ~30s
}

public enum SID : uint
{
    SixFulmsUnder = 567, // sinking in a whirlpool, stacks, KO at the bottom
}

public enum IconID : uint
{
    DustToDust = 22, // player
}

class DesertStorm(BossModule module) : Components.StandardAOEs(module, AID.DesertStorm, new AOEShapeRect(41.35f, 2));
class SandSphere(BossModule module) : Components.Voidzone(module, 9, (uint)OID.SandSphere);
// a whirlpool spawns under a player (one, then two at a time) and Six Fulms Under keeps stacking out to ~11y (gains at 10.8y, gone past 12y)
class Whirlpool(BossModule module) : Components.Voidzone(module, 11, (uint)OID.Whirlpool);
// the marked player gets a Sand Sphere where they stand: take it to the edge, away from the party
class DustToDust(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.DustToDust, AID.DustToDust, 9, 2.5f);
class RuinsCrawler(BossModule module) : Components.Adds(module, (uint)OID.RuinsCrawler, 1);

// One of the three parts holds the core (a red orb): killing it breaks the boss and brings Ruins Crawlers; three breaks, then the
// body alone. Killing another part does nothing much (the Arm gave the boss Damage Down). The core isn't on any status; the boss
// plays an animation as each phase starts, 0E65 the two times the Head had it and 0E66 the time the Tail did (2026-11-29 run).
// The Arm's is a guess: anything else is taken as the Arm.
class Core(BossModule module) : BossComponent(module)
{
    private uint _coreOID;

    public override void OnActorPlayActionTimelineEvent(Actor actor, ushort id)
    {
        if (actor == Module.PrimaryActor)
            _coreOID = id switch
            {
                0x0E65 => (uint)OID.HeadOfTheAdjudicator,
                0x0E66 => (uint)OID.TailOfTheAdjudicator,
                _ => (uint)OID.ArmOfTheAdjudicator
            };
    }

    public override void OnIsDeadChanged(Actor actor)
    {
        if (actor == Module.PrimaryActor && actor.IsDead)
            _coreOID = 0;
    }

    private Actor? CorePart => _coreOID == 0 ? null : Module.Enemies(_coreOID).FirstOrDefault(a => a.IsTargetable && !a.IsDead);

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (CorePart is { } core)
            hints.Add($"Core: attack the {core.Name}");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (CorePart is not { } core)
            return;
        foreach (var e in hints.PotentialTargets)
            if (e.Actor.OID is (uint)OID.Boss or (uint)OID.HeadOfTheAdjudicator or (uint)OID.ArmOfTheAdjudicator or (uint)OID.TailOfTheAdjudicator)
                e.Priority = e.Actor == core ? 1 : AIHints.Enemy.PriorityPointless;
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (CorePart is { } core)
            Arena.AddCircle(core.Position, 1.5f, ArenaColor.Danger);
    }
}

class D281DamagedAdjudicatorStates : StateMachineBuilder
{
    public D281DamagedAdjudicatorStates(BossModule module) : base(module)
    {
        // the boss reads as dead between phases (and from its spawn); it only goes away after the last one
        TrivialPhase()
            .ActivateOnEnter<Core>()
            .ActivateOnEnter<RuinsCrawler>()
            .ActivateOnEnter<DesertStorm>()
            .ActivateOnEnter<SandSphere>()
            .ActivateOnEnter<Whirlpool>()
            .ActivateOnEnter<DustToDust>()
            .Raw.Update = () => module.PrimaryActor.IsDestroyed;
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 26, NameID = 3065, Incomplete = true)]
public class D281DamagedAdjudicator(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the round room, closed at the northeast and east corridors
    private static readonly WPos ArenaCenter = new(-44.8f, -0.6f);
    private static readonly ArenaBoundsCustom ArenaShape = new(23, new([new RelPolygonWithHoles([new(19.48f, 4.13f), new(17.75f, 9.57f), new(15.43f, 12.94f), new(11.32f, 16.53f), new(4.93f, 19.34f), new(-0.98f, 19.85f), new(-6.11f, 18.83f), new(-9.95f, 17.03f), new(-12.52f, 15.23f), new(-15.1f, 12.66f), new(-18.43f, 6.77f), new(-19.45f, 0.63f), new(-19.19f, -4.01f), new(-16.63f, -10.41f), new(-12.79f, -15.02f), new(-9.44f, -17.34f), new(-5.09f, -19.13f), new(-0.48f, -19.9f), new(3.65f, -19.64f), new(6.39f, -18.65f), new(7.73f, -18.65f), new(10f, -19.33f), new(15.8f, -12.08f), new(17.23f, -10.42f), new(18.7f, -6.99f)])]));

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.HeadOfTheAdjudicator), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.ArmOfTheAdjudicator), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.TailOfTheAdjudicator), ArenaColor.Enemy);
    }
}
