namespace BossMod.RealmReborn.Dungeon.D22BrayfloxHard.D223GobmachineG6;

public enum OID : uint
{
    Boss = 0xAEC, // R4.000, x1
    Helper = 0x1B2, // R0.500, x4, Hit and Run
    IlluminatiSniper = 0xAED, // R0.700, add each intermission, tethers a player
    IlluminatiSoldier = 0xAB4, // R0.700, add each intermission
    Bomb = 0xAEE, // R0.400, 18 per Carpet Bomb, burst ~14.8s after landing
    GiantBomb = 0xAEF, // R1.600, x1, after the third intermission, Big Burst 19.9s after landing
}

public enum AID : uint
{
    Attack = 1930, // Boss->self, no cast, range 6+R width 5 rect, its auto-attack, hits whoever is in front
    FlameThrower = 1931, // Boss->self, no cast, range 8+R 120-degree cone
    Scramble = 1928, // Boss->self, no cast, single-target, starts an intermission (untargetable, circles the room)
    HitAndRun = 1942, // Helper->player, no cast, single-target, the boss running into players
    CarpetBomb = 1933, // Boss->self, no cast, single-target, throws the bombs
    GiantBomb = 1934, // Boss->self, no cast, single-target, throws the Giant Bomb
    Burst = 1935, // Bomb->self, 1.0s cast, range 12 circle
    SniperShot = 2190, // IlluminatiSniper->player, no cast, single-target
    SoldierAttack = 1920, // IlluminatiSoldier->player, no cast, single-target
    BigBurst = 1936, // GiantBomb->self, no cast, range 50 circle, if it isn't killed in time
    Bombardment = 1932, // Boss->location, 2.5s cast, range 5 circle, 6.4s after each Flame Thrower
}

// its auto-attack is a 10y line in front of it every ~3s (four players hit by one in the 2026-11-29 WAR run): always drawn
class Frontal(BossModule module) : Components.Cleave(module, AID.Attack, new AOEShapeRect(10, 2.5f));
class Bombardment(BossModule module) : Components.StandardAOEs(module, AID.Bombardment, 5);

// Flame Thrower (no cast, 12y 120-degree cone at its target) came 11.1s after it became targetable and then every 15.4s in all
// three phases of the 2026-11-29 MCH run (12s after the pull in the WAR run): drawn from 3s before it's due. A Scramble at an
// HP threshold cancels it: the 2026-11-30 PLD party run never saw one, the phases ended 5.7-10.7s after it became targetable.
// It goes at his target, so the target takes it where they stand (dodging only turns him onto the party); the rest keep out.
class FlameThrower(BossModule module) : Components.GenericAOEs(module, AID.FlameThrower)
{
    private static readonly AOEShapeCone _shape = new(12, 60.Degrees());
    private DateTime _next;
    private bool _pulled;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        var boss = Module.PrimaryActor;
        if (_next == default || !boss.IsTargetable || _next > WorldState.FutureTime(3) || _next < WorldState.FutureTime(-1))
            yield break;
        var target = WorldState.Actors.Find(boss.TargetID);
        var dir = target != null && target != boss ? Angle.FromDirection(target.Position - boss.Position) : boss.Rotation;
        yield return new(_shape, boss.Position, dir, _next, Risky: target != actor);
    }

    public override void OnTargetable(Actor actor)
    {
        if (actor == Module.PrimaryActor)
            _next = actor.IsTargetable ? WorldState.FutureTime(11.1f) : default;
    }

    public override void Update()
    {
        if (!_pulled && Module.PrimaryActor.IsTargetable && Module.PrimaryActor.InCombat)
        {
            _pulled = true;
            _next = WorldState.FutureTime(11.1f);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _next = WorldState.FutureTime(15.4f);
        }
        else if (caster == Module.PrimaryActor && (AID)spell.Action.ID == AID.Scramble)
        {
            _next = default;
        }
    }
}

// bombs land 4.5s after Carpet Bomb and burst ~14.8s after landing (12y). A hit knocks one away from the hitter and its blast
// goes with it, so they're drawn where they are. The usual play (Nonu) is to push them out to the edge, not kill them (a killed
// one doesn't burst, 21 of 36 in the 14:07 run, but that's slow at level): an AoE from the middle clears most. The AI stays in
// the middle and hits only bombs still near it; ones already out at the edge are left alone.
class Bombs(BossModule module) : Components.GenericAOEs(module, AID.Burst)
{
    private static readonly AOEShapeCircle _shape = new(12);
    private readonly List<(Actor bomb, DateTime activation)> _bombs = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var (b, at) in _bombs)
            if (!b.IsDead && !b.IsDestroyed)
                yield return new(_shape, b.Position, default, at);
    }

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.Bomb)
            _bombs.Add((actor, WorldState.FutureTime(14.8f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _bombs.RemoveAll(b => b.bomb == caster);
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_bombs.Any(b => !b.bomb.IsDead && !b.bomb.IsDestroyed))
            hints.Add("Bombs: from the middle, hit them out to the edge (an AoE moves several)");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        foreach (var e in hints.PotentialTargets.Where(e => e.Actor.OID == (uint)OID.Bomb))
            e.Priority = (e.Actor.Position - Arena.Center).LengthSq() < 13 * 13 ? 2 : AIHints.Enemy.PriorityPointless;
    }
}

