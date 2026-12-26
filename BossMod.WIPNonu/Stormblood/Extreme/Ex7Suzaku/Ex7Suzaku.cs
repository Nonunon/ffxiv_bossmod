namespace BossMod.Stormblood.Extreme.Ex7Suzaku;

class ScreamsOfTheDamned(BossModule module) : Components.RaidwideCast(module, AID.ScreamsOfTheDamned);
class SouthronStar(BossModule module) : Components.RaidwideCast(module, AID.SouthronStar);
class SouthronStarEnrage(BossModule module) : Components.CastHint(module, AID.EnrageSouthronStar, "Enrage!", true);
class Cremate(BossModule module) : Components.SingleTargetCast(module, AID.Cremate);
class Rout(BossModule module) : Components.StandardAOEs(module, AID.Rout, new AOEShapeRect(55, 3));
class FleetingSummer(BossModule module) : Components.StandardAOEs(module, AID.FleetingSummer, new AOEShapeCone(40, 45.Degrees()));
class WellOfFlame(BossModule module) : Components.StandardAOEs(module, AID.WellOfFlame, new AOEShapeRect(41, 10));
class ScathingNet(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Stackmarker, AID.ScathingNet, 6, 5.1f, 4);
class PhantomFlurryTankbuster(BossModule module) : Components.SingleTargetCastDelay(module, AID.PhantomFlurryVisual, AID.PhantomFlurryTB, 0.1f, "Tankbuster, then swap");
class PhantomFlurryAOE(BossModule module) : Components.StandardAOEs(module, AID.PhantomFlurryAOE, new AOEShapeCone(41, 90.Degrees()));

class ScarletFever(BossModule module) : Components.RaidwideCast(module, AID.ScarletFever)
{
    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        base.OnCastFinished(caster, spell);
        if (spell.Action == WatchedAction)
            Arena.Bounds = Ex7Suzaku.Phase2Bounds;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Kismet, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 597, NameID = 7702, Incomplete = true)]
public class Ex7Suzaku(ModuleInit init) : BossModule(init, new(100, 100), new ArenaBoundsCircle(20))
{
    public static readonly ArenaBoundsCustom Phase2Bounds = new(20, new(CurveApprox.Donut(3.5f, 20, 0.05f)));
}
