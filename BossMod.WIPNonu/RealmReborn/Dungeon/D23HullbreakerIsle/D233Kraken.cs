namespace BossMod.RealmReborn.Dungeon.D23HullbreakerIsle.D233Kraken;

public enum OID : uint
{
    Boss = 0xB9A, // R18.000, x1, off the south-west, never takes damage
    Geyser = 0x1B2, // R0.500, x4, Ink Blot splashes
    Tentacle = 0xB9B, // R7.500, x2, one after the other; the fight ends when the second dies
    KrakensArm = 0xB9C, // R7.200, x8, four at the start, each respawns once
    Waterspout = 0xB9D, // R1.000, drops on a player 10.2s after icon 7 and bursts (World's End) 9.2-10.9s later
    // the jump spouts are EventObjs 1E956F-1E957A, three on each platform's inner edge (see Platforms)
}

public enum AID : uint
{
    Wallop = 2209, // KrakensArm->self, no cast, range 26+R width 8 rect, at its target
    Clearout = 2210, // KrakensArm->self, 4.0s cast, range 13+R cone
    InkBlot = 2212, // Boss->location, 3.0s cast, range 5 circle
    InkBlotSplash = 2213, // Geyser->location, no cast, range 3 circle, four round the Ink Blot 4.1-5.6s after it
    Seize = 2215, // Tentacle->player, no cast, single-target, Fetters (504)
    Hurl = 2216, // Tentacle->player, no cast, single-target, throws the seized player
    WaterCannon = 2217, // Tentacle->player, no cast, single-target
    TentacleClearout = 2218, // Tentacle->self, 4.0s cast, range 13+R cone
    TentacleWallop = 2219, // Tentacle->player, no cast, single-target, stun (149), starts the grab
    WorldsEnd = 2220, // Waterspout->self, no cast, range 23+R circle (hit at 30.3y, missed at 33.4y)
    Ink = 2318, // Boss->player, no cast, single-target, Ink (484)
}

public enum SID : uint
{
    Suppuration = 375, // player, +1 stack per spout jump (max HP down, damage taken up)
    Fetters = 504, // player, seized by a tentacle
}

public enum IconID : uint
{
    WorldsEnd = 7, // player
}

// The four platforms (vnavmesh, 2026-12-01 mesh) and the twelve spouts. Walking onto a spout launches you ~36y onto another
// platform in ~2.5s and adds a Suppuration stack. They all come on (EAnim 00040008) when the first arm dies. After a jump a spout
// plays 00400080 and 00040008 again ~7s later, but that's only the animation: in the second run three players went off one spout
// within 0.9s, and jumps from spouts still in 00400080 landed in the usual place with the usual single stack (no EAnim at all).
// Destinations from both 2026-12-01 runs (W-S seen in the second)
static class Platforms
{
    public static readonly WPos[] Centers = [new(-345.3f, 7.5f), new(-323.8f, 36.3f), new(-359.8f, 57.2f), new(-378.2f, 25.3f)]; // N, E, S, W
    public static readonly string[] Names = ["north", "east", "south", "west"];
    public const float Radius = 12.5f;

    // spout OID -> (position, destination platform)
    public static readonly Dictionary<uint, (WPos Pos, int To)> Spouts = new()
    {
        [0x1E9578] = (new(-341.0f, 15.6f), 1), // north
        [0x1E9579] = (new(-348.2f, 15.9f), 2),
        [0x1E957A] = (new(-353.5f, 11.6f), 3),
        [0x1E956F] = (new(-334.4f, 43.8f), 2), // east
        [0x1E9570] = (new(-336.9f, 37.1f), 3),
        [0x1E9571] = (new(-332.8f, 30.7f), 0),
        [0x1E9572] = (new(-362.5f, 48.5f), 3), // south
        [0x1E9573] = (new(-355.2f, 47.9f), 0),
        [0x1E9574] = (new(-349.6f, 52.1f), 1),
        [0x1E9575] = (new(-368.8f, 20.2f), 0), // west
        [0x1E9576] = (new(-367.5f, 27.0f), 1),
        [0x1E9577] = (new(-371.7f, 32.6f), 2),
    };