class Sniper(BossModule module) : Snipers(module, (uint)OID.IlluminatiSniper);
class Soldier(BossModule module) : Components.Adds(module, (uint)OID.IlluminatiSoldier, 1);

// left alone it blows up 19.9s after landing (Big Burst, 10.5k to everyone in the 2026-11-29 MCH run)
class GiantBomb(BossModule module) : Components.Adds(module, (uint)OID.GiantBomb, 3)
{
    private DateTime _burst;

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == ObjectID)
            _burst = WorldState.FutureTime(19.9f);
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (ActiveActors.Any())
            hints.Add($"Kill the Giant Bomb! It blows up in {Math.Max(0, (_burst - WorldState.CurrentTime).TotalSeconds):f0}s");
    }
}

// While untargetable it runs around a ring 14.3-16y from the middle (R4, every Hit and Run victim stood 16-19.6y out): the
// ring is drawn and players stay in the middle. After the Giant Bomb it also dashes straight through the middle three times: it
// stops at the edge, plays 0C0E and sets off 3.2s later (2026-11-29 MCH runs, all six dashes), then runs the ring again. While a
// dash is coming only its 34x9 line is drawn, so the middle off the line is the place to be.
class Intermission(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeDonut _ring = new(10, 40);
    private static readonly AOEShapeRect _dash = new(34, 4.5f);
    private bool _giantBomb;
    private (WPos from, Angle dir, DateTime at)? _nextDash;

    private bool Charging => !Module.PrimaryActor.IsTargetable && !Module.PrimaryActor.IsDead && Module.PrimaryActor.InCombat;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (!Charging)
            yield break;
        if (_nextDash is var (from, dir, at))
            yield return new(_dash, from, dir, at);
        else
            yield return new(_ring, Arena.Center);
    }

    public override void OnActorPlayActionTimelineEvent(Actor actor, ushort id)
    {
        if (actor == Module.PrimaryActor && id == 0x0C0E && _giantBomb)
            _nextDash = (actor.Position, Angle.FromDirection(Arena.Center - actor.Position), WorldState.FutureTime(3.2f));
    }

    public override void Update()
    {
        // the dash takes ~1.5s to cross
        if (_nextDash is var (_, _, at) && at.AddSeconds(1.5f) < WorldState.CurrentTime)
            _nextDash = null;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.GiantBomb)
            _giantBomb = true;
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Charging)
            hints.Add(_nextDash != null ? "Gobmachine dashes through the middle: get off its line" : "Gobmachine is charging around the edge: stay in the middle");
    }
}

class D223GobmachineG6States : StateMachineBuilder
{
    public D223GobmachineG6States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Frontal>()
            .ActivateOnEnter<FlameThrower>()
            .ActivateOnEnter<Bombardment>()
            .ActivateOnEnter<Bombs>()
            .ActivateOnEnter<Sniper>()
            .ActivateOnEnter<Soldier>()
            .ActivateOnEnter<GiantBomb>()
            .ActivateOnEnter<Intermission>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 20, NameID = 2547, Incomplete = true)]
public class D223GobmachineG6(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the round room, closed at the west corridor
    // outline hand-edited in Arena Workbench (2026-11-29), 25 points
    private static readonly WPos ArenaCenter = new(-28.2f, -238f);
    private static readonly ArenaBoundsCustom ArenaShape = new(22, new([new RelPolygonWithHoles([new(-19.73f, -3.36f), new(-18.77f, -7.44f), new(-16.72f, -10.77f), new(-13.39f, -15.64f), new(-7.73f, -18.47f), new(-4.12f, -19.5f), new(-1.61f, -19.5f), new(4.98f, -18.43f), new(10.16f, -16.96f), new(12.78f, -15.13f), new(15.88f, -12.02f), new(18.94f, -3.36f), new(19.71f, 3.57f), new(18.62f, 6.3f), new(16.34f, 8.31f), new(13.06f, 12.85f), new(8.2f, 16.69f), new(5.29f, 17.75f), new(3.97f, 17.75f), new(3.51f, 18.43f), new(-0.55f, 19.52f), new(-9.53f, 17.21f), new(-12.44f, 14.83f), new(-13.96f, 12.02f), new(-18.76f, 7f)])]));
}
