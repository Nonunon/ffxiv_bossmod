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
public class D181HecatoncheirMastermind(ModuleInit init) : BossModule(init, new(80.3f, -67.2f), new ArenaBoundsCircle(24)); // TODO: arena from where players stood, the room looks longer north-south
