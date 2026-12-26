namespace BossMod.Stormblood.Extreme.Ex6Byakko;

class StormPulse(BossModule module) : Components.RaidwideCast(module, AID.StormPulse);
class StormPulseEnrage(BossModule module) : Components.CastHint(module, AID.StormPulseEnrage, "Enrage!", true);
class RoarOfThunder(BossModule module) : Components.RaidwideCast(module, AID.RoarOfThunder, "Burn the tiger! Raidwide by its remaining hp");
class HeavenlyStrike(BossModule module) : Components.BaitAwayCast(module, AID.HeavenlyStrike, new AOEShapeCircle(3), true);
class FireAndLightningBoss(BossModule module) : Components.StandardAOEs(module, AID.FireAndLightningBoss, new AOEShapeRect(54.3f, 10));
class FireAndLightningAdd(BossModule module) : Components.StandardAOEs(module, AID.FireAndLightningAdd, new AOEShapeRect(54.75f, 10));
class SteelClaw(BossModule module) : Components.Cleave(module, AID.SteelClaw, new AOEShapeCone(17.75f, 30.Degrees()), (uint)OID.Hakutei);
class Hakutei(BossModule module) : Components.Adds(module, (uint)OID.Hakutei, 1);
class WhiteHerald(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.WhiteHerald, AID.WhiteHerald, 20, 5.1f);
class DistantClap(BossModule module) : Components.StandardAOEs(module, AID.DistantClap, new AOEShapeDonut(4, 25));
class SweepTheLegBoss(BossModule module) : Components.StandardAOEs(module, AID.SweepTheLegBoss, new AOEShapeCone(28.3f, 135.Degrees()));

[ModuleInfo(Contributors = "Malediktus, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 291, NameID = 7092, Incomplete = true)]
public class Ex6Byakko(ModuleInit init) : BossModule(init, new(0, 0), NormalBounds)
{
    public static readonly ArenaBoundsCircle NormalBounds = new(20);
    public static readonly ArenaBoundsCircle IntermissionBounds = new(15);
}
