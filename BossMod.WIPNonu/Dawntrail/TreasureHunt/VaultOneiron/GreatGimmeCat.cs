namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.GreatGimmeCat;

public enum OID : uint
{
    GreatGimmeCat = 0x48AC, // R3.3
    GoldyCat = 0x48B7, // R1.87
    CatCollar = 0x48AD, // R1.0
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 870, // GreatGimmeCat->player, no cast, single-target

    PreeningPrismVisual = 43686, // GreatGimmeCat->self, 3.0s cast, single-target
    PreeningPrism1 = 43687, // Helper->self, 6.0s cast, range 20 90-degree triangle
    PreeningPrism2 = 43688, // Helper->self, 8.0s cast, range 20 90-degree triangle

    GlitterboxAOEVisual = 43691, // GreatGimmeCat->self, 3.0s cast, single-target
    GlitterboxAOE = 43692, // Helper->location, 3.0s cast, range 5 circle
    GlitterboxSpreadVisual = 43695, // GreatGimmeCat->self, 5.0s cast, single-target
    GlitterboxSpread = 43696, // Helper->player, 5.0s cast, range 5 circle

    AllTogetherMeow = 43699, // GreatGimmeCat->self, 3.0s cast, single-target
    PreciousMeowRing = 43689, // GreatGimmeCat->self, 3.0s cast, single-target
    BaskingBeam = 43690, // CatCollar->self, 3.0s cast, range 42 width 5 rect

    SparklingIntensifiesVisual = 43693, // GreatGimmeCat->self, 4.5+0,5s cast, single-target
    SparklingIntensifies = 43694, // Helper->self, 5.0s cast, range 40 circle, raidwide
    TormentingTwinkleVisual = 43697, // GreatGimmeCat->self, 5.0s cast, single-target
    TormentingTwinkle = 43698, // Helper->player, 5.0s cast, range 5 circle, tankbuster
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

class PreeningPrism(BossModule module) : Components.GroupedAOEs(module, [AID.PreeningPrism1, AID.PreeningPrism2], new AOEShapeTriCone(20f, 45f.Degrees()), 4);
class GlitterboxAOE(BossModule module) : Components.StandardAOEs(module, AID.GlitterboxAOE, 5f);
class GlitterboxSpread(BossModule module) : Components.SpreadFromCastTargets(module, AID.GlitterboxSpread, 5f);
class SparklingIntensifies(BossModule module) : Components.RaidwideCast(module, AID.SparklingIntensifies);
class TormentingTwinkle(BossModule module) : Components.BaitAwayCast(module, AID.TormentingTwinkle, new AOEShapeCircle(5f), true);

// the cast location is the beam's start, 21y behind the collar (BMR predicts from the collar spawn, 7.7s ahead; this waits for the 3s cast)
class BaskingBeam(BossModule module) : Components.StandardAOEs(module, AID.BaskingBeam, new AOEShapeRect(42, 2.5f));

class GreatGimmeCatStates : StateMachineBuilder
{
    public GreatGimmeCatStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BaskingBeam>()
            .ActivateOnEnter<TormentingTwinkle>()
            .ActivateOnEnter<PreeningPrism>()
            .ActivateOnEnter<GlitterboxAOE>()
            .ActivateOnEnter<GlitterboxSpread>()
            .ActivateOnEnter<SparklingIntensifies>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.GreatGimmeCat, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 14003, Incomplete = true)]
public class GreatGimmeCat(ModuleInit init) : SharedBoundsBoss(init)
{
    public static readonly uint[] All = [(uint)OID.GreatGimmeCat, (uint)OID.GoldyCat];

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.GoldyCat), ArenaColor.Vulnerable);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.GoldyCat => 1,
                _ => 0
            };
        }
    }
}
