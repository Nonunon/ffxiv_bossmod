namespace BossMod.RealmReborn.Dungeon.D18CopperbellHard.D183Ouranos;

public enum OID : uint
{
    Boss = 0x952, // R3.420, x1
    AbyssWorm = 0x953, // R4.500, x2
    AbyssWorm1 = 0x954, // R0.500, x3
    HecatoncheirRocksplitter = 0xA7A, // R1.900, x4
    Actor1E9004 = 0x1E9004, // R2.000, x6, EventObj type
    CrystallizedRock = 0x1E90CE, // R0.500, x2, EventObj type, round the room's edge, five at once (CE-D2)
    CrystallizedRock3 = 0x1E90CF, // R0.500, EventObj type
    CrystallizedRock4 = 0x1E90D0, // R0.500, EventObj type
    CrystallizedRock1 = 0x1E90D1, // R0.500, x2, EventObj type
    CrystallizedRock2 = 0x1E90D2, // R0.500, x2, EventObj type
}

public enum SID : uint
{
    Carrying = 404, // player, extra 3 while carrying a Crystallized Rock
}

public enum AID : uint
{
    SmiteOfRage = 421, // HecatoncheirRocksplitter->self, no cast, single-target
    TrueThrust = 722, // HecatoncheirRocksplitter->player, no cast, single-target
    AutoAttack = 871, // HecatoncheirRocksplitter->player, no cast, single-target
    AutoAttack1 = 872, // Boss->player, no cast, single-target
    GrandSlam = 989, // Boss->self, no cast, range 6+R ?-degree cone
    MercurialStrike = 1686, // Boss->self, 3.0s cast, range 6+R circle
    PowerAttack = 1687, // Boss->location, 2.0s cast, range 8 circle
    ImpactRoar = 1688, // Boss->self, 4.0s cast, range 40 ???
    SandPillar = 1689, // AbyssWorm1->location, no cast, range 4 circle
    Earthbreak = 1835, // AbyssWorm->self, no cast, range 6+R circle
    BottomlessDesert = 1838, // AbyssWorm1->self, no cast, pulls everyone in, heavy raidwide
}

public enum IconID : uint
{
    CrystallizedRock = 1, // player, carrying a Crystallized Rock
}

class ImpactRoar(BossModule module) : Components.RaidwideCast(module, AID.ImpactRoar);
class MercurialStrike(BossModule module) : Components.StandardAOEs(module, AID.MercurialStrike, 9.42f);
class PowerAttack(BossModule module) : Components.StandardAOEs(module, AID.PowerAttack, 8);

