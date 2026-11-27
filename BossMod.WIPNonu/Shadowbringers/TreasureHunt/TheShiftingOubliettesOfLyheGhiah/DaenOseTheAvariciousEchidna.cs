namespace BossMod.Shadowbringers.TreasureHunt.ShiftingOubliettesOfLyheGhiah.DaenOseTheAvariciousEchidna;

public enum OID : uint
{
    DaenOseTheAvariciousEchidna = 0x3032, // R0.75-5.0
    SecretQueen = 0x3021, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    SecretGarlic = 0x301F, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    SecretTomato = 0x3020, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    SecretOnion = 0x301D, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    SecretEgg = 0x301E, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    FuathTrickster = 0x3033, // R0.75
    KeeperOfKeys = 0x3034, // R3.23
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack1 = 870, // DaenOseTheAvariciousEchidna->player, no cast, single-target
    AutoAttack2 = 872, // BonusAdds->player, no cast, single-target
    ChangeVisual1 = 21742, // Helper->self, no cast, single-target
    ChangeVisual2 = 21756, // DaenOseTheAvariciousEchidna->self, 6.0s cast, single-target, boss morphs into Echidna

    PetrifactionBoss = 21761, // DaenOseTheAvariciousEchidna->self, 4.0s cast, range 40 circle, gaze
    PetrifactionPlayer = 21762, // Helper->players, 5.0s cast, range 40 circle, gaze
    AbyssalReaper = 21758, // DaenOseTheAvariciousEchidna->self, 5.0s cast, range 18 circle
    AbyssalPillarVisual = 21763, // DaenOseTheAvariciousEchidna->self, 3.0s cast, single-target
    AbyssalPillar = 21764, // Helper->location, 4.0s cast, range 3 circle
    VoidStreamVisual1 = 21765, // DaenOseTheAvariciousEchidna->self, 3.0s cast, single-target
    VoidStreamVisual2 = 21698, // DaenOseTheAvariciousEchidna->self, no cast, single-target
    VoidStream1 = 22798, // Helper->self, 4.5s cast, range 40 45-degree cone
    VoidStream2 = 22797, // Helper->self, 5.0s cast, range 40 45-degree cone
    VoidStream3 = 22799, // Helper->self, 6.0s cast, range 40 45-degree cone
    VoidStream4 = 22800, // Helper->self, 5.8s cast, range 40 45-degree cone
    PetriburstVisual = 21759, // DaenOseTheAvariciousEchidna->self, 5.0s cast, single-target
    Petriburst = 21760, // Helper->players, 5.0s cast, range 6 circle, stack + gaze
    SickleStrike = 21757, // DaenOseTheAvariciousEchidna->player, 4.0s cast, single-target, tankbuster

    Pollen = 6452, // SecretQueen->self, 3.5s cast, range 6+R circle
    TearyTwirl = 6448, // SecretOnion->self, 3.5s cast, range 6+R circle
    HeirloomScream = 6451, // SecretTomato->self, 3.5s cast, range 6+R circle
    PluckAndPrune = 6449, // SecretEgg->self, 3.5s cast, range 6+R circle
    PungentPirouette = 6450, // SecretGarlic->self, 3.5s cast, range 6+R circle
    Mash = 21767, // KeeperOfKeys->self, 3.0s cast, range 13 width 4 rect
    Inhale = 21770, // KeeperOfKeys->self, no cast, range 20 120-degree cone, attract 25 between hitboxes, shortly before Spin
    Spin = 21769, // KeeperOfKeys->self, 4.0s cast, range 11 circle
    Scoop = 21768, // KeeperOfKeys->self, 4.0s cast, range 15 120-degree cone
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

class AbyssalReaper(BossModule module) : Components.StandardAOEs(module, AID.AbyssalReaper, 18f);
class AbyssalPillar(BossModule module) : Components.StandardAOEs(module, AID.AbyssalPillar, 3f);

class Petriburst(BossModule module) : Components.StackWithCastTargets(module, AID.Petriburst, 6f, PartyState.MaxPartySize, PartyState.MaxPartySize);
class PetrifactionBoss(BossModule module) : Components.CastGaze(module, AID.PetrifactionBoss);

// TODO: PetrifactionPlayer (BMR GenericGaze) not ported

class SickleStrike(BossModule module) : Components.SingleTargetCast(module, AID.SickleStrike);
// TODO: VoidStream (BMR GroupedAOEs) not ported

// TODO: MandragoraAOEs (BMR GroupedAOEs) not ported
class Spin(BossModule module) : Components.StandardAOEs(module, AID.Spin, 11f);
class Mash(BossModule module) : Components.StandardAOEs(module, AID.Mash, new AOEShapeRect(13f, 2f));
class Scoop(BossModule module) : Components.StandardAOEs(module, AID.Scoop, new AOEShapeCone(15f, 60f.Degrees()));

class DaenOseTheAvariciousEchidnaStates : StateMachineBuilder
{
    public DaenOseTheAvariciousEchidnaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<AbyssalReaper>()
            .ActivateOnEnter<AbyssalPillar>()
            .ActivateOnEnter<Petriburst>()
            .ActivateOnEnter<PetrifactionBoss>()
            .ActivateOnEnter<SickleStrike>()
            .ActivateOnEnter<Spin>()
            .ActivateOnEnter<Mash>()
            .ActivateOnEnter<Scoop>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.DaenOseTheAvariciousEchidna, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 745, NameID = 9808, Incomplete = true)]

public class DaenOseTheAvariciousEchidna(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
