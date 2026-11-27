namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.VaultBat;

public enum OID : uint
{
    VaultGemkeeper = 0x489E, // R0.9
    VaultAcrobat = 0x489F, // R1.2
    VaultBat = 0x48A0, // R1.6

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
    AutoAttack1 = 872, // VaultGemkeeper/VaultAcrobat/VaultBat->player, no cast, single-target

    FastBoulder = 43627, // VaultGemkeeper->location, 3.0s cast, range 3 circle
    Catchoo = 43629, // VaultAcrobat->self, 4.0s cast, range 40 width 8 rect
    ColdSpot = 43631, // VaultBat->location, 3.0s cast, range 6 circle
    PhantomLight = 43630, // VaultBat->self/player, 5.0s cast, range 60 width 8 rect, tankbuster
    ChillingDraft = 43632, // VaultBat->self, 4.0s cast, range 40 45-degree cone
    ParanormalActivity = 43633, // VaultBat->self, 5.0s cast, range 100 circle, raidwide
    Acrocatics = 43628, // VaultAcrobat->self, 3.0s cast, range 6 circle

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

class PhantomLight(BossModule module) : Components.BaitAwayCast(module, AID.PhantomLight, new AOEShapeRect(60f, 4f), endsOnCastEvent: true);
class FastBoulder(BossModule module) : Components.StandardAOEs(module, AID.FastBoulder, 3f);
class ChillingDraft(BossModule module) : Components.StandardAOEs(module, AID.ChillingDraft, new AOEShapeCone(40f, 22.5f.Degrees()));
class AcrocaticsColdSpot(BossModule module) : Components.GroupedAOEs(module, [AID.Acrocatics, AID.ColdSpot], new AOEShapeCircle(6f));
class Catchoo(BossModule module) : Components.StandardAOEs(module, AID.Catchoo, new AOEShapeRect(40f, 4f));
class ParanormalActivity(BossModule module) : Components.RaidwideCast(module, AID.ParanormalActivity);

class Thunderlance(BossModule module) : Components.StandardAOEs(module, AID.Thunderlance, new AOEShapeRect(20f, 1.5f));
class LanceSwing(BossModule module) : Components.StandardAOEs(module, AID.LanceSwing, 8f);
class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));

class VaultBatStates : StateMachineBuilder
{
    public VaultBatStates(VaultBat module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<PhantomLight>()
            .ActivateOnEnter<FastBoulder>()
            .ActivateOnEnter<ChillingDraft>()
            .ActivateOnEnter<AcrocaticsColdSpot>()
            .ActivateOnEnter<Catchoo>()
            .ActivateOnEnter<ParanormalActivity>()
            .ActivateOnEnter<Thunderlance>()
            .ActivateOnEnter<LanceSwing>()
            .ActivateOnEnter<MandragoraAOEs>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.VaultGemkeeper, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 13992, Incomplete = true)]
public class VaultBat(ModuleInit init) : SharedBoundsBoss(init); // TODO: BMR arena and enemy drawing not ported
