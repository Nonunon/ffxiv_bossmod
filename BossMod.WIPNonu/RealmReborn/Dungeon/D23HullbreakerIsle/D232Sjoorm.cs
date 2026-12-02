namespace BossMod.RealmReborn.Dungeon.D23HullbreakerIsle.D232Sjoorm;

public enum OID : uint
{
    Boss = 0xBB2, // R3.000, x1
    Geyser = 0x1B2, // R0.500, x13
    Nykk = 0xBB3, // R1.000, untargetable bubbles on a 10y grid round the middle (3x3 minus the centre); two, four, then two more
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    Upwell = 2228, // Boss->self, 2.0s cast, range 40+R width 4 rect
    Spittle = 2229, // Boss->self, no cast, single-target
    SpittleSplatter = 2230, // Geyser->location, 3.0s cast, range 8 circle
    Riptide = 2231, // Nykk->player, no cast, single-target, stuns (149) a player who comes within ~3.7y
    WateryGrave = 2232, // Nykk->player, no cast, single-target, 1.4s after Riptide: trapped in the bubble (486) for 8s
    WateryGraveBurst = 2233, // Nykk->self, no cast, range 50+R circle, the bubble pops and the Nykk dies
    Waterwhirl = 2234, // Geyser->location, no cast, range 4 circle, the tunnel trail
    SurfaceBreach = 2235, // Boss->self, no cast, range 8+R circle, where he comes up
    Whirlpool = 2236, // Geyser->self, no cast, range 65, hits everyone not in a bubble and pulls them to the middle
}

public enum SID : uint
{
    WateryGrave = 486, // player, in a bubble: untouchable, no actions
}

class Upwell(BossModule module) : Components.StandardAOEs(module, AID.Upwell, new AOEShapeRect(43, 2));
class SpittleSplatter(BossModule module) : Components.StandardAOEs(module, AID.SpittleSplatter, 8);

