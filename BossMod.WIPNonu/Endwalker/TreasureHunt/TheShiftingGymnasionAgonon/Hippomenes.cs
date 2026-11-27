namespace BossMod.Endwalker.TreasureHunt.ShiftingGymnasionAgonon.Hippomenes;

public enum OID : uint
{
    Boss = 0x3D49, // R6.3
    BallOfLevin = 0x3D4A, // R1.7
    GymnasticGarlic = 0x3D51, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    GymnasticQueen = 0x3D53, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    GymnasticEggplant = 0x3D50, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    GymnasticOnion = 0x3D4F, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    GymnasticTomato = 0x3D52, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    GymnasiouLampas = 0x3D4D, //R=2.001
    GymnasiouLyssa = 0x3D4E, //R=3.75
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack1 = 872, // Boss->player, no cast, single-target
    AutoAttack2 = 870, // GymnasiouLyssa->player, no cast, single-target

    Hypnotize = 32298, // Boss->self, no cast, single-target
    ElectricWhiskerVisual = 32352, // Boss->self, 5.0s cast, single-target
    ElectricWhisker = 32353, // Helper->self, 5.0s cast, range 40 60-degree cone
    Thunderbolt = 32354, // Helper->player, 5.0s cast, range 6 circle, spread

    ChargeBlaster1 = 33164, // Boss->self, 3.0s cast, single-target, front -> back
    ChargeBlaster2 = 32342, // Boss->self, 3.0s cast, single-target, front -> rear -> left -> right
    ChargeBlaster3 = 32343, // Boss->self, 3.0s cast, single-target, front -> right -> rear -> left
    ChargeBlaster4 = 32344, // Boss->self, 3.0s cast, single-target, front -> left -> right -> rear
    DibridBlaster1 = 32345, // Boss->self, 4.0s cast, range 30 270-degree cone, front
    DibridBlaster2 = 33165, // Boss->self, no cast, range 30 270-degree cone, rear
    TetrabridBlaster1 = 32346, // Boss->self, 4.0s cast, range 30 270-degree cone, front
    TetrabridBlaster2 = 32348, // Boss->self, no cast, range 30 270-degree cone, left
    TetrabridBlaster3 = 32349, // Boss->self, no cast, range 30 270-degree cone, right
    TetrabridBlaster4 = 32347, // Boss->self, no cast, range 30 270-degree cone, rear

    ElectricBurstVisual = 32355, // Boss->self, 5.0s cast, single-target
    ElectricBurst = 32356, // Helper->self, 5.0s cast, range 35 circle
    Shock = 32357, // BallOfLevin->self, 4.5s cast, range 10 circle
    Gouge = 32341, // Boss->player, 5.0s cast, single-target, tankbuster
    RumblingThunderVisual = 32350, // Boss->self, 3.0s cast, single-target
    RumblingThunder = 32351, // Helper->location, 3.0s cast, range 6 circle

    PluckAndPrune = 32302, // GymnasticEggplant->self, 3.5s cast, range 7 circle
    Pollen = 32305, // GymnasticQueen->self, 3.5s cast, range 7 circle
    HeirloomScream = 32304, // GymnasticTomato->self, 3.5s cast, range 7 circle
    PungentPirouette = 32303, // GymnasticGarlic->self, 3.5s cast, range 7 circle
    TearyTwirl = 32301, // GymnasticOnion->self, 3.5s cast, range 7 circle
    HeavySmash = 32317, // GymnasiouLyssa->location, 3.0s cast, range 6 circle
    Telega = 9630 // Mandragoras/Lampas/Lyssa->self, no cast, single-target, bonus add disappear
}

// TODO: DibridTetrabridBlaster (BMR GenericAOEs) not ported

class Thunderbolt(BossModule module) : Components.SpreadFromCastTargets(module, AID.Thunderbolt, 6f);
class Gouge(BossModule module) : Components.SingleTargetCast(module, AID.Gouge);
class ElectricBurst(BossModule module) : Components.RaidwideCast(module, AID.ElectricBurst);
class Shock(BossModule module) : Components.StandardAOEs(module, AID.Shock, 10f);
class RumblingThunder(BossModule module) : Components.StandardAOEs(module, AID.RumblingThunder, 6f);
class ElectricWhisker(BossModule module) : Components.StandardAOEs(module, AID.ElectricWhisker, new AOEShapeCone(40f, 30f.Degrees()));

// TODO: MandragoraAOEs (BMR GroupedAOEs) not ported

class HeavySmash(BossModule module) : Components.StandardAOEs(module, AID.HeavySmash, 6f);

class HippomenesStates : StateMachineBuilder
{
    public HippomenesStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Thunderbolt>()
            .ActivateOnEnter<Gouge>()
            .ActivateOnEnter<ElectricBurst>()
            .ActivateOnEnter<Shock>()
            .ActivateOnEnter<RumblingThunder>()
            .ActivateOnEnter<ElectricWhisker>()
            .ActivateOnEnter<HeavySmash>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 909, NameID = 12030, Incomplete = true)]
public class Hippomenes(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
