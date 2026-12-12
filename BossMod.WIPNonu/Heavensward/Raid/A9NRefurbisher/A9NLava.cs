namespace BossMod.Heavensward.Raid.A9NRefurbisher;

enum Corner { NW, NE, SW, SE }

// Lava: each corner is a 20x20 square (EventRanges in the layout, meeting at the middle) with two event objects. The first one runs it:
// marked with the slow animation it erupts 45.0s later, with the fast one (Full-metal Faust phase) 18.1s later, and it stays hot ~10.7s.
// Until it erupts the corner does nothing at all, and that's where the robots have to die: anything in it burns, so Stockpile can't eat it.
// Every Burns in three logs (12) falls inside the hot windows. Order: NE, SW, then NW NE SW SE in the Faust phase, then SE.
class Lava(BossModule module) : Components.GenericAOEs(module, default, "Get out of the lava!")
{
    private const float HotFor = 10.7f;
    private const float ShowFor = 5f; // crossing a whole corner takes 3.3s
    private static readonly AOEShapeRect _shape = new(10, 10, 10);
    private readonly DateTime[] _erupt = new DateTime[4]; // default = quiet, past = hot

    public static WPos Center(Corner c) => A9NRefurbisher.ArenaCenter + 10 * Dir(c);
    public static WPos Deep(Corner c) => A9NRefurbisher.ArenaCenter + 14 * Dir(c); // robots stop short of whoever they chase
    public static Corner At(WPos p) => p.Z < A9NRefurbisher.ArenaCenter.Z ? p.X < A9NRefurbisher.ArenaCenter.X ? Corner.NW : Corner.NE : p.X < A9NRefurbisher.ArenaCenter.X ? Corner.SW : Corner.SE;

    private static WDir Dir(Corner c) => c switch
    {
        Corner.NW => new(-1, -1),
        Corner.NE => new(1, -1),
        Corner.SW => new(-1, 1),
        _ => new(1, 1)
    };

    // the corner that erupts next, with the seconds left
    public (Corner Corner, float In)? Next
    {
        get
        {
            (Corner, float)? res = null;
            var best = float.MaxValue;
            for (var i = 0; i < 4; ++i)
            {
                var left = In((Corner)i);
                if (left > 0 && left < best)
                {
                    best = left;
                    res = ((Corner)i, left);
                }
            }
            return res;
        }
    }

    public bool WillErupt(Corner c) => In(c) > 0;

    public bool HotAt(Corner c, DateTime t) => _erupt[(int)c] != default && t > _erupt[(int)c].AddSeconds(-0.5f) && t < _erupt[(int)c].AddSeconds(HotFor + 0.5f);

    private float In(Corner c) => _erupt[(int)c] == default ? -1 : (float)(_erupt[(int)c] - WorldState.CurrentTime).TotalSeconds;

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID != (uint)OID.Floor)
            return;
        Corner? corner = actor.LayoutID switch
        {
            0x62E2E0 => Corner.NW,
            0x62E2DA => Corner.NE,
            0x62E2E1 => Corner.SW,
            0x62E2DE => Corner.SE,
            _ => null // the arrows (second object per corner), the boss's pit and the doors
        };
        if (corner is not { } c)
            return;
        _erupt[(int)c] = state switch
        {
            0x00400080 => WorldState.FutureTime(45.0f), // slow
            0x01000200 => WorldState.FutureTime(30.0f),
            0x04000800 => WorldState.FutureTime(15.0f),
            0x04002000 => WorldState.FutureTime(18.0f), // fast
            0x00040008 => WorldState.CurrentTime, // erupts
            0x00010001 or 0x00010002 => default, // over
            _ => _erupt[(int)c]
        };
    }

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        for (var i = 0; i < 4; ++i)
            if (_erupt[i] != default && _erupt[i] < WorldState.FutureTime(ShowFor))
                yield return new(_shape, Center((Corner)i), default, _erupt[i]);
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Next is { } n)
            hints.Add($"Next lava: {n.Corner} in {n.In:f0}s");
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        // marked corners are still fine to stand in, so they only get an outline
        for (var i = 0; i < 4; ++i)
            if (_erupt[i] > WorldState.FutureTime(ShowFor))
                _shape.Outline(Arena, Center((Corner)i), default, Next?.Corner == (Corner)i ? ArenaColor.Danger : ArenaColor.Object);
    }
}

// Power Generators: one set down next to dead robots bursts 2.9s later (6y, ~1000) and brings back every robot it touches, even ones
// already killed once. The revived robots chase whoever set it down (tether 17).
class EnergyDischarge(BossModule module) : Components.GenericAOEs(module, AID.EnergyDischarge)
{
    public const float Radius = 6;
    private static readonly AOEShapeCircle _shape = new(Radius);
    private readonly List<(Actor Generator, DateTime Activation)> _placed = [];

