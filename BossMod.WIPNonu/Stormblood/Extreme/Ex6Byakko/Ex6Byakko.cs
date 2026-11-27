namespace BossMod.Stormblood.Extreme.Ex6Byakko;

class StormPulseRepeat(BossModule module) : Components.CastCounter(module, AID.StormPulseRepeat);
class HeavenlyStrike(BossModule module) : Components.BaitAwayCast(module, AID.HeavenlyStrike, new AOEShapeCircle(3f));
class FireAndLightningBoss(BossModule module) : Components.StandardAOEs(module, AID.FireAndLightningBoss, new AOEShapeRect(54.3f, 10f));
class FireAndLightningAdd(BossModule module) : Components.StandardAOEs(module, AID.FireAndLightningAdd, new AOEShapeRect(54.75f, 10f));
class SteelClaw(BossModule module) : Components.Cleave(module, AID.SteelClaw, new AOEShapeCone(17.75f, 60f.Degrees()), (uint)OID.Hakutei);
class WhiteHerald(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.WhiteHerald, AID.WhiteHerald, 15f, 5.1f); // TODO: verify falloff
class DistantClap(BossModule module) : Components.StandardAOEs(module, AID.DistantClap, new AOEShapeDonut(4f, 25f));
class SweepTheLegBoss(BossModule module) : Components.StandardAOEs(module, AID.SweepTheLegBoss, new AOEShapeCone(28.3f, 135f.Degrees()));

[ModuleInfo(Contributors = "Malediktus, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 291, NameID = 7092, Incomplete = true)]
public class Ex6Byakko(ModuleInit init) : BossModule(init, default, DefaultBounds)
{
    public static readonly ArenaBoundsCircle DefaultBounds = new(19.5f);
    public static readonly ArenaBoundsCircle IntermissionBounds = new(15);

    private Actor? _hakutei;
    public Actor? Boss() => PrimaryActor;
    public Actor? Hakutei() => _hakutei;

    protected override void UpdateModule()
    {
        _hakutei ??= Enemies(OID.Hakutei).FirstOrDefault();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actor(_hakutei, ArenaColor.Enemy);
    }
}
