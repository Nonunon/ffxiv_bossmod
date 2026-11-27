namespace BossMod.RealmReborn.Dungeon.D12AurumValeRework;

// The boss rooms are our own vnavmesh floor trace, cut only where the room closes in game: the entrance and exit barriers,
// taken from the straight edges of BMR's traced outline that have floor past them (see NavArena).
public static class AurumValeArena
{
    public static ArenaBoundsCustom Build(float radius, WDir[] floor, (WDir A, WDir B, WDir Out)[] barriers) => NavArena.Build(radius, floor, barriers);
}