// Sjoorm dives (action timeline 0D6C, untargetable) and alternates, in both logs: first a tunnel, then a Whirlpool, then a tunnel.
// Tunnel: 3.9-4.0s after the dive a trail of 4y Waterwhirls starts exactly where he dove and runs in a straight line, a 3.1-3.5y step
// every 0.5s, toward where the player farthest from him stood at the dive (within 1 degree, all five tunnels in four logs); it
// doesn't follow them after that. It goes by the wall straight ahead, not the distance from the middle: in 14 trail legs over five
// logs every whirl had 3.4y+ of wall ahead of it and the would-be next one 3.0y or less (the second-to-last 6.5y+), and he comes up
// one step past the last whirl (0.4-3y short of the wall) with Surface Breach (11y) 1.2s after it; drawn 1.7y short of the wall, so
// it holds still. Sometimes (four times in three logs) a whirl lands there instead of the breach, 1.2s after the last (whirls are
// 0.5s apart, so that gap is the tell), and 0.5s later the trail heads off again toward the player farthest from that spot (within
// 1 degree each time; straight back, or along the wall into the Paladin), to another wall and another breach. A turn can't be told
// in advance, so the breach is drawn and the new leg is aimed when that late whirl lands. Drawn as the row of 4y circles still to
// come, each with its own time (Nonu: a line looked goofy). The fifth run caught the old 16y-from-the-middle turn test drawing a
// third leg off a last whirl 16.0y out.
// Whirlpool: 12.0s after the dive (both logs) it hits everyone not in a Nykk bubble and pulls them in; he comes up in the middle
// (-80,-124.5) 3.2s later with Surface Breach. A Nykk (shown to players as a bubble) traps whoever comes within ~3.7y: Riptide, then
// Watery Grave 1.4s later (that cast already saves you from the Whirlpool), the status 0.6s after it for 7.9s, so you're out ~10s
// after the Riptide. In four logs the Whirlpool came 12.0-12.2s after the dive and the middle breach 15.2-15.3s, so the Riptide
// wants to land 5.6-10.2s after the dive; the AI used to walk in at 3.5s and in the fourth run Nonu's popped 0.1s before the breach.
// Now it waits 4.5-6y off a free one from 3.5s and steps in at 6.5s (Riptide ~7s: 3s spare each side), and keeps 4.5y off otherwise.
// That keep-away is soft (4s out): in the second run a permanent 5y ring round each Nykk boxed Nonu in and a Spittle Splatter hit
class Burrow(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _breach = new(11);
    private static readonly WPos _middle = new(-80, -124.5f);
    private const float WallAhead = 3.2f; // a whirl needs this much wall straight ahead of it
    private const float BreachAhead = 1.7f;
    private const float WhirlRadius = 4;
    private int _dives;
    private DateTime _diveAt;
    private DateTime _whirlpoolAt;
    private DateTime _breachAt; // middle Surface Breach after a Whirlpool
    private WPos? _trailHead; // last Waterwhirl
    private WPos _trailFrom; // where he dove
    private WDir _trailDir; // unit direction the trail is going
    private float _trailStep = 3.2f;
    private DateTime _trailAt; // last Waterwhirl
    private bool _tunnel; // a tunnel is under way (dive to Surface Breach)
    private readonly Dictionary<ulong, ulong> _nykkTarget = []; // Nykk -> the player it grabbed

    private bool WhirlpoolNext => _whirlpoolAt != default;
    private bool InBubble(Actor p) => p.FindStatus(SID.WateryGrave) != null;
    // still in the bubble when the middle breach lands: Nonu's bubble (Watery Grave 8s) popped 0.6s before it in the fourth run and
    // the breach hit them at 9.8y
    private bool BubbledAt(Actor p, DateTime at) => p.FindStatus(SID.WateryGrave) is { } s && s.ExpireAt > at;
    private static readonly AOEShapeCircle _whirl = new(WhirlRadius);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_tunnel)
        {
            // the rest of the trail, every whirl with enough wall ahead of it, then the breach just short of the wall
            var head = _trailHead ?? _trailFrom - _trailDir * _trailStep;
            var next = _trailHead == null ? _diveAt.AddSeconds(4) : _trailAt.AddSeconds(0.5f);
            var steps = 0;
            while (steps < 20 && Ahead(head + _trailDir * (_trailStep * (steps + 1)), _trailDir) >= WallAhead)
            {
                ++steps;
                yield return new(_whirl, head + _trailDir * (_trailStep * steps), default, next.AddSeconds(0.5f * (steps - 1)));
            }
            yield return new(_breach, head + _trailDir * Math.Max(0, Ahead(head, _trailDir) - BreachAhead), default, next.AddSeconds(0.5f * Math.Max(steps - 1, 0) + 1.2f));
        }
        if (_breachAt != default)
            yield return new(_breach, _middle, default, _breachAt, Risky: !BubbledAt(actor, _breachAt));
    }

    // distance from p along dir to the wall of the room's floor
    private static float Ahead(WPos p, WDir dir)
    {
        var best = float.MaxValue;
        var o = D232Sjoorm.Floor;
        for (int i = 0, j = o.Length - 1; i < o.Length; j = i++)
        {
            var a = D232Sjoorm.ArenaCenter + o[j];
            var e = o[i] - o[j];
            var den = dir.Cross(e);
            if (Math.Abs(den) < 1e-6f)
                continue;
            var ap = a - p;
            var t = ap.Cross(e) / den;
            var u = ap.Cross(dir) / den;
            if (t >= 0 && u >= 0 && u <= 1)
                best = Math.Min(best, t);
        }
        return best == float.MaxValue ? 0 : best;
    }

    public override void OnActorPlayActionTimelineEvent(Actor actor, ushort id)
    {
        if (actor != Module.PrimaryActor || id != 0x0D6C)
            return;
        ++_dives;
        _diveAt = WorldState.CurrentTime;
        _trailHead = null;
        if (_dives % 2 == 0)
        {
            _whirlpoolAt = WorldState.FutureTime(12);
            return;
        }
        // a tunnel: aimed at the player farthest from him right now
        _trailFrom = actor.Position;
        _trailStep = 3.2f;
        if (Raid.WithoutSlot().MaxBy(p => (p.Position - actor.Position).LengthSq()) is { } far && far.Position != actor.Position)
        {
            _trailDir = (far.Position - actor.Position).Normalized();
            _tunnel = true;
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.Waterwhirl:
                var pos = spell.TargetXZ;
                if (_trailHead is { } last && WorldState.CurrentTime > _trailAt.AddSeconds(0.9f))
                {
                    // a late whirl at the wall: it's turning, toward whoever is farthest from here now
                    if (Raid.WithoutSlot().MaxBy(p => (p.Position - pos).LengthSq()) is { } far && far.Position != pos)
                        _trailDir = (far.Position - pos).Normalized();
                }
                else if (_trailHead is { } prev && (pos - prev).LengthSq() > 1)
                {
                    _trailDir = (pos - prev).Normalized();
                    _trailStep = (pos - prev).Length();
                }
                _trailHead = pos;
                _trailAt = WorldState.CurrentTime;
                _tunnel = true;
                break;
            case AID.Whirlpool:
                _whirlpoolAt = default;
                _breachAt = WorldState.FutureTime(3.2f);
                break;
            case AID.SurfaceBreach:
                _trailHead = null;
                _tunnel = false;
                _breachAt = default;
                break;
            case AID.WateryGrave:
                _nykkTarget[caster.InstanceID] = spell.MainTargetID;
                break;
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (WhirlpoolNext)
            hints.Add("Whirlpool next: get into a bubble!");
        else if (_diveAt != default && WorldState.CurrentTime < _diveAt.AddSeconds(10) && _dives % 2 == 1)
            hints.Add("Tunnel: a straight trail toward the farthest player, Surface Breach where it ends");
    }

    // the Nykk closest to me that nobody else is standing in or trapped by; a corner one (14y out) beats a side one (10y), which the
    // middle breach (11y) still covers after the bubble pops
    private Actor? FreeNykk(Actor actor)
    {
        var others = Raid.WithoutSlot().Where(p => p != actor).ToList();
        return Module.Enemies(OID.Nykk).Where(n => !n.IsDead && !_nykkTarget.ContainsKey(n.InstanceID) && !others.Any(p => p.Position.InCircle(n.Position, 2.5f)))
            .OrderBy(n => n.Position.InCircle(_middle, _breach.Radius + 1)).ThenBy(n => (n.Position - actor.Position).LengthSq()).FirstOrDefault();
    }

    private bool WantBubble => WhirlpoolNext && WorldState.CurrentTime >= _diveAt.AddSeconds(3.5f);
    private bool StepIn => WantBubble && WorldState.CurrentTime >= _diveAt.AddSeconds(6.5f);

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (WantBubble && !InBubble(actor))
            hints.Add(StepIn ? "Walk into a bubble now!" : "Wait next to a bubble, walk in shortly", StepIn);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (InBubble(actor))
            return;
        if (StepIn && FreeNykk(actor) is { } nykk)
        {
            hints.GoalZones.Add(AIHints.GoalSingleTarget(nykk.Position, 1, 10));
            hints.AddForbiddenZone(ShapeDistance.InvertedCircle(nykk.Position, 3), _whirlpoolAt.AddSeconds(-2));
        }
        else if (WantBubble && FreeNykk(actor) is { } wait)
        {
            // close enough to step in quickly, not close enough to get grabbed yet
            hints.GoalZones.Add(AIHints.GoalSingleTarget(wait.Position, 6, 10));
            foreach (var n in Module.Enemies(OID.Nykk).Where(n => !n.IsDead))
                hints.AddForbiddenZone(ShapeDistance.Circle(n.Position, 4.5f)); // firm: an early grab pops before the breach
        }
        else if (!WhirlpoolNext)
        {
            foreach (var n in Module.Enemies(OID.Nykk).Where(n => !n.IsDead))
                hints.AddForbiddenZone(ShapeDistance.Circle(n.Position, 4.5f), WorldState.FutureTime(4));
        }
        if (WhirlpoolNext)
            hints.AddPredictedDamage(Raid.WithSlot().Where(p => !InBubble(p.Item2)).Mask(), _whirlpoolAt);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var mine = WantBubble && !InBubble(pc) ? FreeNykk(pc) : null;
        foreach (var n in Module.Enemies(OID.Nykk).Where(n => !n.IsDead))
            Arena.AddCircle(n.Position, n == mine ? 1.5f : 3.7f, n == mine ? ArenaColor.Safe : _nykkTarget.ContainsKey(n.InstanceID) ? ArenaColor.Object : ArenaColor.Danger);
    }
}