// The abyss worm burrows round the room, dropping 4y Sand Pillars about every 0.6s, 2.2-4.3y apart (two helpers take turns along
// one trail), turning ~15 degrees a step. Its path is scripted: the first trail was the same 86 pillars within 0.32y in the
// synced 11-27 MNK and 11-30 PLD runs (the unsynced MCH run matched for 79), and after Bottomless Desert it starts over from the
// first pillar (within 0.9y in both). So the next three pillars come from that path, and a line shows where it goes after; off
// the path (past its end, or a run that strays) the next three follow the last step turned 15 degrees each time.
class SandPillar(BossModule module) : Components.GenericAOEs(module, AID.SandPillar)
{
    private static readonly AOEShapeCircle _shape = new(4);
    public static readonly WPos[] Path = [new(-100.7f, 11.0f), new(-100.7f, 14.5f), new(-100.8f, 18.2f), new(-100.0f, 20.2f), new(-96.4f, 19.1f), new(-92.5f, 18.0f), new(-90.5f, 16.0f), new(-88.8f, 13.0f), new(-87.0f, 9.8f), new(-85.4f, 6.9f), new(-86.2f, 3.6f), new(-87.1f, 0.2f), new(-88.0f, -3.2f), new(-90.9f, -4.9f), new(-93.8f, -6.5f), new(-96.7f, -8.0f), new(-99.7f, -9.6f), new(-102.5f, -8.6f), new(-106.1f, -7.4f), new(-109.5f, -6.2f), new(-112.0f, -4.5f), new(-113.5f, -1.2f), new(-115.0f, 2.0f), new(-116.5f, 5.2f), new(-115.3f, 8.3f), new(-113.8f, 11.6f), new(-112.5f, 14.9f), new(-110.5f, 17.0f), new(-107.1f, 18.5f), new(-103.9f, 19.9f), new(-100.9f, 20.7f), new(-97.6f, 19.7f), new(-93.9f, 18.4f), new(-91.2f, 17.4f), new(-89.4f, 14.2f), new(-87.7f, 11.1f), new(-85.9f, 7.9f), new(-85.9f, 5.1f), new(-86.8f, 1.4f), new(-87.7f, -1.9f), new(-89.5f, -4.2f), new(-92.7f, -5.8f), new(-95.5f, -7.4f), new(-98.6f, -9.0f), new(-101.0f, -9.2f), new(-104.8f, -7.8f), new(-108.1f, -6.7f), new(-111.5f, -5.4f), new(-112.8f, -2.5f), new(-114.4f, 0.9f), new(-115.9f, 4.0f), new(-115.8f, 7.1f), new(-114.4f, 10.3f), new(-113.0f, 13.6f), new(-111.7f, 16.4f), new(-108.4f, 17.9f), new(-105.1f, 19.4f), new(-102.0f, 20.9f), new(-98.9f, 20.1f), new(-95.6f, 19.0f), new(-92.0f, 17.9f), new(-90.2f, 15.6f), new(-88.5f, 12.4f), new(-86.7f, 9.3f), new(-85.5f, 6.5f), new(-86.4f, 3.0f), new(-87.3f, -0.5f), new(-88.3f, -3.6f), new(-91.5f, -5.2f), new(-94.6f, -6.8f), new(-97.4f, -8.3f), new(-99.8f, -9.6f), new(-103.3f, -8.3f), new(-106.8f, -7.1f), new(-110.2f, -6.0f), new(-112.3f, -3.8f), new(-113.8f, -0.5f), new(-115.3f, 2.8f), new(-116.3f, 5.7f), new(-114.9f, 9.0f), new(-113.5f, 12.3f), new(-112.2f, 15.7f), new(-109.7f, 17.4f), new(-107.6f, 15.7f), new(-105.3f, 12.9f), new(-103.2f, 10.0f)];
    private const float Step = 0.6f;
    private WPos _last;
    private DateTime _prevAt, _lastAt, _resurface;
    private int _index = -1; // index on Path of the last pillar, or -1 when off the path
    private readonly List<WPos> _trail = []; // this trail's last few pillars

    // off the path: the last step carried on, turning at the trail's own average over its last six steps (the worm runs a few
    // pillars straight then turns 30-47 degrees, ~14 a step on average; ~15 before a trail has a history)
    private IEnumerable<WPos> Guess(int count)
    {
        if (_trail.Count < 2)
            yield break;
        var step = _trail[^1] - _trail[^2];
        if (step.LengthSq() > 36)
            yield break; // a jump, not a step along the trail
        var turns = new List<float>();
        for (var i = Math.Max(2, _trail.Count - 6); i < _trail.Count; ++i)
            turns.Add(Angle.FromDirection(_trail[i] - _trail[i - 1]).Rad - Angle.FromDirection(_trail[i - 1] - _trail[i - 2]).Rad);
        var turn = turns.Count >= 2 ? Math.Clamp(turns.Average(t => new Angle(t).Normalized().Rad), -0.6f, 0.6f).Radians() : 15.Degrees();
        var p = _trail[^1];
        for (var k = 0; k < count; ++k)
        {
            step = step.Rotate(turn);
            p += step;
            yield return p;
        }
    }

    public WPos? LastPillar => Running ? _last : null;

