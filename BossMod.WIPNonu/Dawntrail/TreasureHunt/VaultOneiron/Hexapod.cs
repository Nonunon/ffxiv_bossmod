namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.Hexapod;

public enum OID : uint
{
    Hexapod = 0x48B3, // R4.5
    Mine = 0x48B4, // R1.0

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
    AutoAttack1 = 43767, // Hexapod->player, no cast, single-target

    MagneticGenesisVisual = 43749, // Hexapod->self, 4.0s cast, single-target
    MagneticGenesis = 43750, // Helper->self, 4.0s cast, range 40 circle, apply positive/negative charges
    ApplyChargeIcons = 43601, // Hexapod->self, no cast, single-target

    PoleShiftMinusVisual = 43753, // Hexapod->self, 5.0s cast, single-target
    PoleShiftMinus = 43754, // Helper->self, 5.0s cast, range 50 circle, knockback 7, away from source or pull 7 between centers
    PoleShiftPlusVisual = 43751, // Hexapod->self, 5.0s cast, single-target
    PoleShiftPlus = 43752, // Helper->self, 5.0s cast, range 50 circle, knockback 7, away from source or pull 7 between centers

    ShockCircle = 43755, // Helper->self, 7.0s cast, range 10 circle
    ShockRect = 43756, // Helper->self, 7.0s cast, range 40 width 6 rect
    Electroblast = 43770, // Hexapod->self, 5.0s cast, range 45 circle, raidwide
    DiffusionRay = 43769, // Hexapod->self, 5.5s cast, range 30 120-degree cone
    AccelerationBombVisual = 43760, // Hexapod->self, 4.0s cast, single-target
    AccelerationBomb = 43761, // Helper->self, 4.0s cast, range 40 circle, apply acceleration bomb
    ElectricExcessVisual = 43758, // Hexapod->self, 4.0s cast, single-target
    ElectricExcess = 43759, // Helper->location, 4.0s cast, range 5 circle
    BrainjackVisual = 43763, // Hexapod->self, 4.0s cast, single-target
    Brainjack = 43764, // Helper->self, 4.0s cast, range 40 circle, apply forced march debuffs, 3s duration
    ElectromineVisual1 = 43765, // Hexapod->self, 4.0s cast, single-target
    ElectromineVisual2 = 43766, // Helper->self, 4.0s cast, range 40 circle, triggers all mines
    Electromine = 43771, // Mine->self, no cast, range 5 circle, stepped into mine
    AntiHeroArtillery = 43768, // Hexapod->player, 5.0s cast, range 5 circle, tankbuster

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

public enum SID : uint
{
    PositiveCharge = 4551, // Helper->player, extra=0x0
    NegativeCharge = 4552, // Helper->player, extra=0x0
    AccelerationBomb = 3802, // Helper->player, extra=0x0
    ForwardMarch = 2161, // Helper->player, extra=0x0
    AboutFace = 2162, // Helper->player, extra=0x0
    LeftFace = 2163, // Helper->player, extra=0x0
    RightFace = 2164 // Helper->player, extra=0x0
}

class ShockRect(BossModule module) : Components.StandardAOEs(module, AID.ShockRect, new AOEShapeRect(40f, 3f));
class ShockCircle(BossModule module) : Components.StandardAOEs(module, AID.ShockCircle, 10f);
class DiffusionRay(BossModule module) : Components.StandardAOEs(module, AID.DiffusionRay, new AOEShapeCone(30f, 60f.Degrees()));
class Electroblast(BossModule module) : Components.RaidwideCast(module, AID.Electroblast);
class ElectricExcess(BossModule module) : Components.StandardAOEs(module, AID.ElectricExcess, 5f);
class AntiHeroArtillery(BossModule module) : Components.BaitAwayCast(module, AID.AntiHeroArtillery, new AOEShapeCircle(5f), true);

class AccelerationBomb(BossModule module) : Components.StayMove(module, 2.5f)
{
    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.AccelerationBomb && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0)
        {
            PlayerStates[slot] = new(Requirement.Stay, status.ExpireAt);
        }
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.AccelerationBomb && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0)
        {
            PlayerStates[slot] = default;
        }
    }
}

// TODO: Electromine (BMR GenericAOEs) not ported

// TODO: Brainjack (BMR StatusDrivenForcedMarch) not ported

// TODO: PoleShift (BMR GenericKnockback) not ported

class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));
class Thunderlance(BossModule module) : Components.StandardAOEs(module, AID.Thunderlance, new AOEShapeRect(20f, 1.5f));
class LanceSwing(BossModule module) : Components.StandardAOEs(module, AID.LanceSwing, 8f);

class HexapodStates : StateMachineBuilder
{
    public HexapodStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<AntiHeroArtillery>()
            .ActivateOnEnter<ShockCircle>()
            .ActivateOnEnter<ShockRect>()
            .ActivateOnEnter<DiffusionRay>()
            .ActivateOnEnter<Electroblast>()
            .ActivateOnEnter<ElectricExcess>()
            .ActivateOnEnter<AccelerationBomb>()
            .ActivateOnEnter<MandragoraAOEs>()
            .ActivateOnEnter<Thunderlance>()
            .ActivateOnEnter<LanceSwing>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.Hexapod, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 14010, Incomplete = true)]
public class Hexapod(ModuleInit init) : SharedBoundsBoss(init)
{
    private static readonly uint[] bonusAdds = [(uint)OID.VaultOnion, (uint)OID.VaultTomato, (uint)OID.VaultGarlic, (uint)OID.VaultEggplant, (uint)OID.VaultQueen, (uint)OID.Vaultkeeper, (uint)OID.GoldyCat];
    public static readonly uint[] All = [(uint)OID.Hexapod, .. bonusAdds];

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        foreach (var oid in bonusAdds)
            Arena.Actors(Enemies(oid), ArenaColor.Vulnerable);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.VaultOnion => 6,
                (uint)OID.VaultEggplant => 5,
                (uint)OID.VaultGarlic => 4,
                (uint)OID.VaultTomato => 3,
                (uint)OID.VaultQueen or (uint)OID.GoldyCat => 2,
                (uint)OID.Vaultkeeper => 1,
                _ => 0
            };
        }
    }
}
