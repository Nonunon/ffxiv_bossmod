namespace BossMod.RealmReborn.Dungeon.D12AurumValeRework.D121Locksmith;

public enum OID : uint
{
    Locksmith = 0x4B0C, // R4.0
    MorbolFruit1 = 0x1E8ED9, // R0.5
    MorbolFruit2 = 0x1E8ED7, // R0.5
    MorbolFruit3 = 0x1E8ED8, // R0.5
    MorbolFruit4 = 0x1E878A // R0.5
}

public enum AID : uint
{
    AutoAttack = 1350, // Locksmith->player, no cast, single-target

    HundredLashings = 45742, // Locksmith->player, 5.0s cast, single-target
    GoldRush = 45214, // Locksmith->self, no cast, range 80+R circle
    GoldDust = 45741 // Locksmith->location, 3.5s cast, range 8 circle
}

public enum SID : uint
{
    GoldLung = 302 // Boss->player, extra=0x1/0x2/0x3/0x4
}

class HundredLashings(BossModule module) : Components.SingleTargetDelayableCast(module, AID.HundredLashings);

class GoldDust(BossModule module) : Components.StandardAOEs(module, AID.GoldDust, 8f);

class MorbolFruit(BossModule module) : MorbolFruitCleanse(module, (uint)SID.GoldLung, [(uint)OID.MorbolFruit1, (uint)OID.MorbolFruit2, (uint)OID.MorbolFruit3, (uint)OID.MorbolFruit4], "Gold Lung");

class D121LocksmithStates : StateMachineBuilder
{
    public D121LocksmithStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HundredLashings>()
            .ActivateOnEnter<GoldDust>()
            .ActivateOnEnter<MorbolFruit>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.Locksmith, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 5, NameID = 1534, Incomplete = true)]
