namespace BossMod.Stormblood.Dungeon.D11FractalContinuumHard.D111Motherbit;

public enum OID : uint
{
    Boss = 0x20C6, // R2.700, x2
    Actor113E = 0x113E, // R0.500, x2
    Motherbit = 0x18D6, // R0.500, x42
    PrototypeBit = 0x20C7, // R1.200, x10
    Actor1E8536 = 0x1E8536, // R2.000, x2, EventObj type
    Shortcut = 0x1E873C, // R0.500, x2, EventObj type
    Actor1E91C1 = 0x1E91C1, // R0.500, x1, EventObj type
    Actor1EA1A1 = 0x1EA1A1, // R2.000, x25, EventObj type
    TornNavigatorsLogPage = 0x1EA944, // R0.500, x2, EventObj type
}

public enum AID : uint
{
    AutoAttack = 10147, // Boss->player, no cast, single-target
    ElectrochemicalTransfer = 10148, // Boss->self, 3.0s cast, range 30 circle
    CitadelBuster = 10149, // Boss->self, 8.0s cast, range 20+R width 8 rect
    AllaganGravity = 10150, // Boss->location, 3.0s cast, range 6 circle
    FalseGravity = 10151, // Motherbit->location, no cast, range 5 circle
    DiffractiveLaser = 10152, // PrototypeBit->self, 2.5s cast, range 45+R width 4 rect
    DiffractiveLaser1 = 10153, // PrototypeBit->self, 8.0s cast, range 45+R width 4 rect
    AetherochemicalLaser = 10154, // PrototypeBit->player, no cast, single-target
    Ability10155 = 10155, // PrototypeBit->location, no cast, ???
    Hypercurrent = 10156, // Motherbit->player, no cast, single-target
}

public enum TetherID : uint
{
    Tether60 = 60, // PrototypeBit->PrototypeBit
    Tether73 = 73, // PrototypeBit->Boss
}

class ElectrochemicalTransfer(BossModule module) : Components.RaidwideCast(module, AID.ElectrochemicalTransfer);
class CitadelBuster(BossModule module) : Components.StandardAOEs(module, AID.CitadelBuster, new AOEShapeRect(22.7f, 4));
class AllaganGravity(BossModule module) : Components.StandardAOEs(module, AID.AllaganGravity, 6);
class DiffractiveLaser(BossModule module) : Components.StandardAOEs(module, AID.DiffractiveLaser, new AOEShapeRect(46.2f, 2));
class DiffractiveLaser1(BossModule module) : Components.StandardAOEs(module, AID.DiffractiveLaser1, new AOEShapeRect(46.2f, 2));

class D111MotherbitStates : StateMachineBuilder
{
    public D111MotherbitStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ElectrochemicalTransfer>()
            .ActivateOnEnter<CitadelBuster>()
            .ActivateOnEnter<AllaganGravity>()
            .ActivateOnEnter<DiffractiveLaser>()
            .ActivateOnEnter<DiffractiveLaser1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 285, NameID = 7056, Incomplete = true)]
public class D111Motherbit(ModuleInit init) : BossModule(init, new(-0.2f, -345.6f), new ArenaBoundsCircle(12)); // TODO: arena from where players stood, not traced