class D232SjoormStates : StateMachineBuilder
{
    public D232SjoormStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Upwell>()
            .ActivateOnEnter<SpittleSplatter>()
            .ActivateOnEnter<Burrow>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 23, NameID = 2903, Incomplete = true)]
public class D232Sjoorm(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (2026-12-01 mesh), inflated 0.5, cut at 20.5y where the east (entrance) and west corridors start. The east side
    // is shut further in during the fight: Nonu ran along it in the fifth run and stopped at x -61.3 from z -128.9 to -120.5, so it's
    // cut back to there (was out to -59.1)
    public static readonly WPos ArenaCenter = new(-79.6f, -124.2f);
    // the room's whole floor, the entrance mouth included: the tunnel trail measures its wall against this (the fifth run's eastbound
    // leg had 5.4y of this ahead of its last whirl but only 3.2y of the shut fight wall)
    public static readonly WDir[] Floor = [new(-0.65f, -18.8f), new(3.4f, -19.31f), new(9.57f, -17.25f), new(11.21f, -16.16f), new(11.71f, -15.41f), new(13.26f, -14.38f), new(15.03f, -9.31f), new(17.23f, -7.13f), new(18.04f, -6.04f), new(18.73f, -4.19f), new(20.11f, -4f), new(20.48f, -1.01f), new(20.29f, 2.95f), new(19.26f, 2.95f), new(17.13f, 4.43f), new(17.32f, 5.9f), new(17.99f, 6.36f), new(18.45f, 7.27f), new(16.76f, 9.23f), new(16.04f, 10.7f), new(13.71f, 14.31f), new(5.17f, 19.83f), new(1.87f, 20.2f), new(-0.69f, 20.2f), new(-2.25f, 19.94f), new(-9.66f, 18.08f), new(-12.01f, 16.56f), new(-12.96f, 15.14f), new(-14.06f, 14.86f), new(-14.29f, 13.95f), new(-14.87f, 13.95f), new(-16.3f, 12.42f), new(-17.84f, 10.1f), new(-19.19f, 7.19f), new(-18.46f, 7.05f), new(-18.57f, 6.45f), new(-19.46f, 6.45f), new(-20.28f, 3.01f), new(-20.48f, 1.01f), new(-20.48f, -1.01f), new(-19.98f, -4.57f), new(-19.53f, -4.7f), new(-18.61f, -7.51f), new(-16.78f, -10.64f), new(-15.9f, -11.3f), new(-15.9f, -11.96f), new(-14.76f, -12.18f), new(-14.95f, -12.95f), new(-14.23f, -13.68f), new(-12.23f, -15.17f), new(-10.93f, -16.74f), new(-8.1f, -17.51f), new(-5.52f, -18.91f), new(-5.18f, -19.61f)];
    private static readonly ArenaBoundsCustom ArenaShape = new(21, new([new RelPolygonWithHoles([new(-0.65f, -18.8f), new(3.4f, -19.31f), new(9.57f, -17.25f), new(11.21f, -16.16f), new(11.71f, -15.41f), new(13.26f, -14.38f), new(15.03f, -9.31f), new(17.23f, -7.13f), new(18.04f, -6.04f), new(18.25f, -4.19f), new(18.25f, 2.95f), new(17.13f, 4.43f), new(17.32f, 5.9f), new(17.99f, 6.36f), new(18.45f, 7.27f), new(16.76f, 9.23f), new(16.04f, 10.7f), new(13.71f, 14.31f), new(5.17f, 19.83f), new(1.87f, 20.2f), new(-0.69f, 20.2f), new(-2.25f, 19.94f), new(-9.66f, 18.08f), new(-12.01f, 16.56f), new(-12.96f, 15.14f), new(-14.06f, 14.86f), new(-14.29f, 13.95f), new(-14.87f, 13.95f), new(-16.3f, 12.42f), new(-17.84f, 10.1f), new(-19.19f, 7.19f), new(-18.46f, 7.05f), new(-18.57f, 6.45f), new(-19.46f, 6.45f), new(-20.28f, 3.01f), new(-20.48f, 1.01f), new(-20.48f, -1.01f), new(-19.98f, -4.57f), new(-19.53f, -4.7f), new(-18.61f, -7.51f), new(-16.78f, -10.64f), new(-15.9f, -11.3f), new(-15.9f, -11.96f), new(-14.76f, -12.18f), new(-14.95f, -12.95f), new(-14.23f, -13.68f), new(-12.23f, -15.17f), new(-10.93f, -16.74f), new(-8.1f, -17.51f), new(-5.52f, -18.91f), new(-5.18f, -19.61f)])]));
}
