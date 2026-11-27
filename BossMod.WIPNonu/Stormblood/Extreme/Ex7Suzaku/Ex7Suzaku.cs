namespace BossMod.Stormblood.Extreme.Ex7Suzaku;

class Rout(BossModule module) : Components.StandardAOEs(module, AID.Rout, new AOEShapeRect(55f, 3f));
class FleetingSummer(BossModule module) : Components.StandardAOEs(module, AID.FleetingSummer, new AOEShapeCone(40f, 45f.Degrees()));
class WellOfFlame(BossModule module) : Components.StandardAOEs(module, AID.WellOfFlame, new AOEShapeRect(41f, 10f));
class ScathingNet(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Stackmarker, AID.ScathingNet, 6f, 5.1f, 8, 8);
class PhantomFlurryTB(BossModule module) : Components.TankSwap(module, AID.PhantomFlurryVisual, AID.PhantomFlurryTB, AID.AutoAttack2, 3.5f, null, false);
class PhantomFlurryAOE(BossModule module) : Components.StandardAOEs(module, AID.PhantomFlurryAOE, new AOEShapeCone(41f, 90f.Degrees()));

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 597, NameID = 7702, Incomplete = true)]
public class Ex7Suzaku(ModuleInit init) : BossModule(init, new(100f, 100f), new ArenaBoundsCircle(19.5f)) // TODO: first shape of BMR's BuildArena; its shape not ported
{
    public static readonly ArenaBoundsCustom Phase2Bounds = new(20, new PolygonClipper().UnionAll(new PolygonClipper.Operand(CurveApprox.Donut(3.5f, 20f, 1 / 90f))));

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ScarletLady), ArenaColor.Vulnerable);
        Arena.Actors(Enemies((uint)OID.ScarletPlume), ArenaColor.Enemy);
    }
}