    // also true for the moment between the burst and the robots getting up
    public bool Covers(Actor robot) => _placed.Any(p => p.Activation > WorldState.FutureTime(-1.5f) && robot.Position.InCircle(p.Generator.Position, Radius + robot.HitboxRadius));

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _placed.Where(p => p.Activation > WorldState.CurrentTime).Select(p => new AOEInstance(_shape, p.Generator.Position, default, p.Activation));

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.PowerGenerator)
            _placed.Add((actor, WorldState.FutureTime(2.9f)));
    }

    public override void OnActorDestroyed(Actor actor) => _placed.RemoveAll(p => p.Generator == actor);

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            var i = _placed.FindIndex(p => p.Generator == caster);
            if (i >= 0)
                _placed[i] = (caster, WorldState.CurrentTime);
        }
    }
}

// Stockpile starts right as the lava erupts (0.5s later) and eats every dead robot still on the floor, which rebuilds him or makes him
// stronger. So each set has to end up in the marked corner: revive whatever lies outside it, let it chase its tethered player in there,
// and kill it there before the eruption (a robot still alive in lava explodes on the raid). Robots that already lie in the corner
// burn by themselves and are best left alone.
// Sets seen: Gobtank NE + Panzer Doll NW (lava NE), 3 Vangobs NW (lava SW), Faust, 2 Gobtanks NE (lava SE).
class Robots(BossModule module) : BossComponent(module)
{
    private const float TurnLength = 4; // how long each player in the fetch order gets before the next one goes too
    private const float FetchUntil = 20; // later than this there's no time left to revive, kite and kill
    private static readonly uint[] _oids = [(uint)OID.PanzerDollScrap, (uint)OID.GobtankScrap, (uint)OID.VangobScrap];
    private readonly Lava? _lava = module.FindComponent<Lava>();
    private readonly EnergyDischarge? _discharge = module.FindComponent<EnergyDischarge>();
    private DateTime _strandedSince;

    public IEnumerable<Actor> All => _oids.SelectMany(Module.Enemies).Where(r => !r.IsDestroyed);
    private IEnumerable<Actor> Alive => All.Where(r => r.IsTargetable && !r.IsDead && r.HPMP.CurHP > 0);

    // the corner this set has to burn in; the fast lava of the Faust phase has no robots
    public Corner? BurnIn => All.Any() ? _lava?.Next?.Corner : null;

    public static bool IsAlive(Actor r) => r.IsTargetable && !r.IsDead && r.HPMP.CurHP > 0;

    // lying outside the marked corner: Stockpile eats these
    private IEnumerable<Actor> Stranded => BurnIn is { } c ? All.Where(r => !IsAlive(r) && Lava.At(r.Position) != c && _discharge?.Covers(r) != true) : [];

    private WPos? SetDownSpot(Actor carrier)
    {
        if (Stranded.MinBy(r => (r.Position - carrier.Position).LengthSq()) is not { } nearest)
            return null;
        var sum = new WDir();
        var count = 0;
        foreach (var r in Stranded.Where(r => r.Position.InCircle(nearest.Position, 8)))
        {
            sum += r.Position - nearest.Position;
            ++count;
        }
        return nearest.Position + sum / count;
    }

    private bool IsChased(Actor actor) => Alive.Any(r => r.Tether.Target == actor.InstanceID);

    private IEnumerable<Actor> Generators => Module.Enemies(OID.PowerGeneratorObj).Where(g => g.IsTargetable && !g.IsDestroyed);

    // Fetching takes you out of range and the robots go for whoever revives them, so it goes to whoever loses the least by it: healers
    // first, then the tank the boss isn't on, then dps as a last resort (xan, for level 60). Within a role the one nearest a generator.
    // Each gets a few seconds before the next one in line goes too, since the others may not be running this module.
    private static int FetchRank(Actor actor, Actor boss) => actor.Role switch
    {
        Role.Healer => 0,
        Role.Tank => boss.TargetID == actor.InstanceID ? -1 : 1,
        _ => 2
    };

    private bool CanFetch(Actor p) => !p.IsDead && p.FindStatus(SID.Transporting) == null && !IsChased(p)
        && FetchRank(p, Module.PrimaryActor) >= 0 && !Module.Enemies(OID.FullMetalFaust).Any(f => IsAlive(f) && f.TargetID == p.InstanceID);

