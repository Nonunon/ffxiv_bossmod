namespace BossMod.Heavensward.Raid.A8NOnslaughter;

// The four A6N robots come back: Brawler + Vortexer at (+-12,0) once Onslaughter leaves, then Blaster (0,-12) + Swindler (0,12),
// and once more each (untargetable, one move apiece) in Brute Justice's split. Dead robots stay in the arena until Brute Justice
// forms, so everything here stops as soon as its robot is dead or gone.
static class Robots
{
    public static readonly uint[] All = [(uint)OID.Blaster, (uint)OID.Vortexer, (uint)OID.Swindler, (uint)OID.Brawler];

    // 48x48 room around (0,0), players stop at 23.5 in all three logs
    public static readonly ArenaBoundsSquare Bounds = new(23.5f);

    public static bool AnyAlive(BossModule module, params uint[] oids) => oids.SelectMany(module.Enemies).Any(a => !a.IsDeadOrDestroyed);
}

// a bait on the boss's target that only shows while one is due: everyone else keeps out, the tank holds still
abstract class TimedTankBait(BossModule module, Enum aid, AOEShape shape, bool centerAtTarget) : Components.GenericBaitAway(module, aid, centerAtTarget: centerAtTarget, damageType: AIHints.PredictedDamageType.Tankbuster)
{
    private const float ShowFor = 4f;
    protected readonly List<DateTime> Due = [];
    private readonly AOEShape _shape = shape;

    protected abstract Actor? Source { get; }

    protected void Expect(float delay)
    {
        Due.Add(WorldState.FutureTime(delay));
        Due.Sort();
    }

    public override void Update()
    {
        CurrentBaits.Clear();
        Due.RemoveAll(t => t < WorldState.FutureTime(-1.5f)); // never came
        if (Due.Count == 0 || Due[0] > WorldState.FutureTime(ShowFor) || Source is not { } src || src.IsDeadOrDestroyed)
            return;
        if (WorldState.Actors.Find(src.TargetID) is { } tank && !tank.IsDead)
            CurrentBaits.Add(new(src, tank, _shape, Due[0]));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            if (Due.Count > 0)
                Due.RemoveAt(0);
        }
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var b in ActiveBaits)
        {
            if (b.Target == actor)
                hints.AddPredictedDamage(new BitMask().WithBit(slot), b.Activation, AIHints.PredictedDamageType.Tankbuster);
            else
                hints.AddForbiddenZone(b.Shape, BaitOrigin(b), b.Rotation, b.Activation);
        }
    }
}

// Brawler: Attachment (no cast), then 6.2s later Single Buster (8y line on the tank) or Double Buster (16y, shared by everyone in it).
// The arms tell them apart ~0.8s after Attachment (mode attribute flags, as in A6N): F8 = one arm, F4+FC = both arms.
// A Double hit 5 players in the 12-09 GNB run and killed the WHM (one of two) in the split, so only the tanks take it:
// non-tanks leave the line, the off tank stacks behind the main tank.
// He turns to whoever he's targeting right before the hit, so the line follows his current target, not the one at Attachment (as in A6N).
// Nothing shows until the arms do; without them after 1.5s (older logs) it's treated like a Double.
class Attachment(BossModule module) : Components.CastCounterMulti(module, [AID.SingleBuster, AID.DoubleBuster])
{
    private enum Arms { Unknown, Single, Double }

    private static readonly AOEShapeRect _single = new(72.25f, 4f);
    private static readonly AOEShapeRect _double = new(72.25f, 8f);
    private const float StackHalfWidth = 2.5f;
    private Actor? _brawler;
    private bool _active;
    private DateTime _activation;
    private Arms _arms;

    // who the laser would hit, null while there's nothing to show
    private Actor? Target => _active && _brawler is { IsDeadOrDestroyed: false } brawler && (_arms != Arms.Unknown || _activation < WorldState.FutureTime(4.7f))
        ? WorldState.Actors.Find(brawler.TargetID) : null;

    private WDir Dir(Actor brawler, Actor tank) => (tank.Position - brawler.Position).Normalized();