    private bool Running => _lastAt != default && (WorldState.CurrentTime - _lastAt).TotalSeconds < 1.5;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_resurface != default)
        {
            for (var k = 0; k < 3; ++k)
                yield return new(_shape, Path[k], default, _resurface.AddSeconds(Step * k));
            yield break;
        }
        if (!Running)
            yield break;
        if (_index >= 0)
        {
            for (var k = 1; k <= 3 && _index + k < Path.Length; ++k)
                yield return new(_shape, Path[_index + k], default, _lastAt.AddSeconds(Step * k));
            if (_index + 3 < Path.Length)
                yield break;
        }
        var n = 0;
        foreach (var p in Guess(3))
            yield return new(_shape, p, default, _lastAt.AddSeconds(Step * ++n));
    }

    // the path ahead, past the three drawn pillars, as a line to read the loop from
    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (_resurface == default && !Running)
            return;
        var from = _resurface != default ? 0 : _index >= 0 ? _index + 3 : -1;
        if (from >= 0 && from < Path.Length - 1)
        {
            for (var i = from; i < Math.Min(from + 12, Path.Length - 1); ++i)
                Arena.AddLine(Path[i], Path[i + 1], ArenaColor.Danger);
            return;
        }
        // off the path, the guess further on
        var guess = Guess(15).ToList();
        for (var i = 3; i < guess.Count - 1; ++i)
            Arena.AddLine(guess[i], guess[i + 1], ArenaColor.Danger);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _resurface = default;
            _prevAt = _lastAt;
            (_last, _lastAt) = (spell.TargetXZ, WorldState.CurrentTime);
            var newTrail = _prevAt == default || (_lastAt - _prevAt).TotalSeconds > 1.5;
            if (newTrail)
                _trail.Clear();
            _trail.Add(_last);
            if (_trail.Count > 8)
                _trail.RemoveAt(0);
            // follow the path only from its very start: a trail that begins elsewhere (after a rock was fed, the worm sets off from
            // where it ate, e.g. by pillar 29 in the 2026-11-30 party run) goes its own way
            var next = _index + 1;
            if (_index >= 0 && next < Path.Length && Path[next].InCircle(_last, 1.5f))
                _index = next;
            else
                _index = newTrail && Path[0].InCircle(_last, 1.5f) ? 0 : -1;
        }
        else if (spell.Action.ID == (uint)AID.BottomlessDesert)
        {
            _resurface = WorldState.FutureTime(3.2f);
            _index = -1;
        }
    }
}

// "The abyss worm is searching for fodder." (log message 2217): someone must put a Crystallized Rock (picked up at the room's
// edge, Icon1 while carried) in the sand, or the worm casts Bottomless Desert 22.1s later (seen once, hit all four).
class BottomlessDesert(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        var at = ((D183Ouranos)Module).FodderSearch;
        var left = (at.AddSeconds(22.1f) - WorldState.CurrentTime).TotalSeconds;
        if (at != default && left > -1)
            hints.Add($"Put a Crystallized Rock in the sand! Bottomless Desert in {Math.Max(0, left):f0}s");
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.BottomlessDesert)
            ((D183Ouranos)Module).FodderSearch = default;
    }
}

// Feeding it (2026-11-28 MCH run): a rock picked up at the edge (Carrying 404, extra 3) and put down on the worm's sand at
// (-110.8,4.5) was gone 0.7s later and the worm's next trail started 2y from it, with no Bottomless Desert; in the 2026-11-30
// solo run rocks put down on the sand were taken 1.1s and 5.2s later. While the worm is searching, the closest non-healer picks
// up the nearest rock still at the room's edge and carries it to the nearest point of the worm's path 10y clear of its newest
// pillar (fixed when the carry starts, drawn green), then uses Set Down (General 18) there. A rock someone put down is never
// picked up again: it's on the sand, or the worm is coming for it.
class Fodder(BossModule module) : BossComponent(module)
{
    private static readonly uint[] _rocks = [(uint)OID.CrystallizedRock, (uint)OID.CrystallizedRock1, (uint)OID.CrystallizedRock2, (uint)OID.CrystallizedRock3, (uint)OID.CrystallizedRock4];
    private readonly List<Actor> _placed = [];
    private DateTime _lastDrop;
    private WPos? _spot;

