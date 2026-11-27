namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.OldBitterEye;

public enum OID : uint
{
    OldBitterEye = 0x48AA, // R4.4
    VaultEyeclops = 0x48AB, // R2.4

    VaultOnion = 0x48B9, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    VaultEggplant = 0x48BA, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    VaultGarlic = 0x48BB, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    VaultTomato = 0x48BC, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    VaultQueen = 0x48BD, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    GoldyCat = 0x48B7, // R1.87
    Vaultkeeper = 0x48B8, // R2.0
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 872, // OldBitterEye/VaultEyeclops->player, no cast, single-target

    TenStoneSwing = 43675, // OldBitterEye->self, 4.0s cast, range 11 circle
    HundredStoneSwipe = 43678, // OldBitterEye->self, 4.0s cast, range 40 60-degree cone
    LumberingLeap = 43683, // OldBitterEye->location, 4.0s cast, range 10 circle
    EyeOfTheThunderstorm = 43680, // OldBitterEye->self, 4.0s cast, range 5-40 donut
    HundredStoneSmash = 43682, // OldBitterEye->self/player, 5.0s cast, range 65 width 8 rect, tankbuster
    HyperchargedGlower = 43681, // OldBitterEye->self, 3.0s cast, range 20 width 7 rect
    ThousandStoneSwing = 43677, // OldBitterEye->self, 8.0s cast, range 30 circle, interruptible raidwide
    Glower = 43685, // VaultEyeclops->self, 3.0s cast, range 19 width 7 rect
    PredatorialInstinct = 43684, // OldBitterEye->self, 4.0s cast, range 45 circle, pull 50, between hitboxes
    HundredStoneSwing = 43676, // OldBitterEye->self, 1.5s cast, range 13 circle

    AutoAttack2 = 871, // Vaultkeeper->player, no cast, single-target
    Thunderlance = 43727, // Vaultkeeper->self, 3.5s cast, range 20 width 3 rect
    LanceSwing = 43726, // Vaultkeeper->self, 4.0s cast, range 8 circle
    TearyTwirl = 32301, // VaultOnion->self, 3.5s cast, range 7 circle
    PluckAndPrune = 32302, // VaultEggplant->self, 3.5s cast, range 7 circle
    PungentPirouette = 32303, // VaultGarlic->self, 3.5s cast, range 7 circle
    HeirloomScream = 32304, // VaultTomato->self, 3.5s cast, range 7 circle
    Pollen = 32305, // VaultQueen->self, 3.5s cast, range 7 circle
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

class TenStoneSwing(BossModule module) : Components.StandardAOEs(module, AID.TenStoneSwing, 11f);
class LumberingLeap(BossModule module) : Components.StandardAOEs(module, AID.LumberingLeap, 10f);
class HundredStoneSmash(BossModule module) : Components.BaitAwayCast(module, AID.HundredStoneSmash, new AOEShapeRect(65f, 4f), endsOnCastEvent: true);
class HundredStoneSwipe(BossModule module) : Components.StandardAOEs(module, AID.HundredStoneSwipe, new AOEShapeCone(40f, 30f.Degrees()));
class HyperchargedGlower(BossModule module) : Components.StandardAOEs(module, AID.HyperchargedGlower, new AOEShapeRect(20f, 3.5f));
class Glower(BossModule module) : Components.StandardAOEs(module, AID.Glower, new AOEShapeRect(19f, 3.5f));
class ThousandStoneSwingHint(BossModule module) : Components.CastInterruptHint(module, AID.ThousandStoneSwing, showNameInHint: true);
class ThousandStoneSwing(BossModule module) : Components.RaidwideCast(module, AID.ThousandStoneSwing);

class PredatorialInstinct(BossModule module) : Components.KnockbackFromCastTarget(module, AID.PredatorialInstinct, 50f, kind: Kind.TowardsOrigin, minDistance: 4.9f);

// TODO: HundredStoneSwingEyeOfTheThunderstorm (BMR GenericAOEs) not ported

class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));
class Thunderlance(BossModule module) : Components.StandardAOEs(module, AID.Thunderlance, new AOEShapeRect(20f, 1.5f));
class LanceSwing(BossModule module) : Components.StandardAOEs(module, AID.LanceSwing, 8f);

class OldBitterEyeStates : StateMachineBuilder
{
    public OldBitterEyeStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HundredStoneSmash>()
            .ActivateOnEnter<TenStoneSwing>()
            .ActivateOnEnter<LumberingLeap>()
            .ActivateOnEnter<HundredStoneSwipe>()
            .ActivateOnEnter<HyperchargedGlower>()
            .ActivateOnEnter<Glower>()
            .ActivateOnEnter<ThousandStoneSwingHint>()
            .ActivateOnEnter<ThousandStoneSwing>()
            .ActivateOnEnter<PredatorialInstinct>()
            .ActivateOnEnter<MandragoraAOEs>()
            .ActivateOnEnter<Thunderlance>()
            .ActivateOnEnter<LanceSwing>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.OldBitterEye, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 14001, Incomplete = true)]
public class OldBitterEye(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