public class D121Locksmith(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    private static readonly WPos ArenaCenter = new(36.69f, 6f);
    private static readonly WDir[] Floor = [new(3.02f, -40.89f), new(8.65f, -40.07f), new(8.2f, -38.25f), new(5.51f, -38.25f), new(4.25f, -36.98f), new(1.7f, -37.23f), new(0.02f, -35.97f), new(-0.18f, -34.52f), new(0f, -33.6f), new(1.63f, -32.91f), new(3.3f, -30.75f), new(6.87f, -30.75f), new(7.14f, -30.19f), new(9.81f, -29.66f), new(9.81f, -28.8f), new(10.2f, -28.61f), new(11.19f, -26.11f), new(12.63f, -25.4f), new(15.33f, -22.18f), new(18.31f, -21.38f), new(18.31f, -20.5f), new(20.95f, -18.58f), new(21.91f, -16.65f), new(23.02f, -16.29f), new(22.26f, -14.78f), new(21.31f, -12.16f), new(21.31f, -9.75f), new(21.52f, -8.23f), new(23.29f, -6.46f), new(24.32f, -6.25f), new(25.57f, -6.46f), new(27.31f, -8.21f), new(29.52f, -8.7f), new(31.54f, -11.16f), new(31.27f, -15f), new(32.61f, -15f), new(33.31f, -15.7f), new(33.31f, -16.73f), new(34.78f, -17.95f), new(34.51f, -19.84f), new(35.66f, -20.22f), new(37.06f, -17.53f), new(38.6f, -13.81f), new(39.77f, -9.96f), new(40.56f, -6.02f), new(40.95f, -2.01f), new(40.97f, 1.39f), new(40.69f, 1.25f), new(39.67f, 1.25f), new(39.61f, 1.41f), new(39.86f, 1.8f), new(40.94f, 2.01f), new(40.69f, 5.02f), new(39.62f, 10.51f), new(39.28f, 10.17f), new(36.66f, 9.13f), new(36.14f, 7.58f), new(34.9f, 6.75f), new(33.85f, 6.75f), new(32.89f, 5.78f), new(31.16f, 6.07f), new(30.84f, 4.48f), new(30.03f, 3.67f), new(29.23f, 3.27f), new(27.8f, 3.56f), new(26.47f, 1.17f), new(24.29f, 0.51f), new(22.29f, 0.96f), new(20.54f, 3.18f), new(20.28f, 5.82f), new(19.94f, 5.99f), new(20.36f, 7.02f), new(19.93f, 7.88f), new(15.4f, 9.89f), new(13.84f, 12.5f), new(13.01f, 12.5f), new(11.56f, 13.95f), new(11.56f, 14.75f), new(10.61f, 15.46f), new(10.92f, 17f), new(9.06f, 17f), new(8.56f, 17.66f), new(8.56f, 19.03f), new(7.27f, 19.8f), new(7.08f, 21.32f), new(8.52f, 22.75f), new(7.59f, 23.66f), new(8.09f, 26.36f), new(7.39f, 27.41f), new(3.14f, 28.91f), new(2.35f, 30.08f), new(2.98f, 32.16f), new(4.89f, 33.25f), new(4.36f, 35.37f), new(1.71f, 33.3f), new(-1.76f, 34.37f), new(-2.32f, 32.67f), new(-3.96f, 32.26f), new(-6.45f, 32.76f), new(-7.29f, 32.55f), new(-8.02f, 33.29f), new(-9.59f, 33.01f), new(-11.05f, 33.85f), new(-11.88f, 35.5f), new(-13.3f, 35.5f), new(-13.76f, 34.11f), new(-11.94f, 32.29f), new(-11.94f, 31.35f), new(-12.6f, 31.14f), new(-13.07f, 29.5f), new(-13.61f, 29.5f), new(-14.62f, 28.73f), new(-17.19f, 28.45f), new(-17.19f, 26.8f), new(-17.92f, 26.44f), new(-16.19f, 23.84f), new(-16.19f, 22.08f), new(-16.36f, 21.4f), new(-21.75f, 20.2f), new(-23.3f, 17.71f), new(-22.23f, 16.38f), new(-22.95f, 13.77f), new(-21.69f, 7.71f), new(-21.95f, 2.8f), new(-20.44f, 1.29f), new(-20.44f, -1.11f), new(-18.88f, -1.62f), new(-18.65f, -3.06f), new(-17.44f, -3.78f), new(-17.44f, -4.64f), new(-15.44f, -5.14f), new(-15.44f, -5.88f), new(-15.86f, -6.72f), new(-14.59f, -7.35f), new(-14.19f, -8.54f), new(-14.41f, -11.18f), new(-14.89f, -11.42f), new(-15.2f, -13.25f), new(-14.69f, -16.5f), new(-14.92f, -19.46f), new(-17.33f, -21f), new(-18.71f, -21f), new(-19.96f, -22.88f), new(-19.64f, -25.13f), new(-18.02f, -25.66f), new(-17.44f, -26.64f), new(-17.44f, -27.56f), new(-18.73f, -29.07f), new(-19.69f, -29.39f), new(-19.69f, -31.64f), new(-14.31f, -32.92f), new(-13.73f, -34.48f), new(-15.11f, -37.72f), new(-15.39f, -37.99f), new(-12.86f, -38.93f), new(-8.98f, -40f), new(-5.02f, -40.69f), new(-1.01f, -40.99f)];
    // the north door is one barrier: BMR draws it as two edges with a 2y step between, which left a 0.01y sliver uncut
    private static readonly (WDir A, WDir B, WDir Out)[] Barriers = [(new(-16.31f, -32.29f), new(1.62f, -32.38f), new(-0.01f, -1f)), (new(22.25f, -7.21f), new(22.52f, 0.58f), new(1f, -0.03f)), (new(-11.44f, 27.65f), new(-14.8f, 28.06f), new(0.12f, 0.99f))];
    private static readonly ArenaBoundsCustom ArenaShape = AurumValeArena.Build(41, Floor, Barriers);
}