    public static int Of(WPos p)
    {
        for (int i = 0; i < Centers.Length; ++i)
            if (p.InCircle(Centers[i], 16))
                return i;
        return -1;
    }
}

// Tracks whether the spouts are on and walks the AI onto one when a component asks for another platform
class Spouts(BossModule module) : BossComponent(module)
{
    private bool _on;
    private readonly DateTime[] _landed = new DateTime[PartyState.MaxPartySize];
    private readonly int[] _lastPlatform = [-1, -1, -1, -1, -1, -1, -1, -1];
    public readonly int[] Wanted = [-1, -1, -1, -1, -1, -1, -1, -1]; // platform each player should go to, set by other components
    public readonly bool[] Urgent = new bool[PartyState.MaxPartySize]; // skip the post-landing pause (World's End)

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (state == 0x00040008 && Platforms.Spouts.ContainsKey(actor.OID))
            _on = true;
    }

    public override void Update()
    {
        foreach (var (i, p) in Raid.WithSlot())
        {
            var now = Platforms.Of(p.Position);
            if (now >= 0 && now != _lastPlatform[i])
            {
                _landed[i] = WorldState.CurrentTime;
                _lastPlatform[i] = now;
            }
        }
    }

    public (uint Oid, WPos Pos)? Route(int from, int to) => Platforms.Spouts.Where(kv => kv.Value.To == to && Platforms.Of(kv.Value.Pos) == from && _on).Select(kv => ((uint, WPos)?)(kv.Key, kv.Value.Pos)).FirstOrDefault();

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var to = Wanted[slot];
        var from = Platforms.Of(actor.Position);
        if (to >= 0 && from >= 0 && to != from)
            hints.Add($"Take the spout to the {Platforms.Names[to]} platform", false);
        if (actor.FindStatus(SID.Suppuration) is { } s && s.Extra >= 3)
            hints.Add($"Suppuration x{s.Extra}: jump less", false);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var to = Wanted[slot];
        var from = Platforms.Of(actor.Position);
        if (to < 0 || from < 0 || to == from || !Urgent[slot] && WorldState.CurrentTime < _landed[slot].AddSeconds(5))
            return;
        if (Route(from, to) is { } spout)
        {
            hints.GoalZones.Add(AIHints.GoalSingleTarget(spout.Pos, 0.8f, 10)); // stepping on it is enough (Nonu)
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var to = Wanted[pcSlot];
        var route = to >= 0 ? Route(Platforms.Of(pc.Position), to) : null;
        foreach (var (oid, s) in Platforms.Spouts)
            Arena.AddCircle(s.Pos, 1, route?.Oid == oid ? ArenaColor.Safe : _on ? ArenaColor.Object : ArenaColor.Border);
    }
}

