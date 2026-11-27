namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.VaultRoadripper;

public enum OID : uint
{
    VaultBot = 0x48A1, // R2.0
    VaultAerostat = 0x48A2, // R2.76
    VaultRoadripper = 0x48A3, // R2.56

    VaultOnion = 0x48B9, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    VaultEggplant = 0x48BA, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    VaultGarlic = 0x48BB, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    VaultTomato = 0x48BC, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    VaultQueen = 0x48BD, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    GoldyCat = 0x48B7, // R1.87
    Vaultkeeper = 0x48B8 // R2.0
}

public enum AID : uint
{
    AutoAttack1 = 43634, // VaultBot->player, no cast, single-target
    AutoAttack2 = 872, // VaultAerostat/VaultRoadripper->player, no cast, single-target

    HomingShot = 43635, // VaultBot->location, 3.0s cast, range 6 circle
    ThrownFlames = 43636, // VaultAerostat->self, 3.0s cast, range 8 circle
    IncendiaryCircle = 43637, // VaultAerostat->self, 3.0s cast, range 3-12 donut
    RunAmok = 43640, // VaultRoadripper->player, 4.0s cast, width 8 rect charge
    WheelingShot = 43641, // VaultRoadripper->self, 5.0s cast, range 40 180-degree cone
    Electroflame = 43639, // VaultRoadripper->self, 5.0s cast, range 40 circle
    Wheel = 43638, // VaultRoadripper->player, 5.0s cast, single-target

    AutoAttack3 = 871, // Vaultkeeper->player, no cast, single-target
    Thunderlance = 43727, // Vaultkeeper->self, 3.5s cast, range 20 width 3 rect
    LanceSwing = 43726, // Vaultkeeper->self, 4.0s cast, range 8 circle
    TearyTwirl = 32301, // VaultOnion->self, 3.5s cast, range 7 circle
    PluckAndPrune = 32302, // VaultEggplant->self, 3.5s cast, range 7 circle
    PungentPirouette = 32303, // VaultGarlic->self, 3.5s cast, range 7 circle
    HeirloomScream = 32304, // VaultTomato->self, 3.5s cast, range 7 circle
    Pollen = 32305, // VaultQueen->self, 3.5s cast, range 7 circle
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

class HomingShot(BossModule module) : Components.StandardAOEs(module, AID.HomingShot, 6f);
class ThrownFlames(BossModule module) : Components.StandardAOEs(module, AID.ThrownFlames, 8f);
class IncendiaryCircle(BossModule module) : Components.StandardAOEs(module, AID.IncendiaryCircle, new AOEShapeDonut(3f, 12f));
class RunAmok(BossModule module) : Components.BaitAwayChargeCast(module, AID.RunAmok, 4f);
class Wheel(BossModule module) : Components.SingleTargetDelayableCast(module, AID.Wheel);
class WheelingShot(BossModule module) : Components.StandardAOEs(module, AID.WheelingShot, new AOEShapeCone(40f, 90f.Degrees()));
class Electroflame(BossModule module) : Components.RaidwideCast(module, AID.Electroflame);

class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));
class Thunderlance(BossModule module) : Components.StandardAOEs(module, AID.Thunderlance, new AOEShapeRect(20f, 1.5f));
class LanceSwing(BossModule module) : Components.StandardAOEs(module, AID.LanceSwing, 8f);

class VaultRoadripperStates : StateMachineBuilder
{
    public VaultRoadripperStates(VaultRoadripper module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HomingShot>()
            .ActivateOnEnter<ThrownFlames>()
            .ActivateOnEnter<IncendiaryCircle>()
            .ActivateOnEnter<RunAmok>()
            .ActivateOnEnter<Wheel>()
            .ActivateOnEnter<WheelingShot>()
            .ActivateOnEnter<Electroflame>()
            .ActivateOnEnter<Thunderlance>()
            .ActivateOnEnter<LanceSwing>()
            .ActivateOnEnter<MandragoraAOEs>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.VaultBot, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 13995, Incomplete = true)]
public class VaultRoadripper(ModuleInit init) : SharedBoundsBoss(init); // TODO: BMR arena and enemy drawing not ported
