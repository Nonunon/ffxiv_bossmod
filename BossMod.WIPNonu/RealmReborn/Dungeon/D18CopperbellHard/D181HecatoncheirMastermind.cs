namespace BossMod.RealmReborn.Dungeon.D18CopperbellHard.D181HecatoncheirMastermind;

public enum OID : uint
{
    Boss = 0x947, // R1.900, x1
    SprigganMiner = 0x929, // R0.600, x22
    MiningDross = 0x948, // R0.500, x3
    MiningDross1 = 0x949, // R0.500, x3
    MiningDross2 = 0x94A, // R0.500, x3
    Flambeau = 0x94B, // R0.600, x3
    HecatoncheirRockvaulter = 0x94C, // R1.710, x2
    SprigganMiner1 = 0x955, // R0.600, x10
    BrawnyMiner = 0x97A, // R0.500, x1
    StrandedMiner = 0x97B, // R0.500, x1
    StrandedMiner1 = 0x97C, // R0.500, x1
    StrandedMiner2 = 0x97D, // R0.500, x1
    Actor1E8FE0 = 0x1E8FE0, // R2.000, x2, EventObj type
    Actor1E8FEB = 0x1E8FEB, // R2.000, x2, EventObj type
    Actor1E8FEC = 0x1E8FEC, // R2.000, x2, EventObj type
}

public enum AID : uint
{
    Overpower = 720, // HecatoncheirRockvaulter->self, 2.5s cast, range 6+R 90-degree cone
    FluidSpread = 725, // MiningDross->player, no cast, single-target
    FluidSpread1 = 726, // MiningDross1->player, no cast, single-target
    AutoAttack = 870, // HecatoncheirRockvaulter->player, no cast, single-target
    AutoAttack1 = 872, // MiningDross/MiningDross1/MiningDross2/Flambeau->player, no cast, single-target
    Blizzard = 967, // Boss->player, 1.0s cast, single-target
    GrandSlam = 989, // Boss->self, no cast, range 6+R ?-degree cone
    DarkFireIII = 1679, // Boss->location, 3.5s cast, range 5 circle
    SelfDestruct = 1680, // Flambeau->self, 10.0s cast, range 20 circle
}

class Overpower(BossModule module) : Components.StandardAOEs(module, AID.Overpower, new AOEShapeCone(7.71f, 45.Degrees()));
class DarkFireIII(BossModule module) : Components.StandardAOEs(module, AID.DarkFireIII, 5);
// a 20y blast on a 10s cast: kill the flambeau instead of running from it
class SelfDestruct(BossModule module) : Components.CastHint(module, AID.SelfDestruct, "Kill the Flambeau!", true);
class Flambeau(BossModule module) : Components.Adds(module, (uint)OID.Flambeau, 1);

class D181HecatoncheirMastermindStates : StateMachineBuilder
{
    public D181HecatoncheirMastermindStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Overpower>()
            .ActivateOnEnter<DarkFireIII>()
            .ActivateOnEnter<SelfDestruct>()
            .ActivateOnEnter<Flambeau>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 18, NameID = 2282, Incomplete = true)]
public class D181HecatoncheirMastermind(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // the fight runs along a winding bridge: vnavmesh floor, closed at its two ends just past where players stood in 4 logs
    private static readonly WPos ArenaCenter = new(78.7f, -69.9f);
    private static readonly WDir[] Floor = [new(-13.71f, -28.31f), new(-13.41f, -24.35f), new(-14.7f, -24.35f), new(-14.7f, -24.1f), new(-11.31f, -24.1f), new(-11.06f, -23.1f), new(-4.84f, -23.1f), new(-4.59f, -24.1f), new(-1.46f, -24.1f), new(-1.2f, -14.69f), new(-0.02f, -11.87f), new(1.08f, -10.77f), new(3.39f, -9.85f), new(13.36f, -9.85f), new(13.61f, -9.35f), new(15.6f, -9.35f), new(16.8f, -10.56f), new(16.8f, -2.04f), new(15.76f, 2.11f), new(13.9f, 4.77f), new(10.98f, 6.63f), new(4.73f, 7.62f), new(1.67f, 9.74f), new(0.8f, 11.27f), new(0.8f, 14.73f), new(-0.51f, 18.67f), new(-4.19f, 22.35f), new(-8.39f, 23.4f), new(-11.95f, 23.4f), new(-13.2f, 23.57f), new(-13.2f, 28.73f), new(-13.63f, 30.01f), new(-12.43f, 31.21f), new(-12.71f, 34.29f), new(-12.85f, 34.57f), new(-14.9f, 33.57f), new(-18.11f, 31.61f), new(-16.51f, 30.01f), new(-16.95f, 28.73f), new(-16.95f, 20.75f), new(-16.22f, 19.65f), new(-7.32f, 19.65f), new(-4.99f, 18.48f), new(-3.18f, 16.44f), new(-2.69f, 11.79f), new(-1.38f, 8.13f), new(1.26f, 5.48f), new(4.68f, 3.91f), new(8.91f, 3.65f), new(10.75f, 2.73f), new(12.6f, 0.66f), new(13.29f, -1.89f), new(13.07f, -6.35f), new(3.71f, -6.35f), new(-0.98f, -8.17f), new(-2.61f, -9.8f), new(-4.45f, -13.21f), new(-4.68f, -19.37f), new(-11.06f, -19.6f), new(-11.31f, -18.6f), new(-14.33f, -18.6f), new(-15.86f, -17.84f), new(-18.16f, -18.08f), new(-19.53f, -17.75f), new(-19.77f, -18.5f), new(-20.2f, -18.29f), new(-20.2f, -17.54f), new(-18.97f, -16.1f), new(-16.31f, -16.1f), new(-15.86f, -17.45f), new(-14.39f, -18.19f), new(-14.72f, -13.32f), new(-15.91f, -12.52f), new(-17.45f, -13.29f), new(-17.45f, -14.11f), new(-18.32f, -14.81f), new(-22.34f, -13.95f), new(-21.98f, -15.72f), new(-23.18f, -17.13f), new(-24.52f, -17.32f), new(-24.67f, -17.17f), new(-24.38f, -14.85f), new(-27.13f, -14.85f), new(-29.03f, -14.21f), new(-27.5f, -16.74f), new(-25.46f, -19.5f), new(-23.15f, -22.05f), new(-20.6f, -24.36f), new(-17.84f, -26.4f), new(-13.99f, -28.62f)];
    private static readonly (WDir A, WDir B, WDir Out)[] Exits = [(new(-14.1f, -30.1f), new(-14.1f, -12.1f), new(-1f, 0f)), (new(-20.7f, 24.1f), new(-8.7f, 24.1f), new(0f, 1f))];
    private static readonly ArenaBoundsCustom ArenaShape = NavArena.Build(31, Floor, Exits, new(9.5f, 4.1f));
}