// Each arm swings at its target with no cast: Wallop, a 33y line 8 wide, 3.8-5.2s after it appears and then every ~6.1s. Now and then
// it casts Clearout instead (3.1s after a Wallop), and the next Wallop comes ~5.2s after the Clearout. Shown from 2s before each is
// due, aimed at its current target, not risky for the target itself (Nonu's rule on always-on cleaves)
class ArmWallop(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeRect _line = new(33.2f, 4);
    private readonly Dictionary<ulong, DateTime> _next = [];
    private readonly Dictionary<ulong, Actor> _target = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var arm in Module.Enemies(OID.KrakensArm).Where(a => !a.IsDead && a.CastInfo == null))
        {
            // an arm only swings while its target is in reach: one left alone sat 26-61s past its timer, then swung as soon as
            // someone came close, so an overdue swing is shown as due now, but only while the target is in reach. The target can
            // blink out for a moment (the line vanished 0.5s before a swing at Nonu), so the last one seen is kept
            if (WorldState.Actors.Find(arm.TargetID) is { } current)
                _target[arm.InstanceID] = current;
            if (!_next.TryGetValue(arm.InstanceID, out var next) || next > WorldState.FutureTime(2) || !_target.TryGetValue(arm.InstanceID, out var target) || target.IsDead)
                continue;
            var overdue = next < WorldState.CurrentTime;
            if (overdue && !target.Position.InCircle(arm.Position, _line.LengthFront + target.HitboxRadius))
                continue;
            var at = overdue ? WorldState.CurrentTime : next;
            yield return new(_line, arm.Position, Angle.FromDirection(target.Position - arm.Position), at, Risky: target != actor);
        }
    }

    // the target aims its swing away from the party (Nonu), like a stock rect bait: for each other player in the line's reach, keep
    // out of the cone from the arm through them that's as wide as the line (asin(halfwidth/distance)). One swing at Nonu on the west
    // platform also clipped the Astrologian 4.6y from the arm. Only from 2s before it's due, so the tank isn't circling all fight
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        foreach (var aoe in ActiveAOEs(slot, actor).Where(a => !a.Risky))
        {
            foreach (var p in Raid.WithoutSlot().Exclude(actor))
            {
                var d = (p.Position - aoe.Origin).Length();
                var halfWidth = _line.HalfWidth + p.HitboxRadius;
                if (d > halfWidth && d < _line.LengthFront + p.HitboxRadius)
                    hints.AddForbiddenZone(ShapeDistance.Cone(aoe.Origin, 100, Angle.FromDirection(p.Position - aoe.Origin), Angle.Asin(halfWidth / d)), aoe.Activation);
            }
        }
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.KrakensArm)
            _next[actor.InstanceID] = WorldState.FutureTime(3.8f); // first swings came 3.8-5.2s after spawning
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.Clearout)
            _next[caster.InstanceID] = Module.CastFinishAt(spell, 5.2f);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Wallop)
            _next[caster.InstanceID] = WorldState.FutureTime(6.1f);
    }
}

// Clearout: hits seen up to 62 degrees off the arm's facing at 11.8-16.1y; a player inside the arm's hitbox (6.5y) at 67 degrees
// wasn't hit (the wiki says stand inside), one sample, so the whole front half is drawn
class Clearout(BossModule module) : Components.StandardAOEs(module, AID.Clearout, new AOEShapeCone(20.2f, 90.Degrees()));
class TentacleClearout(BossModule module) : Components.StandardAOEs(module, AID.TentacleClearout, new AOEShapeCone(20.5f, 90.Degrees()));

// Ink Blot: the Kraken (off the arena) casts a 5y circle, then four 3y splashes land on a 5y ring round it, the first 4.1-4.2s after
// the blot and the rest 0.5s apart, each 90 degrees on from the last, always the same way round (all 8 in four logs). The first's
// turn is random, so until it lands it's a 2-8y ring (the middle is safe once the blot's gone); after it the other three are exact
class InkBlot(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _blot = new(5);
    private static readonly AOEShapeDonut _ring = new(2, 8);
    private static readonly AOEShapeCircle _splash = new(3);
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.InkBlot)
            _aoes.Add(new(_blot, spell.LocXZ, default, Module.CastFinishAt(spell)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.InkBlot:
                _aoes.RemoveAll(a => a.Shape == _blot && a.Origin.AlmostEqual(spell.TargetXZ, 1));
                _aoes.Add(new(_ring, spell.TargetXZ, default, WorldState.FutureTime(4.1f)));
                break;
            case AID.InkBlotSplash:
                var pos = spell.TargetXZ;
                // a splash already predicted: it's landed
                var known = _aoes.FindIndex(a => a.Shape == _splash && a.Origin.InCircle(pos, 1.5f));
                if (known >= 0)
                {
                    _aoes.RemoveAt(known);
                    break;
                }
                // the first one: swap the ring for the other three
                var ring = _aoes.FindIndex(a => a.Shape == _ring && a.Origin.InCircle(pos, 6.5f));
                if (ring >= 0)
                {
                    var center = _aoes[ring].Origin;
                    _aoes.RemoveAt(ring);
                    var first = Angle.FromDirection(pos - center);
                    for (int i = 1; i < 4; ++i)
                        _aoes.Add(new(_splash, center + (first + (90 * i).Degrees()).ToDirection() * 5, default, WorldState.FutureTime(0.5f * i)));
                }
                break;
        }
    }

    public override void Update() => _aoes.RemoveAll(a => a.Shape != _blot && WorldState.CurrentTime > a.Activation.AddSeconds(1.5f));
}

