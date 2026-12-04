namespace BossMod.RealmReborn.Dungeon.D31AmdaporKeepHard.D311Anchag;

public enum OID : uint
{
    Boss = 0xD60, // R2.520, x2
    Anchag = 0xD25, // R0.500, x7 (helper; one deals Yggr from near the middle)
    ForebodingStatue = 0xD61, // R2.070, x4, at x -139.9/-110.0, z +-12.2
}

public enum AID : uint
{
    AutoAttack = 3164, // Boss->players, no cast, range 8+R ?-degree cone
    Geirrothr = 3165, // Boss->self, no cast, range 6+R ?-degree cone
    HallOfSorrow = 3166, // Boss->location, 3.0s cast, range 8 circle
    Valfodr = 3167, // Boss->player, 3.0s cast, width 6 rect charge
    Yggr = 3168, // Anchag->player/D61, no cast, single-target
}

public enum IconID : uint
{
    Icon15 = 15, // player
}

public enum TetherID : uint
{
    Tether30 = 30, // Boss->D61/player
}

class HallOfSorrow(BossModule module) : Components.StandardAOEs(module, AID.HallOfSorrow, 8);

// The statues are the only cover from Yggr, so they have to last: never attack them (the AI's autoattacks broke one on 2026-12-03)
// and keep Hall of Sorrow (8y on a player's spot) and Valfodr off them by staying 10y out (8 plus their 2.07 hitbox), except the
// player hiding from Yggr. Wiki: tank him in the middle, others stand between two statues.
class Statues(BossModule module) : BossComponent(module)
{
    private const float KeepAway = 10;

    public IEnumerable<Actor> Live => Module.Enemies(OID.ForebodingStatue).Where(s => !s.IsDeadOrDestroyed);

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var hiding = Module.FindComponent<Yggr>()?.Target == actor;
        foreach (var s in Live)
        {
            hints.SetPriority(s, AIHints.Enemy.PriorityForbidden);
            if (!hiding)
                hints.AddForbiddenZone(ShapeDistance.Circle(s.Position, KeepAway), WorldState.FutureTime(5));
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc) => Arena.Actors(Live, ArenaColor.Object, true);
}

// Valfodr: a 6y-wide charge at a player that lands where they stand when the 3s cast ends, so it follows them (2026-12-03: cast aimed
// at [-142.4,-19.5], hit at [-125.5,-19.6]). Wiki: the target closes in on him, away from the statues, which the charge destroys.
class Valfodr(BossModule module) : Components.GenericAOEs(module, AID.Valfodr)
{
    private Actor? _caster;
    private Actor? _target;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_caster == null || _target == null || _target == actor)
            yield break;
        var dir = _target.Position - _caster.Position;
        yield return new(new AOEShapeRect(dir.Length() + 1, 3), _caster.Position, Angle.FromDirection(dir), Module.CastFinishAt(_caster.CastInfo));
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_target == actor)
            hints.Add("Charge on you: close in on Anchag, away from the statues!", false);
        else
            base.AddHints(slot, actor, hints);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_caster != null && _target == actor)
            hints.GoalZones.Add(AIHints.GoalProximity(_caster.Position, 4, 5));
        else
            base.AddAIHints(slot, actor, assignment, hints);
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
        {
            _caster = caster;
            _target = WorldState.Actors.Find(spell.TargetID);
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _caster = _target = null;
    }
}

// Icon 15 marks a player; ~6.2s later Anchag tethers (30) whatever blocks his line of sight to them, a statue or the player, and
// Yggr ticks on it every ~0.95s for 3-6s (Vulnerability Up 202 and 629 stacks on a player, wiki: deadly at full length). The
// tether flips back and forth as the player crosses the edge of the statue's shadow seen from Anchag (8 degrees off, 2026-06-08
// BMR log), so the marked player hides behind a statue from him. Shadows use a 1.6y radius, a bit under the statue's 2.07. Each tick
// the statue soaks takes a sixth of its HP (2026-12-03), so until the tether lands only statues with at least half the HP of the
// healthiest one count.
class Yggr(BossModule module) : Components.GenericLineOfSightAOE(module, AID.Yggr, 60, false)
{
    private Actor? _target;
    private DateTime _start;

    public Actor? Target => _target;
    private bool _tethered;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Icon15)
        {
            _target = actor;
            _start = WorldState.CurrentTime;
            _tethered = false;
        }
    }

    public override void Update()
    {
        if (_target != null)
        {
            var tethered = Module.PrimaryActor.Tether.ID == (uint)TetherID.Tether30;
            _tethered |= tethered;
            if (_target.IsDead || _tethered && !tethered || WorldState.CurrentTime > _start.AddSeconds(15))
                _target = null;
        }
        IgnoredPlayers = _target != null ? ~BitMask.Build(Raid.FindSlot(_target.InstanceID)) : default;
        if (_target != null)
        {
            var statues = Module.Enemies(OID.ForebodingStatue).Where(s => !s.IsDeadOrDestroyed && s.HPMP.CurHP > 0).ToList();
            var best = statues.Count > 0 ? statues.Max(s => s.HPMP.CurHP) : 0;
            Modify(Module.PrimaryActor.Position, statues.Where(s => _tethered || s.HPMP.CurHP * 2 >= best).Select(s => (s.Position, 1.6f)), _start.AddSeconds(6.2f));
        }
        else if (Origin != null)
            Modify(null, []);
    }
}

class D311AnchagStates : StateMachineBuilder
{
    public D311AnchagStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Statues>()
            .ActivateOnEnter<HallOfSorrow>()
            .ActivateOnEnter<Valfodr>()
            .ActivateOnEnter<Yggr>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 29, NameID = 3272, Incomplete = true)]
public class D311Anchag(ModuleInit init) : BossModule(init, new(-124f, 0f), new ArenaBoundsSquare(20)); // walls at x -144/-104 and z +-20 (Nonu's unsynced walk reached 19.5 on every side; the navmesh's extra 2y on the west isn't walkable)
