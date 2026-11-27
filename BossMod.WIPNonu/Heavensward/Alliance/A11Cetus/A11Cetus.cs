namespace BossMod.Heavensward.Alliance.A11Cetus;

public enum OID : uint
{
    Boss = 0x13F7, // R8.000, x?
    Cetus = 0x13FB, // R0.500, x?, mixed types
    Actor1401 = 0x1401, // R8.000, x?
    HybodusPup = 0x13F9, // R1.950, x?
    Hybodus = 0x13F8, // R3.300, x?
    Hydrocore = 0x13FA, // R2.400, x?
    Hydrosphere = 0xEEE, // R1.600, x?
}

public enum AID : uint
{
    AutoAttack1 = 872, // Boss->player, no cast, single-target
    AutoAttack2 = 870, // Hybodus->player, no cast, single-target

    BiteAndRun = 5166, // HybodusPup->player, 15.0s cast, width 5 rect charge
    BodySlam = 5158, // Boss->location, 4.0s cast, range 10 circle
    ElectricSwipe = 5156, // Boss->self, 2.5s cast, range 17+R 60-degree cone
    ElectricWhorl = 5161, // Boss->self, 4.0s cast, range 60 circle
    Expulsion = 5160, // Boss->self, 3.0s cast, range 6+R circle
    FeedingCall1 = 5163, // Boss->self, no cast, ???
    FeedingCall2 = 5395, // Cetus->self, no cast, ???
    FeedingCall3 = 5164, // Cetus->self, no cast, ???
    Hydrobomb = 5162, // Cetus->self, no cast, range 10 circle
    Hydrocannon = 5155, // Boss->self, no cast, range 22+R width 6 rect
    Immersion = 5159, // Boss->self, 3.0s cast, range 80+R circle
    Jaws = 5165, // Hybodus->player, no cast, single-target
    Symbiosis = 5157, // Boss->self, 2.0s cast, single-target // Ads summon
    Water = 5168, // Hydrocore->player, 1.0s cast, single-target
}

public enum SID : uint
{
    Paralysis = 17, // Boss->player, extra=0x0
    Dropsy1 = 272, // none->player, extra=0x0
    Hover = 412, // none->Boss/Cetus, extra=0x0
    Electrocution = 271, // Boss->player, extra=0x0
    Stun1 = 149, // none->player, extra=0x0
    Dropsy2 = 531, // none->player, extra=0x1/0x2/0x3
    Throttle = 938, // none->player, extra=0x0
    VulnerabilityDown = 406, // none->Hydrocore, extra=0x4/0x3/0x2/0x1
    Windburn = 269, // Boss->player, extra=0x0
    Stun2 = 2, // Boss->player, extra=0x0
    Invincibility = 1570, // none->player, extra=0x0
}

public enum IconID : uint
{
    Icon20 = 20, // player
}

public enum TetherID : uint
{
    Tether3 = 3, // Hydrosphere->Hydrocore
}

class A11CetusStates : StateMachineBuilder
{
    public A11CetusStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ElectricSwipe>()
            .ActivateOnEnter<BodySlam>()
            .ActivateOnEnter<Immersion>()
            .ActivateOnEnter<ElectricWhorl>()
            .ActivateOnEnter<ExpulsionAOE>()
            .ActivateOnEnter<ExpulsionKnockback>()
            .ActivateOnEnter<BiteAndRun>();
    }
}

class ElectricSwipe(BossModule module) : Components.StandardAOEs(module, AID.ElectricSwipe, new AOEShapeCone(25, 30.Degrees()));
class BodySlam(BossModule module) : Components.StandardAOEs(module, AID.BodySlam, 10);
class Immersion(BossModule module) : Components.RaidwideCast(module, AID.Immersion);
class ElectricWhorl(BossModule module) : Components.StandardAOEs(module, AID.ElectricWhorl, new AOEShapeDonut(7, 60));
class ExpulsionAOE(BossModule module) : Components.StandardAOEs(module, AID.Expulsion, 14);
class ExpulsionKnockback(BossModule module) : Components.KnockbackFromCastTarget(module, AID.Expulsion, 30, stopAtWall: true);
class BiteAndRun(BossModule module) : Components.ChargeAOEs(module, AID.BiteAndRun, 2.5f);

[ModuleInfo(Contributors = "The Combat Reborn Team, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 120, NameID = 4613, Incomplete = true)]
public class A11Cetus(ModuleInit init) : BossModule(init, new(-288, 0), new ArenaBoundsCircle(30))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.HybodusPup), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Hybodus), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Hydrosphere), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Hydrocore), ArenaColor.Enemy);
    }
}