// World's End: icon 7 on a player, a Waterspout drops on them 10.2s later and bursts 9.2-10.9s after that, far wider than its 24y
// data range (hit the Viper at 30.3y, missed Nonu at 33.4y: drawn 32y). Wiki: the marked player carries it to another platform's far
// edge, everyone else stays away. The AI: a marked player heads for a platform nobody else is on and its far edge; anyone whose
// platform has no spot outside a spout's burst takes a spout to the platform farthest from it
class WorldsEnd(BossModule module) : Components.GenericAOEs(module, AID.WorldsEnd)
{
    private static readonly AOEShapeCircle _burst = new(32);
    private readonly List<(Actor Spout, DateTime At)> _spouts = [];
    private readonly List<(Actor Target, DateTime Drop)> _marked = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var s in _spouts)
            yield return new(_burst, s.Spout.Position, default, s.At);
        foreach (var m in _marked)
            yield return new(_burst, m.Target.Position, default, m.Drop.AddSeconds(9.2f), Risky: false);
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.WorldsEnd)
            _marked.Add((actor, WorldState.FutureTime(10.2f)));
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID != OID.Waterspout)
            return;
        _spouts.Add((actor, WorldState.FutureTime(9.2f)));
        var m = _marked.FindIndex(m => m.Target.Position.InCircle(actor.Position, 6));
        if (m >= 0)
            _marked.RemoveAt(m);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _spouts.RemoveAll(s => s.Spout == caster);
        }
    }

    public override void Update()
    {
        _spouts.RemoveAll(s => s.Spout.IsDestroyed || s.Spout.IsDead);
        _marked.RemoveAll(m => WorldState.CurrentTime > m.Drop.AddSeconds(2));
        if (Module.FindComponent<Spouts>() is not { } spouts)
            return;
        foreach (var (i, p) in Raid.WithSlot())
        {
            spouts.Wanted[i] = WantedPlatform(p);
            spouts.Urgent[i] = spouts.Wanted[i] >= 0;
        }
    }

    private static IEnumerable<WPos> PlatformSpots(int i)
    {
        yield return Platforms.Centers[i];
        for (int d = 0; d < 16; ++d)
            yield return Platforms.Centers[i] + (d * 22.5f).Degrees().ToDirection() * (Platforms.Radius - 2);
    }

    // a platform World's End won't cover: no burst, or a spot clear of every live one; a marked player's platform counts as covered
    public bool Safe(int platform) => SafeSpotOn(platform) && !_marked.Any(m => Platforms.Of(m.Target.Position) == platform);

    private bool SafeSpotOn(int platform) => PlatformSpots(platform).Any(s => _spouts.All(sp => !s.InCircle(sp.Spout.Position, _burst.Radius + 1)));

    private int WantedPlatform(Actor p)
    {
        var here = Platforms.Of(p.Position);
        if (here < 0)
            return -1;
        if (_marked.Any(m => m.Target == p))
        {
            var others = Raid.WithoutSlot().Where(o => o != p).Select(o => Platforms.Of(o.Position)).ToList();
            if (!others.Contains(here))
                return -1;
            var empty = Enumerable.Range(0, 4).Where(i => !others.Contains(i)).ToList();
            return empty.Count > 0 ? empty.MinBy(i => (Platforms.Centers[i] - p.Position).LengthSq()) : -1;
        }
        if (_spouts.Count == 0 || SafeSpotOn(here))
            return -1;
        var safe = Enumerable.Range(0, 4).Where(SafeSpotOn).ToList();
        return safe.Count > 0 ? safe.MinBy(i => (Platforms.Centers[i] - p.Position).LengthSq()) : -1;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_marked.Any(m => m.Target == actor))
            hints.Add("World's End on you: take it to an empty platform's far edge!");
        else if (_spouts.Any(s => actor.Position.InCircle(s.Spout.Position, _burst.Radius)))
            hints.Add("Get out of World's End (another platform)!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var here = Platforms.Of(actor.Position);
        // the forbidden circles only where there's somewhere on this platform to go; otherwise the spout route takes over
        if (here >= 0 && SafeSpotOn(here))
            foreach (var s in _spouts)
                hints.AddForbiddenZone(_burst, s.Spout.Position, default, s.At);
        var marked = _marked.FirstOrDefault(m => m.Target == actor);
        if (marked.Target != null && here >= 0)
        {
            var others = Raid.WithoutSlot().Where(o => o != actor).Select(o => o.Position).ToList();
            if (others.Count > 0)
            {
                var away = (Platforms.Centers[here] - new WPos(others.Average(o => o.X), others.Average(o => o.Z))).Normalized();
                hints.GoalZones.Add(AIHints.GoalSingleTarget(Platforms.Centers[here] + away * (Platforms.Radius - 3), 2, 5));
            }
        }
        foreach (var s in _spouts)
            hints.AddPredictedDamage(Raid.WithSlot().InRadius(s.Spout.Position, _burst.Radius).Mask(), s.At);
    }
}

