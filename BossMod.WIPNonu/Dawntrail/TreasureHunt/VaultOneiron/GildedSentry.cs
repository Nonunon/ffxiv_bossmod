namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.GildedSentry;

public enum OID : uint
{
    GildedSentry = 0x48B0, // R3.0
    Vaultkeeper = 0x48B8, // R2.0
    VaultLaserTurret = 0x48B1, // R1.2
    GoldyCat = 0x48B7, // R1.87
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 871, // GildedSentry/Vaultkeeper->player, no cast, single-target

    CrossLightningVisual = 43718, // GildedSentry->self, 3.0s cast, single-target
    CrossLightning = 43719, // Helper->self, 5.0s cast, range 50 width 10 cross
    OrderToCharge = 43724, // GildedSentry->self, 3.0s cast, single-target
    Electray = 43728, // VaultLaserTurret->self, 2.5s cast, range 75 width 4 rect
    AlexandrianThunderVisual = 43720, // GildedSentry->self, 2.5+0,5s cast, single-target
    AlexandrianThunder = 43721, // Helper->location, 3.0s cast, range 6 circle
    SkeweringLance = 43725, // GildedSentry->player, 5.0s cast, single-target, tankbuster
    AlexandrianThunderIIIVisual = 43722, // GildedSentry->self, 4.5+0,5s cast, single-target
    AlexandrianThunderIII = 43723, // Helper->location, 5.0s cast, range 35 circle, raidwide

    Thunderlance = 43727, // Vaultkeeper->self, 3.5s cast, range 20 width 3 rect
    LanceSwing = 43726, // Vaultkeeper->self, 4.0s cast, range 8 circle
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

class AlexandrianThunder(BossModule module) : Components.StandardAOEs(module, AID.AlexandrianThunder, 6f);
class CrossLightning(BossModule module) : Components.StandardAOEs(module, AID.CrossLightning, new AOEShapeCross(50f, 5f));
class Electray(BossModule module) : Components.StandardAOEs(module, AID.Electray, new AOEShapeRect(75f, 2f));
class SkeweringLance(BossModule module) : Components.SingleTargetCast(module, AID.SkeweringLance);
class AlexandrianThunderIII(BossModule module) : Components.RaidwideCast(module, AID.AlexandrianThunderIII);

class Thunderlance(BossModule module) : Components.StandardAOEs(module, AID.Thunderlance, new AOEShapeRect(20f, 1.5f));
class LanceSwing(BossModule module) : Components.StandardAOEs(module, AID.LanceSwing, 8f);

class GildedSentryStates : StateMachineBuilder
{
    public GildedSentryStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<AlexandrianThunder>()
            .ActivateOnEnter<CrossLightning>()
            .ActivateOnEnter<Electray>()
            .ActivateOnEnter<SkeweringLance>()
            .ActivateOnEnter<AlexandrianThunderIII>()
            .ActivateOnEnter<Thunderlance>()
            .ActivateOnEnter<LanceSwing>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.GildedSentry, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 14007, Incomplete = true)]
public class GildedSentry(ModuleInit init) : SharedBoundsBoss(init)
{
    private static readonly uint[] bonusAdds = [(uint)OID.GoldyCat, (uint)OID.Vaultkeeper];
    public static readonly uint[] All = [(uint)OID.GildedSentry, .. bonusAdds];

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
                (uint)OID.GoldyCat => 2,
                (uint)OID.Vaultkeeper => 1,
                _ => 0
            };
        }
    }
}
