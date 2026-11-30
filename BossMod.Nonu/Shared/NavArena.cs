namespace BossMod;

// Arena from a vnavmesh floor trace (harness --bounds, inflated 0.5y to the wall), closed at the room's exits: a 12y strip
// past each barrier line is removed (1y wider at each end so neighbouring cuts overlap), and only the piece holding the
// keep point (relative to the arena centre) stays, so the corridors beyond the cuts drop off.
public static class NavArena
{
    public static ArenaBoundsCustom Build(float radius, WDir[] floor, (WDir A, WDir B, WDir Out)[] barriers, WDir keep = default)
    {
        var cuts = new PolygonClipper.Operand();
        foreach (var (a, b, n) in barriers)
        {
            var along = (b - a).Normalized();
            var a2 = a - along - n * 0.05f;
            var b2 = b + along - n * 0.05f;
            cuts.AddContour([a2, b2, b2 + n * 12, a2 + n * 12]);
        }
        var room = new PolygonClipper().Difference(new(floor), cuts, Clipper2Lib.FillRule.NonZero);
        return new(radius, new([.. room.Parts.Where(p => p.Contains(keep))]));
    }
}
