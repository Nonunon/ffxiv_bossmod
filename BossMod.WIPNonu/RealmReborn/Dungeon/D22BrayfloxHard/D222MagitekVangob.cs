namespace BossMod.RealmReborn.Dungeon.D22BrayfloxHard.D222MagitekVangob;

public enum OID : uint
{
    Boss = 0xAE9, // R3.500, x1
    Helper = 0x1B2, // R0.500, x14, one moves onto each ceruleum puddle and casts its explosion
    IlluminatiGlider = 0xAEA, // R0.700, add
    IlluminatiSoldier = 0xAEB, // R0.700, x1, untargetable, throws the ceruleum barrels
    Ceruleum = 0x1E909F, // R0.500, EventObj type, a puddle where a barrel landed
}

public enum AID : uint
{
    AutoAttack = 870, // IlluminatiGlider->player, no cast, single-target
    AutoAttack1 = 872, // Boss->player, no cast, single-target
    Career = 1918, // Boss->player, no cast, single-target, the rush ~7s after the crosshair icon
    BombToss = 1921, // IlluminatiGlider->location, 3.0s cast, range 6 circle
    NeedleBurst = 1924, // Boss->self, no cast, range 50 circle
    BarrelToss = 1926, // IlluminatiSoldier->location, no cast, range 1 circle, leaves a puddle
    CeruleumExplosion = 1927, // Helper->self, no cast, range 8 circle
    GliderRam = 1929, // IlluminatiGlider->self, no cast, range 2 circle
    CermetDrill = 1939, // Boss->self, no cast, range 6+R width 5 rect, at the tank
    DrillCannons = 1940, // Boss->self, 2.0s cast, range 30+R width 5 rect
    Oversurge = 2177, // Boss->self, 5.0s cast, range 1+R circle, sets off puddles it touches
}

public enum IconID : uint
{
    Career = 1, // player
}

class BombToss(BossModule module) : Components.StandardAOEs(module, AID.BombToss, 6);
class DrillCannons(BossModule module) : Components.StandardAOEs(module, AID.DrillCannons, new AOEShapeRect(33.5f, 2.5f));
class Oversurge(BossModule module) : Components.StandardAOEs(module, AID.Oversurge, 4.5f);
class Gliders(BossModule module) : Components.Adds(module, (uint)OID.IlluminatiGlider, 1);

// The Soldier keeps throwing ceruleum barrels; each leaves a puddle. Fire sets them off: in the 2026-11-29 run a Glider's Bomb
// Toss landed 9.7y from one puddle and four puddles exploded 0.85s later (8y each), a chain whose neighbours were 12.6-15y
// apart, including one only 4.6s old; puddles 22y+ away and one 0.7s old stayed. Oversurge (on the boss) should do the same,
// so the tank keeps the boss off the puddles. Drawn: the chain an Oversurge or Bomb Toss cast would set off (reach 8y past the
// blast, 16y between puddles, puddles older than 2s), from one explosion seen.
class Ceruleum(BossModule module) : Components.GenericAOEs(module, AID.CeruleumExplosion)
{
    private static readonly AOEShapeCircle _shape = new(8);
    private readonly List<(Actor puddle, DateTime spawn)> _puddles = [];
    private readonly List<(Actor caster, float radius)> _igniters = [];

    private IEnumerable<Actor> Ready => _puddles.Where(p => !p.puddle.IsDestroyed && p.spawn.AddSeconds(2) <= WorldState.CurrentTime).Select(p => p.puddle);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        var ready = Ready.ToList();
        var hit = new HashSet<Actor>();
        var activation = DateTime.MaxValue;
        foreach (var (c, r) in _igniters)
        {
            if (c.CastInfo == null)
                continue;
            var at = c.CastInfo.LocXZ;
            foreach (var p in ready.Where(p => p.Position.InCircle(at, r + 8)))
                hit.Add(p);
            activation = activation < Module.CastFinishAt(c.CastInfo, 1) ? activation : Module.CastFinishAt(c.CastInfo, 1);
        }
        for (var grew = hit.Count > 0; grew;)
        {
            grew = false;
            foreach (var p in ready.Where(p => !hit.Contains(p) && hit.Any(h => h.Position.InCircle(p.Position, 16))).ToList())
                grew = hit.Add(p);
        }
        foreach (var p in hit)
            yield return new(_shape, p.Position, default, activation);
    }

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.Ceruleum)
            _puddles.Add((actor, WorldState.CurrentTime));
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.Oversurge)
            _igniters.Add((caster, 4.5f));
        else if ((AID)spell.Action.ID == AID.BombToss)
            _igniters.Add((caster, 6));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.Oversurge or AID.BombToss)
            _igniters.RemoveAll(i => i.caster == caster);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _puddles.RemoveAll(p => p.puddle.Position.InCircle(caster.Position, 1));
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (actor.Role == Role.Tank && Ready.Any(p => p.Position.InCircle(Module.PrimaryActor.Position, 8)))
            hints.Add("Pull the boss off the ceruleum puddles", false);
    }
}

class Career(BossModule module) : BossComponent(module)
{
    private Actor? _target;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Career)
            _target = actor;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Career)
            _target = null;
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_target != null)
            hints.Add($"Career: the boss rushes {_target.Name}");
    }
}

class D222MagitekVangobStates : StateMachineBuilder
{
    public D222MagitekVangobStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Gliders>()
            .ActivateOnEnter<BombToss>()
            .ActivateOnEnter<DrillCannons>()
            .ActivateOnEnter<Oversurge>()
            .ActivateOnEnter<Ceruleum>()
            .ActivateOnEnter<Career>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 20, NameID = 2549, Incomplete = true)]
public class D222MagitekVangob(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the room, closed at its west side
    private static readonly WPos ArenaCenter = new(-10.5f, -162.5f);
    private static readonly ArenaBoundsCustom ArenaShape = new(34, new([new RelPolygonWithHoles([new(-22.84f, -22.74f), new(-16.37f, -23.24f), new(-14.59f, -24.01f), new(-10.35f, -23.74f), new(-7.37f, -22f), new(-6.04f, -22f), new(-3.3f, -22.5f), new(-2.07f, -22.5f), new(-0.24f, -23.02f), new(2.07f, -22.25f), new(3.37f, -22.25f), new(4.25f, -21.81f), new(4.25f, -20.8f), new(6.36f, -20.99f), new(8.35f, -21.99f), new(10.53f, -22.26f), new(12.86f, -21.68f), new(15.23f, -16.4f), new(15.44f, -15.12f), new(16.17f, -14.89f), new(16.35f, -14.14f), new(16.79f, -14.29f), new(18.2f, -13.58f), new(18.7f, -10.55f), new(20.59f, -9.37f), new(21.34f, -8.37f), new(23.17f, -7.33f), new(23.76f, -5.29f), new(23.25f, -1.24f), new(23.51f, 1.83f), new(19.18f, 12.77f), new(16.92f, 15.27f), new(15.09f, 18.15f), new(10.77f, 19.92f), new(7.98f, 22.21f), new(1.06f, 24f), new(-0.64f, 24f), new(-2.53f, 22.81f), new(-4.19f, 23.65f), new(-5.79f, 21f), new(-7.25f, 21f), new(-9.59f, 17.87f), new(-11.4f, 16.84f), new(-12.22f, 14.68f), new(-13.2f, 12.97f), new(-14.9f, 9.07f), new(-16.71f, 7.79f), new(-17.22f, 4.91f), new(-17.72f, 3.94f), new(-18.44f, 1.5f), new(-20.23f, -0.29f), new(-22.6f, -0.82f), new(-23.68f, -3.25f)])]));
}