    public override void OnActorModeAttributeFlags(Actor actor, uint flags)
    {
        if (actor != _brawler || !_active)
            return;
        _arms = flags switch
        {
            0xF8 => Arms.Single,
            0xF4 or 0xFC => Arms.Double,
            _ => _arms
        };
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (caster.OID != (uint)OID.Brawler)
            return;
        if (spell.Action.ID == (uint)AID.Attachment)
        {
            _brawler = caster;
            _active = true;
            _activation = WorldState.FutureTime(6.2f);
            _arms = Arms.Unknown;
        }
        else if (spell.Action.ID is (uint)AID.SingleBuster or (uint)AID.DoubleBuster)
        {
            _active = false;
            _arms = Arms.Unknown;
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_brawler is not { } brawler || Target is not { } tank)
            return;
        var dir = Angle.FromDirection(Dir(brawler, tank));
        if (_arms == Arms.Single)
        {
            if (actor == tank)
                hints.Add("One arm: Single Buster on you, face him away from the party", false);
            else
                hints.Add("One arm: get out of the laser line!", _single.Check(actor.Position, brawler.Position, dir));
            return;
        }
        var both = _arms == Arms.Double ? "Both arms: " : "";
        if (actor == tank)
            hints.Add($"{both}Laser on you: face him away from the party, the other tank stacks behind you", false);
        else if (actor.Role == Role.Tank)
            hints.Add($"{both}Stack behind the tank in the laser line!", !actor.Position.InRect(tank.Position, Dir(brawler, tank), 8f, 1f, StackHalfWidth));
        else
            hints.Add($"{both}Tanks only: get out of the laser line!", _double.Check(actor.Position, brawler.Position, dir));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_brawler is not { } brawler || Target is not { } tank)
            return;
        var dir = Angle.FromDirection(Dir(brawler, tank));
        if (_arms == Arms.Single)
        {
            if (actor == tank)
                hints.AddPredictedDamage(new BitMask().WithBit(slot), _activation, AIHints.PredictedDamageType.Tankbuster);
            else
                hints.AddForbiddenZone(_single.Distance(brawler.Position, dir), _activation);
        }
        else if (actor == tank || actor.Role == Role.Tank)
        {
            hints.AddPredictedDamage(new BitMask().WithBit(slot), _activation, AIHints.PredictedDamageType.Tankbuster);
            if (actor != tank)
                hints.AddForbiddenZone(ShapeDistance.InvertedRect(tank.Position, Dir(brawler, tank), 7f, 0.5f, StackHalfWidth), _activation);
        }
        else
        {
            hints.AddForbiddenZone(_double.Distance(brawler.Position, dir), _activation);
        }
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        if (_brawler is not { } brawler || Target is not { } tank || pc == tank)
            return;
        var dir = Angle.FromDirection(Dir(brawler, tank));
        if (_arms == Arms.Single)
            _single.Draw(Arena, brawler.Position, dir);
        else if (pc.Role == Role.Tank)
            Arena.ZoneRect(tank.Position, Dir(brawler, tank), 7f, 0.5f, StackHalfWidth, ArenaColor.SafeFromAOE);
        else
            _double.Draw(Arena, brawler.Position, dir);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (_brawler is not { } brawler || Target is not { } tank)
            return;
        (_arms == Arms.Single ? _single : _double).Outline(Arena, brawler.Position, Angle.FromDirection(Dir(brawler, tank)));
    }
}

// Vortexer: Ballistic Missile -> 2 Earth Missiles (5y at players, leave sludge: Sludge + Leaden) and Ice Missile on 2 players
// (6y, 5.2s after the icon, leaves an ice patch: Frostbite). Puddles live ~21s, then go inactive (event state 7) and vanish 3s later.
// Nonu's GNB took Sludge 3.9y and Frostbite 4.9y from puddle centres, so both are 6y (as in A6N).
class EarthMissile(BossModule module) : Components.StandardAOEs(module, AID.EarthMissile, 6f);
class Sludge(BossModule module) : Components.Voidzone(module, 6f, OID.SludgeVoidzone, a => a.EventState == 7);
class IcePatch(BossModule module) : Components.Voidzone(module, 6f, OID.IceVoidzone, a => a.EventState == 7);
class SuperCyclone(BossModule module) : Components.RaidwideCast(module, AID.SuperCyclone);
class SuperCycloneKnockback(BossModule module) : Components.KnockbackFromCastTarget(module, AID.SuperCyclone, 20f, stopAtWall: true);

