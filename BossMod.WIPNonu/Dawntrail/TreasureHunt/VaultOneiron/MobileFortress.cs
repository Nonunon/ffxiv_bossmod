namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.MobileFortress;

public enum OID : uint
{
    MobileFortress = 0x48B2, // R4.0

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
    AutoAttack = 43747, // MobileFortress->player, no cast, single-target
    Visual = 43601, // MobileFortress->self, no cast, single-target, used before Carpet Bomb and Quiet World

    QuietWorldVisual = 43731, // MobileFortress->self, 3.0s cast, single-target
    QuietWorld = 43732, // Helper->self, 13.5s cast, range 10 width 40 rect
    SurfaceMissileVisual = 43743, // MobileFortress->self, 4.0+1,0s cast, single-target
    SurfaceMissile = 43744, // Helper->self, 5.0s cast, range 50 circle
    AntiPersonnelMissileVisual = 43745, // MobileFortress->self, 3.0s cast, single-target
    AntiPersonnelMissile = 43746, // Helper->location, 3.0s cast, range 6 circle
    CarpetBombVisual = 43733, // MobileFortress->self, 3.0s cast, single-target
    CarpetBomb1 = 43734, // Helper->self, 5.0s cast, range 10 width 40 rect
    CarpetBomb2 = 43735, // Helper->self, 8.0s cast, range 10 width 40 rect
    CarpetBomb3 = 43736, // Helper->self, 11.0s cast, range 10 width 40 rect
    CarpetBomb4 = 43737, // Helper->self, 14.0s cast, range 10 width 40 rect

    GuidedMissile = 43742, // Helper->player, 7.0s cast, range 6 circle, spread
    Elimination = 43748, // MobileFortress->self/player, 5.0s cast, range 46 width 10 rect

    SystematicBombardmentVisual = 43738, // MobileFortress->self, 3.0s cast, single-target
    SystematicBombardment1 = 43739, // Helper->self, 5.0s cast, range 10 width 10 rect
    SystematicBombardment2 = 43740, // Helper->self, 8.0s cast, range 10 width 10 rect
    SystematicBombardment3 = 43741, // Helper->self, 11.0s cast, range 10 width 10 rect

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

class AntiPersonnelMissile(BossModule module) : Components.StandardAOEs(module, AID.AntiPersonnelMissile, 6f);
class SurfaceMissile(BossModule module) : Components.RaidwideCast(module, AID.SurfaceMissile);
class Elimination(BossModule module) : Components.BaitAwayCast(module, AID.Elimination, new AOEShapeRect(46f, 5f), endsOnCastEvent: true);
class GuidedMissile(BossModule module) : Components.SpreadFromCastTargets(module, AID.GuidedMissile, 6f);

// TODO: CarpetBomb (BMR GroupedAOEs) not ported

// TODO: QuietWorld (BMR StandardAOEs) not ported

// TODO: SystematicBombardment (BMR GenericAOEs) not ported

class Thunderlance(BossModule module) : Components.StandardAOEs(module, AID.Thunderlance, new AOEShapeRect(20f, 1.5f));
class LanceSwing(BossModule module) : Components.StandardAOEs(module, AID.LanceSwing, 8f);
class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));

class MobileFortressStates : StateMachineBuilder
{
    public MobileFortressStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Elimination>()
            .ActivateOnEnter<SurfaceMissile>()
            .ActivateOnEnter<AntiPersonnelMissile>()
            .ActivateOnEnter<GuidedMissile>()
            .ActivateOnEnter<Thunderlance>()
            .ActivateOnEnter<LanceSwing>()
            .ActivateOnEnter<MandragoraAOEs>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.MobileFortress, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 14009, Incomplete = true)]
public class MobileFortress(ModuleInit init) : SharedBoundsBoss(init)
{
    private static readonly uint[] bonusAdds = [(uint)OID.VaultOnion, (uint)OID.VaultTomato, (uint)OID.VaultGarlic, (uint)OID.VaultEggplant, (uint)OID.VaultQueen, (uint)OID.Vaultkeeper, (uint)OID.GoldyCat];
    public static readonly uint[] All = [(uint)OID.MobileFortress, .. bonusAdds];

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
