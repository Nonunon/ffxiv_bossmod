namespace BossMod.RealmReborn.Dungeon.D12AurumValeRework;

// The boss rooms are our own vnavmesh floor trace (inflated 0.5y to the wall), cut only where the room closes in game: the
// entrance and exit barriers, taken from the straight edges of BMR's traced outline that have floor past them. A 12y strip
// past each barrier is removed, and only the piece holding the room centre is kept, so the corridors drop off.
public static class AurumValeArena
{
    public static ArenaBoundsCustom Build(float radius, WDir[] floor, (WDir A, WDir B, WDir Out)[] barriers)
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
        return new(radius, new([.. room.Parts.Where(p => p.Contains(default))]));
    }
}
