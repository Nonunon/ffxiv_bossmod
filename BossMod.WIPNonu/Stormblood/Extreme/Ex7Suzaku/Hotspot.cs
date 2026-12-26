namespace BossMod.Stormblood.Extreme.Ex7Suzaku;

// a phantom circles the arena clockwise at a steady pace, and every song it passes sets off that song's quarter 6s later
class Hotspot(BossModule module) : Components.GenericAOEs(module, AID.Hotspot)
{
    private readonly List<(Angle Rotation, DateTime Activation)> _quarters = [];
    private Angle _start;
    private DateTime _tethered;

    private const float DegreesPerSecond = 9.4f;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        // the second one is only drawn, stepping over right after the first goes off is the way to do it
        for (var i = Math.Min(_quarters.Count, 2) - 1; i >= 0; --i)
            yield return new(new AOEShapeCone(21, 45.Degrees()), Module.Center, _quarters[i].Rotation, _quarters[i].Activation, i == 0 ? ArenaColor.Danger : ArenaColor.AOE, i == 0);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        // only a second between hits, so wait next to the borders
        if (_quarters.Count > 1 && _quarters[0].Activation < WorldState.FutureTime(3) && _quarters[1].Activation < _quarters[0].Activation.AddSeconds(2))
            hints.AddForbiddenZone(ShapeDistance.Cross(Module.Center, default, 20, 2).Inverted(), _quarters[0].Activation);
    }

    public override void OnActorCreated(Actor actor)
    {
        if (_tethered != default)
            AddSong(actor);
    }

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if ((OID)source.OID != OID.Phantom || tether.ID != (uint)TetherID.PayThePiper)
            return;

        _quarters.Clear();
        _start = Angle.FromDirection(source.Position - Module.Center);
        _tethered = WorldState.CurrentTime;
        foreach (var song in WorldState.Actors.Where(a => !a.IsDeadOrDestroyed))
            AddSong(song);
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if ((OID)source.OID == OID.Phantom)
            _tethered = default;
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.Hotspot or AID.HotspotEnrage && !_quarters.Any(q => q.Rotation.AlmostEqual(spell.Rotation, 0.1f)))
            _quarters.Insert(0, (spell.Rotation, Module.CastFinishAt(spell)));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.Hotspot or AID.HotspotEnrage)
        {
            ++NumCasts;
            var index = _quarters.FindIndex(q => q.Rotation.AlmostEqual(spell.Rotation, 0.1f));
            if (index >= 0)
                _quarters.RemoveAt(index);
        }
    }

    private void AddSong(Actor song)
    {
        Angle? rotation = (OID)song.OID switch
        {
            OID.SongOfDurance => -135.Degrees(),
            OID.SongOfFire => 135.Degrees(),
            OID.SongOfSorrow => 45.Degrees(),
            OID.SongOfOblivion => -45.Degrees(),
            _ => null
        };
        if (rotation == null)
            return;

        var delta = (_start - Angle.FromDirection(song.Position - Module.Center)).Normalized().Deg;
        if (delta < 0)
            delta += 360;
        var activation = _tethered.AddSeconds(5.9f + delta / DegreesPerSecond);
        // the last set shows up while the phantom is on its second lap
        if (activation < WorldState.CurrentTime)
            activation = activation.AddSeconds(360 / DegreesPerSecond);
        _quarters.Add((rotation.Value, activation));
        _quarters.SortBy(q => q.Activation);
    }
}
