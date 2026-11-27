namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.VaultWindSpirit;

public enum OID : uint
{
    VaultAgavoides = 0x489B, // R1.5
    VaultTree = 0x489C, // R1.6
    VaultWindSpirit = 0x489D, // R2.4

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
    AutoAttack1 = 872, // VaultAgavoides/VaultTree/VaultWindSpirit->player, no cast, single-target

    Leafcutter = 43620, // VaultAgavoides->self, 3.6s cast, range 14 width 4 rect
    Entangle = 43621, // VaultTree->location, 3.0s cast, range 4 circle
    Stump = 43622, // VaultTree->self, 3.0s cast, range 6 circle
    Gust = 43624, // VaultWindSpirit->location, 3.0s cast, range 6 circle
    WhirlingGaol = 43626, // VaultWindSpirit->self, 5.0s cast, range 40 circle, raidwide
    Whipwind = 43625, // VaultWindSpirit->self, 6.0s cast, range 60 width 40 rect
    ChangelessWinds = 43623, // VaultWindSpirit->self/player, 5.0s cast, range 40 width 8 rect, tankbuster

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

class Leafcutter(BossModule module) : Components.StandardAOEs(module, AID.Leafcutter, new AOEShapeRect(14f, 2f));
class Entangle(BossModule module) : Components.StandardAOEs(module, AID.Entangle, 4f);
class StumpGust(BossModule module) : Components.GroupedAOEs(module, [AID.Stump, AID.Gust], new AOEShapeCircle(6f));
class Whipwind(BossModule module) : Components.StandardAOEs(module, AID.Whipwind, new AOEShapeRect(60f, 20f));
class ChangelessWinds(BossModule module) : Components.BaitAwayCast(module, AID.ChangelessWinds, new AOEShapeRect(40f, 4f), endsOnCastEvent: true);
class WhirlingGaol(BossModule module) : Components.RaidwideCast(module, AID.WhirlingGaol);

class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));
class Thunderlance(BossModule module) : Components.StandardAOEs(module, AID.Thunderlance, new AOEShapeRect(20f, 1.5f));
class LanceSwing(BossModule module) : Components.StandardAOEs(module, AID.LanceSwing, 8f);

class VaultWindSpiritStates : StateMachineBuilder
{
    public VaultWindSpiritStates(VaultWindSpirit module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ChangelessWinds>()
            .ActivateOnEnter<Leafcutter>()
            .ActivateOnEnter<Entangle>()
            .ActivateOnEnter<StumpGust>()
            .ActivateOnEnter<Whipwind>()
            .ActivateOnEnter<WhirlingGaol>()
            .ActivateOnEnter<MandragoraAOEs>()
            .ActivateOnEnter<Thunderlance>()
            .ActivateOnEnter<LanceSwing>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.VaultAgavoides, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 13989, Incomplete = true)]
public class VaultWindSpirit(ModuleInit init) : SharedBoundsBoss(init); // TODO: BMR arena and enemy drawing not ported
