namespace BossMod.RealmReborn.Dungeon.D05Totorak.D051CoeurlONineTails;

public enum OID : uint
{
    Boss = 0x10E, // R1.600, x2
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    AcidMist = 1014, // Boss->self, no cast, range 6+R circle
}

public enum SID : uint
{
    Poison = 2089, // Boss->player, extra=0x0, 15s, from Acid Mist
}

class D051CoeurlONineTailsStates : StateMachineBuilder
{
    public D051CoeurlONineTailsStates(BossModule module) : base(module)
    {
        // Acid Mist (instant 7.6y circle every ~6.3s) deals no damage, only Poison; melee can't avoid it and ranged stay out anyway
        TrivialPhase();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1, NameID = 442, Incomplete = true)]
public class D051CoeurlONineTails(ModuleInit init) : BossModule(init, Room(init.Primary).Center, Room(init.Primary).Bounds)
{
    // Coeurl O' Nine Tails is fought twice per run, in two rooms; both shapes are vnavmesh floor (inflated 0.5y) clipped to
    // the chamber. Players stayed within 12y of the boss in every logged pull once in.
    // outline hand-edited in Arena Workbench (2026-11-29), 50 points
    private static readonly WPos NorthCenter = new(-112.2f, 112.7f);
    private static readonly ArenaBoundsCustom NorthRoom = new(17, new([new RelPolygonWithHoles([new(2.84f, -13.97f), new(4.7f, -14.29f), new(4.7f, -12.68f), new(6.17f, -11.46f), new(6.43f, -9.13f), new(6.72f, -8.7f), new(8.07f, -8.7f), new(10.36f, -7.55f), new(10.61f, -6.76f), new(12.11f, -5.7f), new(13.51f, -5.7f), new(13.76f, -5.2f), new(14.5f, -5.2f), new(14.93f, 4.26f), new(13.9f, 5.29f), new(13.38f, 7.39f), new(9.51f, 9.45f), new(6.74f, 12.73f), new(5.61f, 13.11f), new(4.59f, 12.34f), new(4.01f, 12.49f), new(2.2f, 15.2f), new(2.2f, 11.75f), new(1.75f, 11.3f), new(1.23f, 11.3f), new(1.25f, 11.43f), new(-0.01f, 11.74f), new(-0.52f, 12.43f), new(-0.19f, 15.17f), new(-2.3f, 14.11f), new(-2.3f, 12.69f), new(-2.74f, 12.58f), new(-2.5f, 14.04f), new(-3.89f, 14.96f), new(-8.12f, 9.93f), new(-9.75f, 8.76f), new(-12.39f, 8.24f), new(-14.19f, 4.62f), new(-14.97f, 4.05f), new(-14.53f, -5.7f), new(-13.05f, -7.39f), new(-13.05f, -8.37f), new(-11.43f, -10.53f), new(-9.56f, -12.4f), new(-7.53f, -12.91f), new(-5.34f, -14.83f), new(-4.39f, -14.2f), new(-2.07f, -14.2f), new(-1.58f, -14.92f), new(1.36f, -15.22f)])]));
    // outline hand-edited in Arena Workbench (2026-11-29), 54 points
    private static readonly WPos SouthCenter = new(-80.3f, -48f);
    private static readonly ArenaBoundsCustom SouthRoom = new(18, new([new RelPolygonWithHoles([new(0.11f, -14.29f), new(1.71f, -14.53f), new(5.5f, -11.23f), new(8.11f, -11.01f), new(8.9f, -12.56f), new(12.01f, -9.75f), new(12.26f, -8.2f), new(13.19f, -6.98f), new(11.8f, -5.32f), new(11.8f, -4.19f), new(13.03f, -2.75f), new(14.19f, -2.75f), new(14.44f, -1.75f), new(14.3f, 1.83f), new(14.3f, 2.86f), new(13.31f, 3.18f), new(12.3f, 4.2f), new(12.3f, 5.31f), new(11.3f, 5.81f), new(11.3f, 7.06f), new(10.8f, 7.31f), new(10.8f, 8.04f), new(11.59f, 8.83f), new(11.26f, 10.75f), new(8.54f, 13.21f), new(6.35f, 13.69f), new(5.08f, 15.75f), new(-4.7f, 15.75f), new(-4.7f, 14.7f), new(-5.68f, 13.71f), new(-7.64f, 13.39f), new(-6.84f, 11.39f), new(-6.41f, 11.17f), new(-6.23f, 9.74f), new(-7.65f, 8.8f), new(-7.87f, 7.66f), new(-9.02f, 7.37f), new(-8.76f, 5.83f), new(-9.69f, 6.02f), new(-11.3f, 5.55f), new(-11.45f, 5.7f), new(-11.45f, 6.94f), new(-12.97f, 6.44f), new(-14.43f, 4.96f), new(-14.18f, -4.98f), new(-12.01f, -7.4f), new(-10.52f, -8.14f), new(-9.17f, -9.96f), new(-8.64f, -12.34f), new(-5.52f, -13.89f), new(-4.5f, -15.26f), new(-3.5f, -14.25f), new(-2.38f, -14.25f), new(-0.49f, -15.82f)])]));

    private static (WPos Center, ArenaBoundsCustom Bounds) Room(Actor primary) => primary.Position.Z > 30 ? (NorthCenter, NorthRoom) : (SouthCenter, SouthRoom);
}