// melee jobs follow their target onto its platform (ranged reach 25y, so they rarely need to). The game won't target an arm much past
// ~40y (third run: Nonu's Machinist sat on the south platform with no target for 10s, every live arm 48-69y off, and got one back at
// 40y), so with no target it heads for the nearest live arm or tentacle, which is what auto-target picks once it's in range
class FollowTarget(BossModule module) : BossComponent(module)
{
    private Actor? Target(Actor p)
    {
        if (WorldState.Actors.Find(p.TargetID) is { } t && !t.IsAlly && t != Module.PrimaryActor && !t.IsDead)
            return t;
        return Module.Enemies(OID.KrakensArm).Concat(Module.Enemies(OID.Tentacle)).Where(e => e.IsTargetable && !e.IsDead).MinBy(e => (e.Position - p.Position).LengthSq());
    }

    public override void Update()
    {
        if (Module.FindComponent<Spouts>() is not { } spouts)
            return;
        foreach (var (i, p) in Raid.WithSlot())
        {
            if (spouts.Urgent[i] || Target(p) is not { } target)
            {
                if (!spouts.Urgent[i])
                    spouts.Wanted[i] = -1;
                continue;
            }
            var reach = p.Role is Role.Tank or Role.Melee ? 3f : 24f;
            float Gap(int platform) => (target.Position - Platforms.Centers[platform]).Length() - Platforms.Radius - target.HitboxRadius;
            var here = Platforms.Of(p.Position);
            if (here < 0 || Gap(here) <= reach)
            {
                spouts.Wanted[i] = -1;
                continue;
            }
            // never onto a platform World's End is about to cover
            var we = Module.FindComponent<WorldsEnd>();
            var best = Enumerable.Range(0, 4).Where(pl => we == null || pl == here || we.Safe(pl)).MinBy(Gap);
            spouts.Wanted[i] = Gap(best) <= reach ? best : -1;
        }
    }
}

// The tentacle's grab (2026-12-01 run, the Red Mage and then the Sage, 12.5y and 7.9y from it, neither the tank): Wallop (2219)
// stuns them, the tentacle sinks (timeline 008C), comes up in the water between the platforms 5.6-5.8s later and Seizes them
// (Fetters, pulled out to it), then Hurls them 4.1s after that onto another platform (the south one both times). Nothing to dodge
// once stunned, so it's a callout from the stun until they land
class TentacleGrab(BossModule module) : BossComponent(module)
{
    private Actor? _grabbed;
    private DateTime _until;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.TentacleWallop:
                _grabbed = WorldState.Actors.Find(spell.MainTargetID);
                _until = WorldState.FutureTime(13);
                break;
            case AID.Hurl:
                _until = WorldState.FutureTime(2.5f);
                break;
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_grabbed != null && WorldState.CurrentTime < _until)
            hints.Add($"Tentacle grabbed {_grabbed.Name}: it throws them to another platform");
    }
}

class KrakensArm(BossModule module) : Components.Adds(module, (uint)OID.KrakensArm, 1);
class Tentacle(BossModule module) : Components.Adds(module, (uint)OID.Tentacle, 1);

// the kraken himself never takes damage; counts tentacle kills so the fight can end
class TentacleKills(BossModule module) : BossComponent(module)
{
    public int Kills { get; private set; }

