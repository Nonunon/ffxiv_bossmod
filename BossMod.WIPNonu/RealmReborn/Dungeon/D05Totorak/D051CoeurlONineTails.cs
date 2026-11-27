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
    private static readonly WPos NorthCenter = new(-111, 112.7f);
    private static readonly ArenaBoundsCustom NorthRoom = new(18, new([new RelPolygonWithHoles([new(1.64f, -13.97f), new(3.5f, -14.29f), new(3.5f, -12.68f), new(4.97f, -11.46f), new(5.23f, -9.13f), new(5.52f, -8.7f), new(6.87f, -8.7f), new(9.16f, -7.55f), new(9.41f, -6.76f), new(10.91f, -5.7f), new(12.31f, -5.7f), new(12.56f, -5.2f), new(13.3f, -5.2f), new(13.83f, -5.74f), new(15.5f, -5.45f), new(17.11f, -5.58f), new(17.56f, -3.94f), new(17.91f, -1.76f), new(18f, 0f), new(17.67f, 3.39f), new(15.75f, 3.97f), new(15.75f, 1.65f), new(15.25f, 1.65f), new(15.25f, 3.96f), new(13.73f, 4.26f), new(12.7f, 5.29f), new(12.18f, 7.39f), new(8.31f, 9.45f), new(5.54f, 12.73f), new(4.41f, 13.11f), new(3.39f, 12.34f), new(2.81f, 12.49f), new(1f, 15.2f), new(1f, 11.75f), new(0.55f, 11.3f), new(0.03f, 11.3f), new(0.05f, 11.43f), new(-1.21f, 11.74f), new(-1.72f, 12.43f), new(-1.39f, 15.17f), new(-3.5f, 14.11f), new(-3.5f, 12.69f), new(-3.94f, 12.58f), new(-3.7f, 14.04f), new(-5.09f, 14.96f), new(-9.32f, 9.93f), new(-10.95f, 8.76f), new(-13.59f, 8.24f), new(-15.39f, 4.62f), new(-16.17f, 4.05f), new(-17.53f, 4.05f), new(-17.98f, 0.88f), new(-17.81f, -2.64f), new(-17.07f, -5.69f), new(-15.73f, -5.7f), new(-14.25f, -7.39f), new(-14.25f, -8.37f), new(-12.63f, -10.53f), new(-10.76f, -12.4f), new(-8.73f, -12.91f), new(-6.54f, -14.83f), new(-5.59f, -14.2f), new(-3.27f, -14.2f), new(-2.78f, -14.92f), new(0.16f, -15.22f)])]));
    private static readonly WPos SouthCenter = new(-85, -48);
    private static readonly ArenaBoundsCustom SouthRoom = new(22, new([new RelPolygonWithHoles([new(4.81f, -14.29f), new(6.41f, -14.53f), new(10.2f, -11.23f), new(12.81f, -11.01f), new(13.6f, -12.56f), new(16.71f, -9.75f), new(16.96f, -8.2f), new(17.89f, -6.98f), new(16.5f, -5.32f), new(16.5f, -4.19f), new(17.73f, -2.75f), new(18.89f, -2.75f), new(19.14f, -1.75f), new(20.5f, -1.91f), new(20.5f, -3.3f), new(21.76f, -3.17f), new(21.94f, -1.62f), new(21.97f, 1.08f), new(21.79f, 2.98f), new(20.5f, 3.48f), new(20.5f, 1.83f), new(19.75f, 1.53f), new(19f, 1.83f), new(19f, 2.86f), new(18.01f, 3.18f), new(17f, 4.2f), new(17f, 5.31f), new(16f, 5.81f), new(16f, 7.06f), new(15.5f, 7.31f), new(15.5f, 8.04f), new(16.29f, 8.83f), new(15.96f, 10.75f), new(13.24f, 13.21f), new(11.05f, 13.69f), new(9.78f, 15.75f), new(0f, 15.75f), new(0f, 14.7f), new(-0.98f, 13.71f), new(-2.94f, 13.39f), new(-2.14f, 11.39f), new(-1.71f, 11.17f), new(-1.53f, 9.74f), new(-2.95f, 8.8f), new(-3.17f, 7.66f), new(-4.32f, 7.37f), new(-4.06f, 5.83f), new(-4.99f, 6.02f), new(-6.6f, 5.55f), new(-6.75f, 5.7f), new(-6.75f, 6.94f), new(-8.27f, 6.44f), new(-9.73f, 4.96f), new(-12.29f, 4.5f), new(-14.77f, 4.5f), new(-17.74f, 4.25f), new(-21.51f, 4.61f), new(-21.94f, 1.62f), new(-21.97f, -1.08f), new(-21.76f, -3.23f), new(-21.34f, -5.35f), new(-20.53f, -7.92f), new(-19.75f, -9.69f), new(-19.75f, -7.91f), new(-17.89f, -5.12f), new(-15.61f, -3.75f), new(-14.82f, -3.75f), new(-11.86f, -4.74f), new(-9.48f, -4.98f), new(-7.31f, -7.4f), new(-5.82f, -8.14f), new(-4.47f, -9.96f), new(-3.94f, -12.34f), new(-0.82f, -13.89f), new(0.2f, -15.26f), new(1.2f, -14.25f), new(2.32f, -14.25f), new(4.21f, -15.82f)])]));

    private static (WPos Center, ArenaBoundsCustom Bounds) Room(Actor primary) => primary.Position.Z > 30 ? (NorthCenter, NorthRoom) : (SouthCenter, SouthRoom);
}