// a Vortexer that dies after marking cancels the missiles (12-09 GNB: icons 0.6s before its death, no hit), so the spreads go with it;
// a marked tank holding a robot stays put and only keeps out of the other marker, everyone else steps away from them
class IceMissile(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.IceMissile, AID.IceMissile, 6f, 5.2f)
{
    public override void Update()
    {
        if (Spreads.Count > 0 && !Robots.AnyAlive(Module, (uint)OID.Vortexer))
            Spreads.Clear();
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var holding = Robots.All.SelectMany(Module.Enemies).Any(r => !r.IsDeadOrDestroyed && r.TargetID == actor.InstanceID);
        if (!holding || !IsSpreadTarget(actor))
        {
            base.AddAIHints(slot, actor, assignment, hints);
            return;
        }
        foreach (var s in ActiveSpreads.Where(s => s.Target != actor))
            hints.AddForbiddenZone(ShapeDistance.Circle(s.Target.Position, s.Radius), s.Activation);
    }
}

// Blaster: Mind Blast (no cast) 26.9-27.1s after it spawns, then 23.3s apart
class MindBlast(BossModule module) : Components.CastCounter(module, AID.MindBlast)
{
    private Actor? _blaster;
    private DateTime _next;

    private bool Due => _blaster is { IsDeadOrDestroyed: false } && _next != default && _next < WorldState.FutureTime(4f);

    public override void OnActorCreated(Actor actor)
    {
        // the split-phase Blaster only drops Steam Bombs and leaves after ~11s, so it never gets this far
        if (actor.OID == (uint)OID.Blaster)
        {
            _blaster = actor;
            _next = WorldState.FutureTime(27f);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _next = WorldState.FutureTime(23.3f);
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Due)
            hints.Add("Raidwide (Mind Blast)");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Due)
            hints.AddPredictedDamage(Raid.WithSlot().Mask(), _next > WorldState.CurrentTime ? _next : WorldState.FutureTime(0.5f));
    }
}

// Mirage: 4 marked players get a Blaster Mirage dropped on them 5.1s later (5y), each then charges a 5y wide line (Supercharge)
class Mirage(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Mirage, AID.Mirage, 5f, 5.1f)
{
    public override void Update()
    {
        if (Spreads.Count > 0 && !Robots.AnyAlive(Module, (uint)OID.Blaster))
            Spreads.Clear();
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Mirage)
            Spreads.Clear();
    }
}

class Supercharge(BossModule module) : Components.StandardAOEs(module, AID.Supercharge, new AOEShapeRect(72.25f, 2.5f));

// Swindler: the floor is a 4x4 grid of 12y panels around (0,0) (A6N's are 9.5y); the controller's timeline state raises one
// checkerboard colour (0x0010: row+column even, 0x0004: odd, 0x0001 flat again; row from the north, column from the west), ~3s
// before Height. Height (5s cast) gives Low Arithmeticks (stand high) or High Arithmeticks (stand low) for 8s, judged at the cast end.
// Matched against all 32 Height checks in the two kills. Magnetic Levitation is no use here, it lingers on players long after.
class Height(BossModule module) : Components.CastCounter(module, AID.Height)
{
    private const float Tile = 12f;
    private const float AIPad = 0.5f; // the whole tile counts (a player 0.4y from the edge passed), the AI just keeps a little in
    private int _raised = -1; // parity of raised tiles, -1 = flat
    private DateTime _resolve;

    private bool Active => _raised >= 0 && Robots.AnyAlive(Module, (uint)OID.Swindler);

    private static bool? NeedHigh(Actor actor) => actor.FindStatus((uint)SID.LowArithmeticks) != null ? true : actor.FindStatus((uint)SID.HighArithmeticks) != null ? false : null;

    private static WPos TileCenter(int r, int c) => new(-2 * Tile + (c + 0.5f) * Tile, -2 * Tile + (r + 0.5f) * Tile);