    // searching since the log message, and nobody has put a rock down for it since
    private bool Searching => ((D183Ouranos)Module).FodderSearch is var at && at != default && at.AddSeconds(22.1f) > WorldState.CurrentTime && _fedAt < at;
    private DateTime _fedAt;
    private IEnumerable<Actor> Rocks => WorldState.Actors.Where(a => _rocks.Contains(a.OID) && a.IsTargetable && !_placed.Contains(a));

    // the nearest point of the worm's path that's 10y clear of its newest pillar
    private WPos FeedSpot(Actor actor)
    {
        var last = Module.FindComponent<SandPillar>()?.LastPillar;
        return SandPillar.Path.Where(p => last == null || !p.InCircle(last.Value, 10)).MinBy(p => (p - actor.Position).LengthSq());
    }

    private bool Runner(Actor actor, WPos at)
        => actor.Role != Role.Healer && Raid.WithoutSlot().Where(p => p.Role != Role.Healer).MinBy(p => (p.Position - at).LengthSq()) == actor;

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.Carrying && actor.Type == ActorType.Player)
            _spot = FeedSpot(actor);
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.Carrying && actor.Type == ActorType.Player)
        {
            _lastDrop = WorldState.CurrentTime;
            _spot = null;
        }
    }

    public override void OnActorCreated(Actor actor)
    {
        if (_rocks.Contains(actor.OID) && (WorldState.CurrentTime - _lastDrop).TotalSeconds < 1)
        {
            _placed.Add(actor);
            _fedAt = WorldState.CurrentTime;
        }
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (actor.FindStatus(SID.Carrying) != null)
        {
            var spot = _spot ??= FeedSpot(actor);
            hints.GoalZones.Add(AIHints.GoalProximity(spot, 2, 10));
            if (actor.Position.InCircle(spot, 2.5f))
                SetDown.Push(hints, actor);
            return;
        }
        if (!Searching || Raid.WithoutSlot().Any(p => p.FindStatus(SID.Carrying) != null))
            return;
        if (Rocks.MinBy(r => (r.Position - actor.Position).LengthSq()) is { } rock && Runner(actor, rock.Position))
            hints.InteractWithTarget = rock;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.FindStatus(SID.Carrying) != null && _spot is { } spot)
            hints.Add(actor.Position.InCircle(spot, 2.5f) ? "Set Down the rock now!" : "Carry the rock to the green circle on the worm's sand", false);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (pc.FindStatus(SID.Carrying) != null && _spot is { } spot)
            Arena.AddCircle(spot, 2, ArenaColor.Safe);
        // the rocks round the edge: dim the whole fight, lit up while the worm wants one (Nonu, for radar readers)
        foreach (var r in Rocks)
            Arena.Actor(r, Searching ? ArenaColor.Safe : ArenaColor.Object, true);
    }
}

// A rock put down on the sand is eaten 3.6-5.6s later and the worm surfaces right there 0.7-0.8s after with Earthbreak (6+R4.5
// circle), which hit Nonu at 3.4y and 3.8y while waiting by the rock (2026-11-30 second solo run). So the spot is kept clear
// from the moment the rock goes down until the worm comes up (or 9s).
class WormSurfacing(BossModule module) : Components.GenericAOEs(module, AID.Earthbreak)
{
    private static readonly AOEShapeCircle _shape = new(11);
    private static readonly uint[] _rocks = [(uint)OID.CrystallizedRock, (uint)OID.CrystallizedRock1, (uint)OID.CrystallizedRock2, (uint)OID.CrystallizedRock3, (uint)OID.CrystallizedRock4];
    private readonly List<(WPos Spot, DateTime Placed)> _spots = [];
    private DateTime _lastDrop;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _spots.Select(s => new AOEInstance(_shape, s.Spot, default, s.Placed.AddSeconds(5)));

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.Carrying && actor.Type == ActorType.Player)
            _lastDrop = WorldState.CurrentTime;
    }

    public override void OnActorCreated(Actor actor)
    {
        if (_rocks.Contains(actor.OID) && (WorldState.CurrentTime - _lastDrop).TotalSeconds < 1)
            _spots.Add((actor.Position, WorldState.CurrentTime));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _spots.RemoveAll(s => s.Spot.InCircle(caster.Position, 4));
        }
    }

    public override void Update() => _spots.RemoveAll(s => s.Placed.AddSeconds(9) < WorldState.CurrentTime);
}

