namespace BossMod.Stormblood.Dungeon.D10HellsLid.D102Kamaitachi;

public enum OID : uint
{
    Boss = 0x20BD, // R4.200, x1
    Helper = 0x18D6, // R0.500, x62, Helper type
    TsumujiKaze = 0x20BE, // R1.200, x4
    Northerly = 0x20F1, // R0.600, x5
    Gale1 = 0x20F2, // R1.000, x4
    ReisenTatsunoko = 0x2103, // R2.450, x2
    ReisenApa = 0x2104, // R2.400, x2
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    Aero = 969, // TsumujiKaze->player, 1.0s cast, single-target
    WhippingWhittret = 10182, // Boss->player, no cast, single-target
    ThePatientBlade = 10183, // Boss->self, 5.0s cast, range 40+R 180-degree cone
    CirclingWinds = 10184, // Boss->self, 5.0s cast, range 10-20 donut
    RollingWinds = 10185, // Boss->self, 5.0s cast, range 80+R width 10 rect
    WhisperInTheWind = 10186, // Boss->self, 3.0s cast, single-target
    ReapersGale = 10187, // Boss->self, 5.0s cast, range 40+R circle
    LateHarvest = 10188, // Boss->location, no cast, width 10 rect charge
    Windage = 10189, // Northerly->self, no cast, range 4 circle
    Ability10319 = 10319, // Boss->location, no cast, ???
    ReapersGale1 = 10599, // Helper->self, 5.0s cast, range 45+R circle
}

public enum TetherID : uint
{
    Tether72 = 72, // Gale1->Gale1
}

class Aero(BossModule module) : Components.SingleTargetCast(module, AID.Aero);
class ThePatientBlade(BossModule module) : Components.StandardAOEs(module, AID.ThePatientBlade, new AOEShapeCone(44.2f, 90.Degrees()));
class CirclingWinds(BossModule module) : Components.StandardAOEs(module, AID.CirclingWinds, new AOEShapeDonut(10, 20));
class RollingWinds(BossModule module) : Components.StandardAOEs(module, AID.RollingWinds, new AOEShapeRect(84.2f, 5));
class ReapersGale(BossModule module) : Components.RaidwideCast(module, AID.ReapersGale);
class ReapersGale1(BossModule module) : Components.RaidwideCast(module, AID.ReapersGale1);

class TsumujiKazeAdds(BossModule module) : Components.Adds(module, (uint)OID.TsumujiKaze);

class D102KamaitachiStates : StateMachineBuilder
{
    public D102KamaitachiStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<TsumujiKazeAdds>()
            .ActivateOnEnter<Aero>()
            .ActivateOnEnter<ThePatientBlade>()
            .ActivateOnEnter<CirclingWinds>()
            .ActivateOnEnter<RollingWinds>()
            .ActivateOnEnter<ReapersGale>()
            .ActivateOnEnter<ReapersGale1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 284, NameID = 6995, Incomplete = true)]
public class D102Kamaitachi(ModuleInit init) : BossModule(init, new(59.1f, -122.2f), new ArenaBoundsCircle(21)); // TODO: arena from where players stood, not traced
