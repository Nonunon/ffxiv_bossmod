namespace BossMod.Stormblood.Extreme.Ex7Suzaku;

class MesmerizingMelody(BossModule module) : Components.KnockbackFromCastTarget(module, AID.MesmerizingMelody, 11, kind: Components.Knockback.Kind.TowardsOrigin);

class RuthlessRefrain(BossModule module) : Components.KnockbackFromCastTarget(module, AID.RuthlessRefrain, 11)
{
    private readonly IncandescentInterlude _towers = module.FindComponent<IncandescentInterlude>()!;

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (Casters.Count == 0 || _towers.Towers.Count == 0)
            return;

        // fly into a tower, or between two of them with a spread marker
        var offset = _towers.Marked[slot] ? 0.Degrees() : 45.Degrees();
        for (var i = 0; i < 4; ++i)
            hints.AddForbiddenZone(ShapeDistance.Cone(Module.Center, 20, offset + i * 90.Degrees(), 33.Degrees()), Module.CastFinishAt(Casters[0].CastInfo));
    }
}

// go off just before Rekindle, nobody with a marker survives one
class IncandescentInterlude(BossModule module) : Components.GenericTowers(module, AID.Burn)
{
    public BitMask Marked;

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.Towers)
            Towers.Add(new(actor.Position, 4, 1, 2, activation: WorldState.FutureTime(9.7f)));
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Spreadmarker && Towers.Count > 0 && Raid.TryFindSlot(actor, out var slot))
        {
            Marked.Set(slot);
            foreach (ref var t in Towers.AsSpan())
                t.ForbiddenSoakers.Set(slot);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.Burn or AID.Immolate)
        {
            ++NumCasts;
            Towers.Clear();
            Marked.Reset();
        }
    }
}

// everyone marches 24y towards their own pyre, over the edge or into the hole if they start in the wrong place
class PayThePiper(BossModule module) : Components.Knockback(module, ignoreImmunes: true)
{
    private readonly Dictionary<ulong, (Angle Direction, DateTime Activation)> _marches = [];

    public override IEnumerable<Source> Sources(int slot, Actor actor)
    {
        if (_marches.TryGetValue(actor.InstanceID, out var march))
            yield return new(actor.Position, 24, march.Activation, Direction: march.Direction, Kind: Kind.DirForward);
    }

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        Angle? direction = (OID)source.OID switch
        {
            OID.NorthernPyre => 180.Degrees(),
            OID.EasternPyre => 90.Degrees(),
            OID.SouthernPyre => default(Angle),
            OID.WesternPyre => -90.Degrees(),
            _ => null
        };
        if (direction is { } d)
            _marches[tether.Target] = (d, WorldState.FutureTime(10.3f));
    }

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        base.OnStatusGain(actor, status);
        if ((SID)status.ID == SID.PayingThePiper)
            _marches.Remove(actor.InstanceID);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (_marches.TryGetValue(actor.InstanceID, out var march) && actor.Position.InRect(Module.Center, -march.Direction.ToDirection(), 20, 0, 4))
            hints.Add("About to walk into the hole!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (_marches.TryGetValue(actor.InstanceID, out var march))
            hints.AddForbiddenZone(ShapeDistance.Rect(Module.Center, -march.Direction.ToDirection(), 20, 0, 4.5f), march.Activation);
    }
}
