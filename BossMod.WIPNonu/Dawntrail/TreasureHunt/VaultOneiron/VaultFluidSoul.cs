namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.VaultFluidSoul;

public enum OID : uint
{
    VaultTorbalan = 0x4895, // R1.5
    VaultWaterSpirit = 0x4896, // R2.16
    VaultFluidSoul = 0x4897, // R2.5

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
    AutoAttack1 = 872, // VaultTorbalan/VaultFluidSoul->player, no cast, single-target
    AutoAttack2 = 43604, // VaultWaterSpirit->player, no cast, single-target

    Batter = 43602, // VaultTorbalan->self, 3.0s cast, range 6 circle
    TwistedPool = 43603, // VaultTorbalan->self, 5.0s cast, range 6-40 donut
    Flood = 43605, // VaultWaterSpirit->self, 3.0s cast, range 8 circle
    WaterIII = 43606, // VaultWaterSpirit->location, 4.0s cast, range 8 circle
    ProteanWave = 43609, // VaultFluidSoul->self, 4.0s cast, range 39 30-degree cone
    Splash = 43608, // VaultFluidSoul->self, 5.0s cast, range 80 circle, raidwide
    FluidSwing = 43607, // VaultFluidSoul->self/players, 5.0s cast, range 13 90-degree cone, tankbuster
    BrineBomb = 43610, // VaultFluidSoul->location, 3.0s cast, range 5 circle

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

class FluidSwing(BossModule module) : Components.BaitAwayCast(module, AID.FluidSwing, new AOEShapeCone(13f, 45f.Degrees()), endsOnCastEvent: true);
class Batter(BossModule module) : Components.StandardAOEs(module, AID.Batter, 6f);
class TwistedPool(BossModule module) : Components.StandardAOEs(module, AID.TwistedPool, new AOEShapeDonut(6f, 40f));
class BrineBomb(BossModule module) : Components.StandardAOEs(module, AID.BrineBomb, 5f);
class WaterIIIFlood(BossModule module) : Components.GroupedAOEs(module, [AID.WaterIII, AID.Flood], new AOEShapeCircle(8f));
class ProteanWave(BossModule module) : Components.StandardAOEs(module, AID.ProteanWave, new AOEShapeCone(39f, 15f.Degrees()));
class Splash(BossModule module) : Components.RaidwideCast(module, AID.Splash);

class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));
class Thunderlance(BossModule module) : Components.StandardAOEs(module, AID.Thunderlance, new AOEShapeRect(20f, 1.5f));
class LanceSwing(BossModule module) : Components.StandardAOEs(module, AID.LanceSwing, 8f);

class VaultFluidSoulStates : StateMachineBuilder
{
    public VaultFluidSoulStates(VaultFluidSoul module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<FluidSwing>()
            .ActivateOnEnter<Batter>()
            .ActivateOnEnter<TwistedPool>()
            .ActivateOnEnter<BrineBomb>()
            .ActivateOnEnter<WaterIIIFlood>()
            .ActivateOnEnter<ProteanWave>()
            .ActivateOnEnter<Splash>()
            .ActivateOnEnter<MandragoraAOEs>()
            .ActivateOnEnter<Thunderlance>()
            .ActivateOnEnter<LanceSwing>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.VaultTorbalan, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 13983, Incomplete = true)]
public class VaultFluidSoul(ModuleInit init) : SharedBoundsBoss(init); // TODO: BMR arena and enemy drawing not ported
