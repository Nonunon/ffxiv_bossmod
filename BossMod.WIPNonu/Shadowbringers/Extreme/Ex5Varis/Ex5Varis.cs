namespace BossMod.Shadowbringers.Extreme.Ex5Varis;

public enum OID : uint
{
    Boss = 0x2D45, // R3.400, x2
    Helper = 0x233C, // R0.500, x35, Helper type
    PhantomVaris = 0x2D46, // R3.400, x8
    TerminusEst = 0x2D48, // R1.000, x6
    IgnisEst = 0x2D49, // R1.000, x2
    VentusEst = 0x2D4A, // R1.000, x1
    Bladesblood = 0x2D4B, // R2.000, x3
    MagitekTurretI = 0x2D4C, // R0.600, x1
    MagitekTurretII = 0x2D4D, // R0.600, x1
    Exit = 0x1E850B, // R0.500, x2, EventObj type
    Actor1EA1A1 = 0x1EA1A1, // R2.000, x2, EventObj type
    BladesPulse = 0x1EAFAC, // R2.000, x2, EventObj type
    BladesPulse1 = 0x1EAFAF, // R2.000, x2, EventObj type
}

public enum AID : uint
{
    TerminusEst = 19635, // PhantomVaris->self, no cast, single-target
    TerminusEst1 = 19636, // TerminusEst->self, 5.0s cast, range 50 width 8 rect
    IgnisEst = 19637, // Boss->self, 3.0s cast, range 5 width 8 rect
    IgnisEst1 = 19638, // IgnisEst->self, 5.0s cast, range 50 width 8 rect
    IgnisEst2 = 19653, // Helper->self, 5.0s cast, range 10 circle
    VentusEst = 19654, // Boss->self, 3.0s cast, range 5 width 8 rect
    VentusEst1 = 19655, // VentusEst->self, 5.0s cast, range 50 width 8 rect
    VentusEst2 = 19656, // Helper->self, 5.0s cast, range ?-40 donut
    FestinaLente = 19657, // Boss->player, no cast, range 6 circle
    Altius = 19658, // Boss->self, 6.0s cast, range 60 circle
    VivereMilitareEst = 19660, // Boss->self, 5.0s cast, single-target
    VivereMilitareEst1 = 19661, // Bladesblood->self, 60.0s cast, single-target
    Shockwave = 19662, // Helper->self, no cast, range 60 circle
    VivereMilitareEst2 = 19663, // Bladesblood->self, no cast, range 60 circle
    VivereMilitareEst3 = 19664, // Bladesblood->self, no cast, range 60 circle
    VivereMilitareEst4 = 19665, // Bladesblood->self, no cast, range 60 circle
    AleaIactaEst = 19666, // Boss->self, 4.0s cast, range 50 ?-degree cone
    AleaIactaEst1 = 19667, // Helper->self, 5.2s cast, range 50 ?-degree cone
    AleaIactaEst2 = 19668, // Helper->self, 5.6s cast, range 50 ?-degree cone
    AleaIactaEst3 = 19669, // Helper->self, 6.0s cast, range 50 ?-degree cone
    AleaIactaEst4 = 19670, // Helper->self, 8.7s cast, range 50 ?-degree cone
    ElectrifiedGunshield = 19671, // Boss->self, 5.0s cast, single-target
    LoadedGunshield = 19672, // Boss->self, 5.0s cast, single-target
    ReinforcedGunshield = 19673, // Boss->self, 5.0s cast, single-target
    MagitekShock = 19674, // Boss->self, no cast, range 60 circle
    MagitekShielding = 19676, // Boss->self, no cast, single-target
    Repay = 19677, // Helper->player, no cast, single-target
    MagitekBurst = 19678, // Boss->self, no cast, single-target
    MagitekBurst1 = 19679, // Helper->player, no cast, range 6 circle
    Reinforcements = 19690, // Boss->self, 2.0s cast, single-target
    AssaultCannon = 19691, // MagitekTurretI->self, 3.0s cast, range 75 width 2 rect
    AetherochemicalGrenado = 19693, // MagitekTurretII->player, no cast, single-target
    AutoAttack = 19695, // Boss->player, no cast, single-target
    Citius = 19696, // Boss->self/player, 5.0s cast, range 60 ?-degree cone
    Ability19697 = 19697, // Boss->location, no cast, single-target
    Ability20104 = 20104, // PhantomVaris->location, no cast, single-target
    FestinaLente1 = 20107, // PhantomVaris->player, no cast, range 6 circle
}

public enum IconID : uint
{
    Icon161 = 161, // player
}

public enum TetherID : uint
{
    Tether84 = 84, // MagitekTurretII->player
}

class TerminusEst1(BossModule module) : Components.StandardAOEs(module, AID.TerminusEst1, new AOEShapeRect(50, 4));
class IgnisEst(BossModule module) : Components.StandardAOEs(module, AID.IgnisEst, new AOEShapeRect(5, 4));
class IgnisEst1(BossModule module) : Components.StandardAOEs(module, AID.IgnisEst1, new AOEShapeRect(50, 4));
class IgnisEst2(BossModule module) : Components.StandardAOEs(module, AID.IgnisEst2, 10);
class VentusEst(BossModule module) : Components.StandardAOEs(module, AID.VentusEst, new AOEShapeRect(5, 4));
class VentusEst1(BossModule module) : Components.StandardAOEs(module, AID.VentusEst1, new AOEShapeRect(50, 4));
class Altius(BossModule module) : Components.RaidwideCast(module, AID.Altius);
class AssaultCannon(BossModule module) : Components.StandardAOEs(module, AID.AssaultCannon, new AOEShapeRect(75, 1));

// TODO: Icon161 -> FestinaLente (cast type 2, range 6): 7/18 marks, 5.2s later, 1 hit, 2 marked at once

class BladesbloodAdds(BossModule module) : Components.Adds(module, (uint)OID.Bladesblood);
class MagitekTurretIAdds(BossModule module) : Components.Adds(module, (uint)OID.MagitekTurretI);

class Ex5VarisStates : StateMachineBuilder
{
    public Ex5VarisStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BladesbloodAdds>()
            .ActivateOnEnter<MagitekTurretIAdds>()
            .ActivateOnEnter<TerminusEst1>()
            .ActivateOnEnter<IgnisEst>()
            .ActivateOnEnter<IgnisEst1>()
            .ActivateOnEnter<IgnisEst2>()
            .ActivateOnEnter<VentusEst>()
            .ActivateOnEnter<VentusEst1>()
            .ActivateOnEnter<Altius>()
            .ActivateOnEnter<AssaultCannon>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 725, NameID = 9341, Incomplete = true)]
public class Ex5Varis(ModuleInit init) : BossModule(init, new(34.8f, -682.9f), new ArenaBoundsCircle(17)); // TODO: arena from where players stood, not traced
