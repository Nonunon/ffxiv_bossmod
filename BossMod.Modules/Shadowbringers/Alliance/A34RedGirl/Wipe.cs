namespace BossMod.Shadowbringers.Alliance.A34RedGirl;

class Wipe(BossModule module) : Components.GenericAOEs(module)
{
    class Meteor(Actor caster, Shade shade)
    {
        public Actor Caster = caster;
        public Shade Shade = shade;
        public RelSimplifiedComplexPolygon? Shadow;
    }

    private readonly List<Meteor> _meteors = [];
    private readonly Barrier _barriers = module.FindComponent<Barrier>()!;
    private bool _risky;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        // drawing double meteors makes minimap hard to decode during the Point mechanic
        if (!_risky)
            yield break;

        foreach (var m in _meteors)
            if (m.Shadow != null)
                yield return new(new AOEShapeCustom(m.Shadow), m.Caster.Position, default, Activation: Module.CastFinishAt(m.Caster.CastInfo));
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        var color = (AID)spell.Action.ID switch
        {
            AID.WipeWhite => Shade.White,
            AID.WipeBlack => Shade.Black,
            _ => default
        };
        if (color != default)
        {
            _meteors.Add(new(caster, color));
            UpdateWalls();
        }
    }

    public override void OnMapEffect(byte index, uint state)
    {
        if (index - 0x1D is >= 0 and < 28)
            UpdateWalls();
    }

    private void UpdateWalls()
    {
        if (_meteors.Count == 1)
            _risky = _barriers.NumBarriers < 12;
        else if (_meteors.Count == 2)
            _risky = !(Module.FindComponent<Point>()?.Active ?? true);

        // not a true line of sight: each barrier only covers a strip of its own width straight behind it (away from the meteor);
        // checked against 10 casts in 4 logs, a sight-line fan missed 12 hits and flagged 26 safe players, the strips 8 and 4
        foreach (var m in _meteors)
        {
            var safe = new PolygonClipper.Operand();
            foreach (var block in _barriers.BarrierPositions.Where(b => b.Shade == m.Shade))
            {
                var away = block.Orientation.OrthoL();
                if (away.Dot(block.Center - m.Caster.Position) < 0)
                    away = -away;
                safe.AddContour(CurveApprox.Rect(block.Center + away * 30 - m.Caster.Position, away, 3, 30));
            }
            var all = new PolygonClipper.Operand(CurveApprox.Rect(Arena.Center - m.Caster.Position, new WDir(40, 0), new WDir(0, 40)));
            m.Shadow = Arena.Bounds.Clipper.Difference(all, safe, Clipper2Lib.FillRule.NonZero);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.WipeWhite or AID.WipeBlack)
        {
            _meteors.RemoveAll(m => m.Caster == caster);
            if (_meteors.Count == 0)
                _risky = false;
        }
    }
}