    private bool IsHigh(WPos p)
    {
        var c = Math.Clamp((int)MathF.Floor((p.X + 2 * Tile) / Tile), 0, 3);
        var r = Math.Clamp((int)MathF.Floor((p.Z + 2 * Tile) / Tile), 0, 3);
        return (r + c) % 2 == _raised;
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID == (uint)OID.Floor)
            _raised = (state >> 16) switch { 0x10 => 0, 0x04 => 1, _ => -1 };
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _resolve = Module.CastFinishAt(spell);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (!Active || NeedHigh(actor) is not bool high)
            return;
        var ok = IsHigh(actor.Position) == high;
        hints.Add(high ? ok ? "Stay on high ground" : "Go to high ground!" : ok ? "Stay on low ground" : "Go to low ground!", !ok);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (!Active || NeedHigh(actor) is not bool high)
            return;
        var activation = _resolve > WorldState.CurrentTime ? _resolve : WorldState.FutureTime(1);
        for (var r = 0; r < 4; ++r)
            for (var c = 0; c < 4; ++c)
                if (((r + c) % 2 == _raised) != high)
                    hints.AddForbiddenZone(ShapeDistance.Rect(TileCenter(r, c), new WDir(0, 1), Tile / 2 + AIPad, Tile / 2 + AIPad, Tile / 2 + AIPad), activation);
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        if (!Active || NeedHigh(pc) is not bool high)
            return;
        for (var r = 0; r < 4; ++r)
            for (var c = 0; c < 4; ++c)
            {
                var good = ((r + c) % 2 == _raised) == high;
                Arena.ZoneRect(TileCenter(r, c), new WDir(0, 1), Tile / 2, Tile / 2, Tile / 2, good ? ArenaColor.SafeFromAOE : ArenaColor.AOE);
            }
    }
}

// Enumeration (not seen in A8N logs yet, ported from A6N): the icon's orbs are how many players must stand in the 5y circle
// (64 = 2, 65 = 3, 66 = 4), resolving 5.1s later; live count: go in while it's short without me, stay out once it's full
class Enumeration(BossModule module) : Components.GenericStackSpread(module)
{
    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID is < (uint)IconID.Enumeration2 or > (uint)IconID.Enumeration4)
            return;
        var count = (int)(iconID - (uint)IconID.Enumeration2) + 2;
        Stacks.Add(new(actor, 5f, count, count, WorldState.FutureTime(5.1f)));
    }

    public override void Update()
    {
        if (Stacks.Count > 0 && !Robots.AnyAlive(Module, (uint)OID.Swindler))
            Stacks.Clear();
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Enumeration)
            Stacks.Clear();
    }

    private int OthersInside(Stack s, Actor actor) => Raid.WithoutSlot().Exclude(actor).InRadius(s.Target.Position, s.Radius).Count();

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var s in Stacks)
        {
            if (s.Target == actor)
                continue;
            if (OthersInside(s, actor) < s.MinSize)
                hints.AddForbiddenZone(ShapeDistance.InvertedCircle(s.Target.Position, s.Radius - 1.5f), s.Activation);
            else
                hints.AddForbiddenZone(ShapeDistance.Circle(s.Target.Position, s.Radius + 1f), s.Activation);
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        foreach (var s in ActiveStacks)
        {
            var others = OthersInside(s, actor);
            if (s.Target == actor)
            {
                hints.Add($"Stack on you {others + 1}/{s.MinSize}", others + 1 != s.MinSize);
                continue;
            }
            var inside = actor.Position.InCircle(s.Target.Position, s.Radius);
            if (others < s.MinSize)
                hints.Add($"Stack with {s.Target.Name} {others + (inside ? 1 : 0)}/{s.MinSize}", !inside);
            else
                hints.Add($"Stay away from {s.Target.Name} {others + (inside ? 1 : 0)}/{s.MinSize}", inside);
        }
    }
}

// split phase: Blaster drops 3 Steam Bombs on panel centres ~3s after it shows up, Minefield (5y) marks their spots; they stay ~26s
// and blow 12y (Mine) if set off, so they're drawn as 5y puddles their whole life (as in A6N)
class Minefield(BossModule module) : Components.StandardAOEs(module, AID.Minefield, 5f);
class SteamBomb(BossModule module) : Components.Voidzone(module, 5f, OID.SteamBomb, a => a.IsDead);
