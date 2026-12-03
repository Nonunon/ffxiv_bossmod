namespace BossMod.Stormblood.Trial.T08Suzaku;

public enum OID : uint
{
    Boss = 0x2459, // R2.800-6.930, x1
    Helper = 0x233C, // R0.500, x8, 523 type

    Actor1ea9ff = 0x1EA9FF, // R0.500, x0 (spawn during fight), EventObj type
    RapturousEcho = 0x245C, // R1.500, x0 (spawn during fight)
    Towers = 0x1EA9FF, // R0.500, x0 (spawn during fight), EventObj type
    ScarletLady = 0x245A, // R1.120, x4
    ScarletPlume = 0x245B, // R1.500, x0 (spawn during fight)
    SongOfDurance = 0x2463, // R1.500, x0 (spawn during fight)
    SongOfFire = 0x2460, // R1.500, x0 (spawn during fight)
    SongOfOblivion = 0x2462, // R1.500, x0 (spawn during fight)
    SongOfSorrow = 0x2461, // R1.500, x0 (spawn during fight)
    Suzaku1 = 0x245F, // R2.100, x4
    Suzaku2 = 0x2570, // R1.000, x0 (spawn during fight)
}

public enum AID : uint
{
    AutoAttack = 871, // Boss->player, no cast, single-target
    ScarletLadyAuto = 14065, // ScarletLady->player, no cast, single-target
    AutoAttack2 = 12863, // Boss->player, no cast, single-target

    ScreamsOfTheDamned = 12833, // Boss->self, 3.0s cast, range 40 circle // Raidwide
    SouthronStar = 12852, // Boss->self, 4.0s cast, range 41 circle // Raidwide
    AshesToAshes = 12831, // ScarletLady->self, 3.0s cast, range 40 circle // Raidwide
    ScarletFever = 12844, // Helper->self, 7.0s cast, range 41 circle // Raidwide

    RuthlessRefrain = 12848, // Boss->self, 4.0s cast, range 41 circle // Knockback

    Cremate = 12832, // Boss->player, 3.0s cast, single-target // Tankbuster

    PhantomFlurryVisual = 12849, // Boss->self, 4.0s cast, single-target
    PhantomFlurryTankbuster = 12850, // Helper->players, no cast, single-target // Tankbuster
    PhantomFlurryAOE = 12851, // Helper->self, 6.0s cast, range 41 180-degree cone

    IncandescentInterlude = 12860, // Boss->self, 4.0s cast, single-target // Towers
    Rekindle = 12853, // Helper->player, no cast, range 6 circle // Spread

    EternalFlame = 12834, // Boss->self, 3.0s cast, range 80 circle // summons ScarletLady
    PhoenixDown = 12836, // Boss->self, 3.0s cast, single-target

    Burn = 12861, // Helper->self, no cast, range 4 circle
    Immolate = 12862,
    FleetingSummer = 12835, // Boss->self, 3.0s cast, range 40 90-degree cone
    Hotspot = 12856, // Helper->self, 0.9s cast, range 21 ?-degree cone

    ScarletHymn1 = 12840, // RapturousEcho->player, no cast, single-target
    ScarletHymn2 = 12855, // Boss->self, no cast, single-target

    Swoop = 12859, // Suzaku1->self, 3.0s cast, range 55 width 6 rect
    UnknownSpell = 12846, // Boss->location, no cast, single-target

    UnknownWeaponskill1 = 12838, // Boss->self, no cast, single-target
    UnknownWeaponskill2 = 12841, // RapturousEcho->Suzaku2, no cast, single-target
    UnknownWeaponskill3 = 12857, // Boss->self, no cast, single-target
    UnknownWeaponskill4 = 12858, // Boss->self, no cast, single-target
    UnknownWeaponskill5 = 13445, // Boss->self, no cast, single-target
    UnknownWeaponskill6 = 13446, // Boss->self, no cast, single-target

    WellOfFlame = 12854, // Boss->self, 4.0s cast, range 41 width 20 rect
    WingAndAPrayer = 12837, // ScarletPlume->self, 15.0s cast, range 9 circle
}

public enum SID : uint
{
    PrimaryTarget = 1689, // ScarletLady->player, extra=0x0
    Burns = 530, // ScarletLady->player, extra=0x1
    HPBoost = 586, // none->ScarletLady, extra=0x1/0x2
    VulnerabilityUp = 202, // Boss/Helper->player, extra=0x1
    Suppuration = 375, // ScarletLady->player, extra=0x1
    Weakness = 43, // none->player, extra=0x0
    Transcendent = 418, // none->player, extra=0x0
    LovesTrueForm = 1630, // Boss->Boss, extra=0xC6
    DamageUp = 505, // RapturousEcho->player, extra=0x1/0x2/0x3/0x4/0x5/0x6/0x7
    Stun = 149, // Helper->player, extra=0x0
}