    public override void OnIsDeadChanged(Actor actor)
    {
        if ((OID)actor.OID == OID.Tentacle && actor.IsDead)
            ++Kills;
    }
}

class D233KrakenStates : StateMachineBuilder
{
    public D233KrakenStates(BossModule module) : base(module)
    {
        SimplePhase(0, id => SimpleState(id, 10000, "Tentacles"), "Arms, waterspouts, tentacles")
            .ActivateOnEnter<Spouts>()
            .ActivateOnEnter<WorldsEnd>() // before FollowTarget: its routes win
            .ActivateOnEnter<FollowTarget>()
            .ActivateOnEnter<ArmWallop>()
            .ActivateOnEnter<Clearout>()
            .ActivateOnEnter<TentacleClearout>()
            .ActivateOnEnter<InkBlot>()
            .ActivateOnEnter<TentacleGrab>()
            .ActivateOnEnter<KrakensArm>()
            .ActivateOnEnter<Tentacle>()
            .ActivateOnEnter<TentacleKills>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.FindComponent<TentacleKills>()?.Kills >= 2;
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 23, NameID = 2904, Incomplete = true)]
public class D233Kraken(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // four platforms from the vnavmesh floor at y 1.9 (2026-12-01 mesh), inflated 0.5; the east one's north-east spur (the way in,
    // only walked before the pull) is cut off. Mid-jump positions are the only ones outside
    private static readonly WPos ArenaCenter = new(-353, 33);
    private static readonly ArenaBoundsCustom ArenaShape = new(40, new([
        new RelPolygonWithHoles([new(4.39f, 15.9f), new(6.48f, 20.61f), new(7.02f, 24.07f), new(5.74f, 26.88f), new(5.49f, 30.21f), new(3.06f, 32.9f), new(-4.13f, 36.5f), new(-5.81f, 36.5f), new(-12.25f, 34.95f), new(-14.44f, 32.77f), new(-15.45f, 29.47f), new(-17.7f, 26.48f), new(-18.53f, 23.71f), new(-17.22f, 20.82f), new(-16.72f, 17.51f), new(-14.31f, 15.11f), new(-11.57f, 13.36f), new(-10.26f, 11.78f), new(-3.64f, 10.98f)]),
        new RelPolygonWithHoles([new(34.47f, -2.21f), new(36.04f, -1.96f), new(37.99f, 0.83f), new(38.25f, 4.52f), new(36.97f, 12.25f), new(32.99f, 15.96f), new(23.07f, 18.05f), new(12.39f, 6.07f), new(17.88f, -4.11f), new(22.1f, -6.49f), new(28.66f, -7.01f)]),
        new RelPolygonWithHoles([new(-21.59f, -20.23f), new(-16.15f, -17.63f), new(-11.5f, -9.63f), new(-11.5f, -6.9f), new(-14.34f, 0.08f), new(-19.56f, 3.72f), new(-22.73f, 4.25f), new(-26.35f, 3.99f), new(-29.5f, 2.94f), new(-31.26f, 1.43f), new(-32.09f, 1.16f), new(-34.74f, -3.59f), new(-35.51f, -10.3f), new(-34.19f, -14.52f), new(-32.26f, -16.45f), new(-31.16f, -16.72f), new(-25.94f, -19.72f), new(-23.02f, -20.51f)]),
        new RelPolygonWithHoles([new(13.73f, -36.97f), new(17.61f, -33.35f), new(19.46f, -31.23f), new(20.01f, -28.77f), new(18.71f, -18.94f), new(16.82f, -17.86f), new(13.52f, -14.31f), new(9.82f, -13.25f), new(4.57f, -13.25f), new(2.99f, -14.56f), new(-1.12f, -16.37f), new(-4.76f, -23.91f), new(-4.24f, -28.87f), new(-2.63f, -33.15f), new(-1.75f, -33.43f), new(2.24f, -37.19f), new(5.46f, -38.26f)])
    ]));

    // the kraken never enters combat; the pull starts on his arms
    protected override bool CheckPull() => Enemies(OID.KrakensArm).Any(a => a.InCombat);
}
