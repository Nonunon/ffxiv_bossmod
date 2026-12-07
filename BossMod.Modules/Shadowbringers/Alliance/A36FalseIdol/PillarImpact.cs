namespace BossMod.Shadowbringers.Alliance.A36FalseIdol;

class ShockwaveCircle(BossModule module) : Components.StandardAOEs(module, AID.ShockwaveCircle, 7);

// two pillars rise in opposite corners and knock everyone back 35y one after the other;
// standing just outside the first pillar, facing the second, throws you next to the second one, and its knockback throws you back
class Shockwave(BossModule module) : Components.KnockbackFromCastTarget(module, AID.Shockwave, 35)
{
    private readonly List<Actor> _pillars = [];
    private readonly List<WPos> _landed = [];
    private Actor? _firstPillar;
    private WPos? _safeSpot;
    private DateTime _firstActivation;

    private const float SafeDistance = 8.5f;
    private const float SafeRadius = 1;

    // the second knockback is only evaluated once the first resolves; before that the safe spot covers both
    public override IEnumerable<Source> Sources(int slot, Actor actor) => base.Sources(slot, actor).Take(1);

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.Pillar)
            _pillars.Add(actor);
    }

    public override void OnActorDestroyed(Actor actor)
    {
        if ((OID)actor.OID == OID.Pillar)
            _pillars.Remove(actor);
    }

    // both pillars appear together, the one that rises first fires first
    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if ((OID)actor.OID == OID.Pillar && state == 0x00010002 && _firstPillar == null && NumCasts == 0)
        {
            _firstPillar = actor;
            _firstActivation = WorldState.FutureTime(10.5f);
            if (_pillars.Find(p => p != actor) is { } second)
                _safeSpot = actor.Position + SafeDistance * (second.Position - actor.Position).Normalized();
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        switch ((AID)spell.Action.ID)
        {
            case AID.Shockwave:
                _safeSpot = null;
                break;
            case AID.ShockwaveCircle:
                _landed.Add(caster.Position);
                break;
            case AID.Towerfall:
                _firstPillar = null;
                _landed.Clear();
                _safeSpot = null;
                NumCasts = 0;
                break;
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (_safeSpot is { } spot && !IsImmune(slot, _firstActivation))
            hints.Add("Stand next to the first pillar, facing the second!", !actor.Position.InCircle(spot, SafeRadius));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (_safeSpot is { } spot && !IsImmune(slot, _firstActivation))
            hints.AddForbiddenZone(ShapeDistance.InvertedCircle(spot, SafeRadius), _firstActivation);
        foreach (var p in _landed)
            hints.TemporaryObstacles.Add(ShapeDistance.Circle(p, 7.5f));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        base.DrawArenaForeground(pcSlot, pc);
        if (_safeSpot is { } spot)
            Arena.AddCircle(spot, SafeRadius, ArenaColor.Safe);
    }
}

// the fallen pillars sweep a line along their facing; the direction is known from the moment they rise
class Towerfall(BossModule module) : Components.GenericAOEs(module, AID.Towerfall)
{
    private readonly List<Actor> _pillars = [];
    private readonly List<AOEInstance> _aoes = [];

    private static readonly AOEShapeRect _shape = new(70, 7);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if ((OID)actor.OID == OID.Pillar && state == 0x00010002)
            _pillars.Add(actor);
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.TowerfallCast)
        {
            foreach (var p in _pillars)
                _aoes.Add(new(_shape, p.Position, p.Rotation, Module.CastFinishAt(spell, 9.5f)));
            _pillars.Clear();
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            NumCasts++;
            _aoes.Clear();
        }
    }
}