public enum IconID : uint
{
    Icon381 = 381, // player
    Spreadmarker = 139, // player
}

public enum TetherID : uint
{
    Tether79 = 79, // Suzaku1->Boss
}

class T08SuzakuStates : StateMachineBuilder
{
    public T08SuzakuStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ScreamsOfTheDamned>()
            .ActivateOnEnter<SouthronStar>()
            .ActivateOnEnter<AshesToAshes>()
            .ActivateOnEnter<ScarletFeverAOE>()
            .ActivateOnEnter<RuthlessRefrain>()
            .ActivateOnEnter<Cremate>()
            .ActivateOnEnter<PhantomFlurryTankbuster>()
            .ActivateOnEnter<PhantomFlurryAOE>()
            .ActivateOnEnter<FleetingSummer>()
            .ActivateOnEnter<Hotspot>()
            .ActivateOnEnter<Swoop>()
            .ActivateOnEnter<WellOfFlame>()
            .ActivateOnEnter<ScarletFever>()
            .ActivateOnEnter<Rekindle>()
            .ActivateOnEnter<WingAndAPrayer>()
            .ActivateOnEnter<ScarletLady>()
            .ActivateOnEnter<ScarletPlume>()
            .ActivateOnEnter<IncandescentInterlude>();
    }
}

class ScarletFever(BossModule module) : BossComponent(module)
{
    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.ScarletFever)
            Arena.Bounds = T08Suzaku.Phase2Arena;
    }
}

class ScreamsOfTheDamned(BossModule module) : Components.RaidwideCast(module, AID.ScreamsOfTheDamned);
class SouthronStar(BossModule module) : Components.RaidwideCast(module, AID.SouthronStar);
class AshesToAshes(BossModule module) : Components.RaidwideCast(module, AID.AshesToAshes);
class ScarletFeverAOE(BossModule module) : Components.RaidwideCast(module, AID.ScarletFever);

class RuthlessRefrain(BossModule module) : Components.KnockbackFromCastTarget(module, AID.RuthlessRefrain, 8);
class Cremate(BossModule module) : Components.SingleTargetCast(module, AID.Cremate);
class PhantomFlurryTankbuster(BossModule module) : Components.SingleTargetCastDelay(module, AID.PhantomFlurryVisual, AID.PhantomFlurryTankbuster, 0f);
class PhantomFlurryAOE(BossModule module) : Components.StandardAOEs(module, AID.PhantomFlurryAOE, new AOEShapeCone(41, 90.Degrees()));
class FleetingSummer(BossModule module) : Components.StandardAOEs(module, AID.FleetingSummer, new AOEShapeCone(40, 45.Degrees()));
class Hotspot(BossModule module) : Components.StandardAOEs(module, AID.Hotspot, new AOEShapeCone(21, 60.Degrees()));
class Swoop(BossModule module) : Components.StandardAOEs(module, AID.Swoop, new AOEShapeRect(55, 3));
class Rekindle(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Spreadmarker, AID.Rekindle, 6f, 5f);
class WingAndAPrayer(BossModule module) : Components.StandardAOEs(module, AID.WingAndAPrayer, 9f);
class ScarletLady(BossModule module) : Components.Adds(module, (uint)OID.ScarletLady, 1);
class ScarletPlume(BossModule module) : Components.Adds(module, (uint)OID.ScarletPlume, 1);

// Incandescent Interlude: 1-2 soakers per tower, all go off together (Burn when soaked, Immolate when not)
class IncandescentInterlude(BossModule module) : Components.GenericTowers(module)
{
    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.Towers)
            Towers.Add(new(actor.Position, 4f, 1, 2, activation: WorldState.FutureTime(9.8f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.Burn or (uint)AID.Immolate)
            Towers.Clear();
    }
}

class WellOfFlame(BossModule module) : Components.StandardAOEs(module, AID.WellOfFlame, new AOEShapeRect(41, 10));

[ModuleInfo(Contributors = "The Combat Reborn Team, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 596, NameID = 6221, Incomplete = true)]
public class T08Suzaku(ModuleInit init) : BossModule(init, ArenaCenter, new ArenaBoundsCircle(20))
{
    private static readonly WPos ArenaCenter = new(100, 100);
    public static readonly ArenaBoundsCustom Phase2Arena = new(20, new PolygonClipper().UnionAll(new PolygonClipper.Operand(CurveApprox.Donut(4, 20, 1 / 90f))));
}