    private bool MyTurnToFetch(Actor actor)
    {
        if (_strandedSince == default || _lava?.Next is not { } next || next.In < FetchUntil || !CanFetch(actor)
            || Raid.WithoutSlot().Any(p => p.FindStatus(SID.Transporting) != null) || !Generators.Any())
            return false;
        float Dist(Actor p) => Generators.Min(g => (g.Position - p.Position).LengthSq());
        var order = Raid.WithoutSlot().Where(CanFetch).OrderBy(p => FetchRank(p, Module.PrimaryActor)).ThenBy(Dist).ToList();
        var place = order.IndexOf(actor);
        return place >= 0 && WorldState.CurrentTime >= _strandedSince.AddSeconds(place * TurnLength);
    }

    public override void Update()
    {
        if (!Stranded.Any())
            _strandedSince = default;
        else if (_strandedSince == default)
            _strandedSince = WorldState.CurrentTime;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (BurnIn is not { } corner)
            return;
        if (actor.FindStatus(SID.Transporting) != null && SetDownSpot(actor) != null)
            hints.Add("Put the generator down by the dead robots!", false);
        else if (IsChased(actor))
            hints.Add($"Robots chase you: take them to the {corner} corner!", Alive.Any(r => r.Tether.Target == actor.InstanceID && Lava.At(r.Position) != corner));
        else if (MyTurnToFetch(actor))
            hints.Add("Fetch a generator for the dead robots!", false);
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (BurnIn is not { } corner)
            return;
        if (Alive.Any())
            hints.Add($"Kill the robots in the {corner} corner before it erupts");
        else if (Stranded.Any())
            hints.Add($"Revive the robots outside {corner} with a generator");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (BurnIn is not { } corner || _lava?.Next is not { } next)
            return;

        if (actor.FindStatus(SID.Transporting) != null)
        {
            if (SetDownSpot(actor) is { } spot)
            {
                hints.GoalZones.Add(AIHints.GoalProximity(spot, 40, 100));
                if (actor.Position.InCircle(spot, 2.5f))
                    hints.ActionsToExecute.Push(ActionDefinitions.IDGeneralSetDown, actor, ActionQueue.Priority.High);
            }
            return;
        }

        if (IsChased(actor))
        {
            if (next.In > 6)
                hints.GoalZones.Add(AIHints.GoalProximity(Lava.Deep(corner), 40, 100));
            return;
        }

        // a hit makes the carrier drop it for good
        if (MyTurnToFetch(actor))
            hints.InteractWithTarget = Generators.MinBy(g => (g.Position - actor.Position).LengthSq());
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (BurnIn is not { } corner)
            return;
        foreach (var r in All.Where(r => !IsAlive(r)))
            Arena.Actor(r, Lava.At(r.Position) == corner ? ArenaColor.PlayerGeneric : ArenaColor.Danger, true);
        if (Stranded.Any())
            Arena.Actors(Generators, ArenaColor.Object, true);
        if (pc.FindStatus(SID.Transporting) != null && SetDownSpot(pc) is { } spot)
            Arena.AddCircle(spot, 2, ArenaColor.Safe);
        if (IsChased(pc))
            Arena.AddCircle(Lava.Deep(corner), 2, ArenaColor.Safe);
    }
}

// Full-metal Faust can be hit once Panzer Vor is out, and Stockpile starts 62.6s after that. Eaten, he's a wipe; alive in lava, he's a
// wipe. So he has to die early enough, in a corner that hasn't had its lava yet. SE goes last, 3s into Stockpile, and burns his corpse in time.
class FullMetalFaust(BossModule module) : BossComponent(module)
{
    private const Corner Last = Corner.SE;
    private readonly Lava? _lava = module.FindComponent<Lava>();
    private DateTime _stockpile;

    private Actor? Faust => Module.Enemies(OID.FullMetalFaust).FirstOrDefault(Robots.IsAlive);

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.PanzerVor)
            _stockpile = WorldState.FutureTime(62.6f);
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Faust != null && _stockpile != default)
            hints.Add($"Kill Faust in the {Last} corner, {Math.Max(0, (_stockpile - WorldState.CurrentTime).TotalSeconds):f0}s left!");
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Faust is not { } faust || faust.TargetID != actor.InstanceID)
            return;
        if (_lava?.Next is { } next && next.In < 8 && Lava.At(faust.Position) == next.Corner && next.Corner != Last)
            hints.Add($"Get Faust out of {next.Corner}, the lava wipes!");
        else
            hints.Add($"Faust is on you: hold him in the {Last} corner", Lava.At(faust.Position) != Last);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Faust is { } faust && faust.TargetID == actor.InstanceID && actor.Role == Role.Tank)
            hints.GoalZones.Add(AIHints.GoalProximity(Lava.Deep(Last), 40, 100));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (Faust is { } faust && faust.TargetID == pc.InstanceID)
            Arena.AddCircle(Lava.Deep(Last), 2, ArenaColor.Safe);
    }
}