// Nonu: the Rocksplitters before Ouranos
class HecatoncheirRocksplitterAdds(BossModule module) : Components.Adds(module, (uint)OID.HecatoncheirRocksplitter, 1);

class D183OuranosStates : StateMachineBuilder
{
    public D183OuranosStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HecatoncheirRocksplitterAdds>()
            .ActivateOnEnter<ImpactRoar>()
            .ActivateOnEnter<MercurialStrike>()
            .ActivateOnEnter<PowerAttack>()
            .ActivateOnEnter<SandPillar>()
            .ActivateOnEnter<BottomlessDesert>()
            .ActivateOnEnter<Fodder>()
            .ActivateOnEnter<WormSurfacing>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 18, NameID = 2289, Incomplete = true)]
public class D183Ouranos : BossModule
{
    // vnavmesh floor, closed at the south corridor; players used the whole room, out to 50y from the boss
    private static readonly WPos ArenaCenter = new(-96f, 13.4f);
    private static readonly WDir[] Floor = [new(1f, -42.08f), new(1f, -39.6f), new(1.78f, -38.82f), new(0.75f, -38.12f), new(0.75f, -37.75f), new(1.71f, -37.44f), new(1.28f, -36.6f), new(1.37f, -36.34f), new(3.08f, -36.11f), new(3.36f, -35.65f), new(3.61f, -36.65f), new(4.93f, -36.65f), new(5.36f, -33.67f), new(3.6f, -34.25f), new(3.91f, -34f), new(4.14f, -33.29f), new(4.45f, -33.18f), new(6.36f, -34.14f), new(6.66f, -32.65f), new(7.21f, -32.65f), new(8.52f, -31.34f), new(8.28f, -28.47f), new(9.45f, -28.01f), new(9.72f, -26.1f), new(10.95f, -24.65f), new(12.05f, -24.65f), new(12.97f, -24.46f), new(13.17f, -24.86f), new(15.37f, -25.17f), new(18f, -23.42f), new(18f, -21.13f), new(19.15f, -20.22f), new(19.56f, -19.4f), new(18.64f, -17.56f), new(17.8f, -18.4f), new(17.56f, -18.4f), new(17.5f, -17.85f), new(18.48f, -16.86f), new(19.81f, -16.6f), new(20.54f, -15.4f), new(21.5f, -15.4f), new(21.5f, -12.66f), new(23.63f, -11.14f), new(21.75f, -9.87f), new(21.75f, -7.3f), new(19.75f, -6.55f), new(19.75f, -5.56f), new(21.24f, -3.65f), new(24.11f, -3.65f), new(24.41f, -2.73f), new(26.14f, -1.57f), new(25.59f, -0.47f), new(23.63f, 0.03f), new(23.55f, 0.27f), new(23.77f, 0.6f), new(24.38f, 0.6f), new(25.41f, 0.09f), new(28.01f, 0.38f), new(30.57f, 3.47f), new(32.1f, 4.34f), new(36f, 3.77f), new(36f, 7.65f), new(38.13f, 9.78f), new(36.75f, 11.98f), new(36.75f, 14.35f), new(35.27f, 14.35f), new(34.52f, 15.47f), new(34.83f, 17.93f), new(30.33f, 17.36f), new(27.9f, 18.58f), new(27.28f, 15.83f), new(25.01f, 13.56f), new(22.3f, 12.88f), new(21.14f, 13.46f), new(20.76f, 14.41f), new(21.04f, 17.57f), new(16.71f, 17.83f), new(15.53f, 19.01f), new(15.71f, 20.11f), new(17f, 21.62f), new(21.98f, 22.12f), new(23.21f, 23.35f), new(23.5f, 24.8f), new(23.5f, 26.13f), new(21.89f, 27.1f), new(19.33f, 27.1f), new(18.47f, 29f), new(18.26f, 30.07f), new(18.86f, 31.84f), new(16.42f, 30.62f), new(16.66f, 29.61f), new(16.2f, 29.43f), new(16.01f, 30.71f), new(16.78f, 31.73f), new(16.4f, 33.63f), new(12.88f, 33.36f), new(11f, 34.62f), new(11f, 35.28f), new(10.04f, 36.46f), new(10.33f, 37.62f), new(9.33f, 38.11f), new(9.37f, 38.26f), new(10.48f, 38.04f), new(11.25f, 39.2f), new(11.25f, 40.46f), new(10.5f, 40.7f), new(10.5f, 40.95f), new(10.9f, 41.05f), new(12.33f, 40.11f), new(11.96f, 44.55f), new(9.56f, 44.82f), new(8.25f, 47.23f), new(8.25f, 49.15f), new(9.4f, 50.3f), new(6.87f, 51.24f), new(6.17f, 53f), new(6.69f, 53.13f), new(6.41f, 52.99f), new(8.04f, 51.35f), new(9.11f, 51.35f), new(9.52f, 52.59f), new(8.92f, 54.7f), new(5.65f, 56.33f), new(4.01f, 56.56f), new(1.94f, 59.16f), new(0.84f, 58.89f), new(0.45f, 59.15f), new(0.39f, 59.43f), new(-4.5f, 59.58f), new(-4.5f, 59.19f), new(-5.47f, 56.6f), new(-4.27f, 56.6f), new(-4f, 56.19f), new(-4f, 55.08f), new(-1.85f, 53.63f), new(-2.44f, 51.85f), new(-0.95f, 51.85f), new(-0.55f, 51.44f), new(-1.42f, 47.67f), new(-0.12f, 47.99f), new(0.11f, 47.1f), new(1.23f, 47.1f), new(1.5f, 46.61f), new(-0.46f, 45.21f), new(0.5f, 43.93f), new(0.5f, 42.51f), new(-0.35f, 41.23f), new(-1.5f, 40.66f), new(-1.5f, 39.65f), new(-2.87f, 38.97f), new(0.18f, 38.07f), new(-0.02f, 37.06f), new(0.69f, 35.1f), new(-0.06f, 35.1f), new(-0.31f, 34.6f), new(-1.05f, 34.6f), new(-1.5f, 35.05f), new(-1.5f, 36.28f), new(-2.34f, 36.41f), new(-3.17f, 33.91f), new(-4.57f, 32.91f), new(-5.99f, 33.49f), new(-6.5f, 32.47f), new(-6.5f, 31.3f), new(-5.89f, 28.24f), new(-4.76f, 28.51f), new(-4.37f, 27.73f), new(-3f, 27.04f), new(-3f, 26.33f), new(-2.4f, 25.92f), new(-2.81f, 25.1f), new(-4.96f, 25.1f), new(-5.75f, 24.31f), new(-5.75f, 21.85f), new(-6.25f, 21.85f), new(-6.25f, 25.19f), new(-6.01f, 25.54f), new(-4.99f, 25.34f), new(-3.27f, 25.77f), new(-3.91f, 27.03f), new(-5.24f, 27.36f), new(-7.62f, 26.88f), new(-8.66f, 27.66f), new(-10.05f, 27.19f), new(-9.7f, 24.7f), new(-8.46f, 24.38f), new(-7.56f, 23.66f), new(-7.65f, 23.35f), new(-11.58f, 24.27f), new(-11.69f, 24.7f), new(-10.91f, 25.49f), new(-12.13f, 26.1f), new(-13.56f, 26.1f), new(-14.06f, 25.1f), new(-14.75f, 25.1f), new(-14.75f, 24.2f), new(-14.93f, 24.14f), new(-15.79f, 24.66f), new(-16.09f, 26.41f), new(-18.54f, 26.06f), new(-19.02f, 25.35f), new(-20.24f, 25.35f), new(-21.29f, 24.02f), new(-22.15f, 23.75f), new(-22.32f, 23.2f), new(-22.5f, 23.24f), new(-22.5f, 25.07f), new(-24.91f, 23.35f), new(-25.14f, 23.35f), new(-25.35f, 24f), new(-27.48f, 24.7f), new(-29.52f, 21.2f), new(-29.16f, 19.01f), new(-27.83f, 19.27f), new(-27.61f, 18.6f), new(-26.67f, 18.6f), new(-26.52f, 17.73f), new(-28.23f, 15.55f), new(-28.71f, 12.08f), new(-29.48f, 11.31f), new(-31.08f, 11.05f), new(-31.75f, 9.72f), new(-31.75f, 8.1f), new(-30.5f, 8.1f), new(-30.5f, 4.29f), new(-31.98f, 2.6f), new(-32.5f, 2.6f), new(-32.5f, 0.88f), new(-33.11f, 1.79f), new(-34.78f, 0.68f), new(-33.25f, -0.85f), new(-33.25f, -1.29f), new(-34.13f, -1.58f), new(-33.5f, -3.49f), new(-32.14f, -2.4f), new(-32.36f, -3.29f), new(-30.86f, -3.58f), new(-30.37f, -4.81f), new(-28.75f, -5.27f), new(-28.75f, -6.47f), new(-29.45f, -7.36f), new(-30.89f, -7.12f), new(-32.24f, -8.2f), new(-33.92f, -8.76f), new(-34.11f, -9.52f), new(-35.62f, -9.1f), new(-37.47f, -10.64f), new(-37.85f, -13.68f), new(-36.24f, -13.03f), new(-36.14f, -13.22f), new(-37.9f, -14.4f), new(-35.28f, -14.48f), new(-36.07f, -15.26f), new(-35.59f, -16.7f), new(-33.51f, -16.4f), new(-30.98f, -16.86f), new(-29.5f, -18.36f), new(-28.9f, -17.75f), new(-27.67f, -18.38f), new(-27.33f, -17.06f), new(-27.01f, -16.98f), new(-26.13f, -18.76f), new(-23.33f, -20.28f), new(-21.04f, -23.35f), new(-20f, -23.55f), new(-20f, -24.17f), new(-19.29f, -24.64f), new(-19.54f, -26.12f), new(-18.56f, -26.84f), new(-18.65f, -27.15f), new(-20f, -27.15f), new(-20f, -28.51f), new(-19.25f, -28.75f), new(-19.25f, -29.36f), new(-18.56f, -30.03f), new(-19.11f, -31.65f), new(-17.91f, -32.25f), new(-17.15f, -34.79f), new(-16.57f, -34.98f), new(-16.83f, -36.23f), new(-16.04f, -36.49f), new(-17.36f, -37.15f), new(-16.96f, -38.35f), new(-15.32f, -41.36f), new(-9.05f, -42.15f), new(-2.73f, -42.65f)];
    private static readonly (WDir A, WDir B, WDir Out)[] Exits = [(new(-8f, 42.6f), new(16f, 42.6f), new(0f, 1f))];
    private static readonly ArenaBoundsCustom ArenaShape = NavArena.Build(46, Floor, Exits, new(-3.8f, 4.6f));

    private readonly EventSubscription _log;
    public DateTime FodderSearch; // when "The abyss worm is searching for fodder." (log message 2217) last appeared

    public D183Ouranos(ModuleInit init) : base(init, ArenaCenter, ArenaShape)
    {
        _log = WorldState.SystemLogMessage.Subscribe(m =>
        {
            if (m.MessageId == 2217)
                FodderSearch = WorldState.CurrentTime;
        });
    }

    protected override void Dispose(bool disposing)
    {
        _log.Dispose();
        base.Dispose(disposing);
    }
}
