namespace BossMod.Heavensward.Extreme.Ex1Bismarck;

public enum OID : uint
{
    Boss = 0xEEC, // R6.000, x1
    Helper = 0xEED, // R0.500, x20
    VaporBubble = 0xEF0, // R1.200, x0 (spawn during fight)
    NatmaiiVundu = 0xEF1, // R2.000, x0 (spawn during fight)
    LanmaiiVundu = 0xEF2, // R1.500, x0 (spawn during fight)
    VukmaiiVundu = 0xEF3, // R1.300, x0 (spawn during fight)
    Sosanuwa = 0xEF4, // R3.500, x0 (spawn during fight)
    Ulsanuwa = 0xEF5, // R3.500, x0 (spawn during fight)
    FunnelCloud = 0xEF6, // R1.000, x0 (spawn during fight)
    MagitekFieldGenerator = 0xF60, // R1.000, x1
    ChitinCarapace = 0x1145, // R5.000, x1
    Corona = 0x1146, // R5.000, x1, Part type
    HelperB = 0x1214, // R0.500, x1
    Dragonkiller = 0x12EB, // R1.000, x2
    HelperC = 0x1303, // R1.000, x1
    SosanuwaHelper = 0x13C3, // R0.500, x0 (spawn during fight)
    FieldGeneratorSwitch = 0x1E9A25, // R0.500, x1, EventObj type
    DragonkillerNorth = 0x1E9A28, // R0.500, x1, EventObj type
    DragonkillerSouth = 0x1E9A29 // R0.500, x1, EventObj type
}

public enum AID : uint
{
    AutoAttackNatmaii = 870, // NatmaiiVundu->player, no cast, single-target
    AutoAttackAdds = 872, // LanmaiiVundu/Sosanuwa/Ulsanuwa->player, no cast, single-target

    CetaceanRageFirst = 4010, // Boss->self, 5.7s cast, range 50 circle
    BaleenBombVisual = 4011, // Boss->self, 2.7s cast, single-target
    RainStormVisual = 4012, // Boss->self, 2.7s cast, single-target
    PrimalTears = 4014, // Boss->self, 3.0s cast, range 8 circle
    SharpGustVisual = 4015, // Boss->self, 2.7s cast, single-target
    LightningBoltVisual = 4016, // Boss->self, 2.7s cast, single-target
    MagickedBubble = 4017, // Boss->self, no cast, single-target
    Writhe = 4018, // Boss->self, no cast, single-target
    WhaleSong = 4019, // Boss->self, no cast, single-target
    BreachBlast = 4020, // Boss->self, no cast, range 50 circle
    Windcaller = 4021, // Boss->self, 2.7s cast, single-target
    WaterCannon = 4024, // VaporBubble->player, no cast, range 3 circle
    DeathBlossom = 4025, // NatmaiiVundu->self, 2.2s cast, range 5 circle
    Morrowmotes = 4026, // NatmaiiVundu/LanmaiiVundu/VukmaiiVundu->self, no cast, single-target
    FallingSky = 4027, // LanmaiiVundu/VukmaiiVundu->self, 2.2s cast, range 5 circle
    HowlingWing = 4028, // LanmaiiVundu->self, 2.2s cast, range 30 width 6 rect
    PowerfulGust = 4029, // VukmaiiVundu->player, 0.7s cast, single-target
    ExtremeWind = 4030, // VukmaiiVundu->location, 2.2s cast, range 5 circle
    DryFin = 4031, // Sosanuwa->self, no cast, range 9+R cone
    DeadWind = 4032, // Sosanuwa->self, 2.7s cast, range 100 circle
    WetFin = 4033, // Ulsanuwa->self, no cast, range 9+R cone
    DeadWater = 4034, // Ulsanuwa->self, 2.7s cast, range 100 circle
    BaleenBomb = 4035, // Helper->location, 3.2s cast, range 5 circle
    VacuumWave = 4036, // Helper->self, no cast, range 100 circle
    AtmosphericDisruption = 4037, // Helper->self, no cast, single-target
    Shrug = 4038, // Helper->player, no cast, single-target
    BossVisual1 = 4039, // Boss->self, no cast, single-target
    BossVisual2 = 4040, // Boss->self, no cast, single-target
    BossVisual3 = 4041, // Boss->self, no cast, single-target
    HardsilverChain = 4042, // Dragonkiller->self, no cast, single-target
    RainStorm = 4069, // Helper->self, 2.7s cast, range 50 circle
    Thunderhead = 4070, // Helper->location, 2.7s cast, range 5 circle
    LightningBolt = 4071, // Helper->location, 3.7s cast, range 4 circle
    SharpGust = 4705, // Helper->self, 2.7s cast, range 50 circle, knockback 12 forward
    FunnelCloudHit = 4765, // Helper->self, no cast, range 4 circle
    MagitekField = 4778, // MagitekFieldGenerator->self, no cast, single-target
    ThunderheadVisual = 4906, // Boss->self, 2.7s cast, single-target
    CetaceanRage = 4918, // Boss->self, 5.7s cast, range 50 circle
    Reflect = 5050, // SosanuwaHelper->player, no cast, single-target
    BreachBlastRepeat = 5061, // Helper->self, no cast, range 50 circle
    AtmosphericDisruptionLand = 5063 // Helper->player, no cast, single-target
}

public enum SID : uint
{
    VulnerabilityDown = 350, // none->Sosanuwa/Ulsanuwa
    Turbulence = 716, // Helper->player, extra=0x1-0x5
    WillOfTheWind = 717, // Sosanuwa->player
    WillOfTheWater = 718, // Ulsanuwa->player
    Whaleback = 719 // none->player
}

public enum TetherID : uint
{
    SanuwaLink = 35, // Sosanuwa->Ulsanuwa
    DragonkillerA = 39, // Dragonkiller->Boss
    DragonkillerB = 40 // Dragonkiller->Boss
}

class BaleenBomb(BossModule module) : Components.StandardAOEs(module, AID.BaleenBomb, 5f);
class LightningBolt(BossModule module) : Components.StandardAOEs(module, AID.LightningBolt, 4f);
class Thunderhead(BossModule module) : Components.StandardAOEs(module, AID.Thunderhead, 5f);
class HowlingWing(BossModule module) : Components.StandardAOEs(module, AID.HowlingWing, new AOEShapeRect(30f, 3f));
class ExtremeWind(BossModule module) : Components.StandardAOEs(module, AID.ExtremeWind, 5f);
class FallingSky(BossModule module) : Components.StandardAOEs(module, AID.FallingSky, 5f);
class DeathBlossom(BossModule module) : Components.StandardAOEs(module, AID.DeathBlossom, 5f);
class RainStorm(BossModule module) : Components.StandardAOEs(module, AID.RainStorm, new AOEShapeDonut(6f, 50f));
class CetaceanRageFirst(BossModule module) : Components.RaidwideCast(module, AID.CetaceanRageFirst);
class CetaceanRage(BossModule module) : Components.RaidwideCast(module, AID.CetaceanRage);
class PowerfulGust(BossModule module) : Components.SingleTargetCast(module, AID.PowerfulGust);
class DryFin(BossModule module) : Components.Cleave(module, AID.DryFin, new AOEShapeCone(12.5f, 45f.Degrees()), (uint)OID.Sosanuwa);
class WetFin(BossModule module) : Components.Cleave(module, AID.WetFin, new AOEShapeCone(12.5f, 45f.Degrees()), (uint)OID.Ulsanuwa);
// TODO: FunnelCloud (BMR Voidzone) not ported

class PrimalTears(BossModule module) : Components.GenericAOEs(module, AID.PrimalTears)
{
    private static readonly AOEShapeCircle _shape = new(8f);
    private AOEInstance[] _aoe = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _aoe = [new(_shape, Ex1Bismarck.IslandCenter, default, Module.CastFinishAt(spell, 0.3f))];
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _aoe = [];
    }
}

// TODO: SharpGust (BMR KnockbackFromCastTarget) not ported

class DeadWindWater(BossModule module) : BossComponent(module)
{
    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.FindStatus((uint)SID.WillOfTheWind) != null)
            hints.Add("Will of the Wind: attack Ul'sanuwa (water), not So'sanuwa!", false);
        else if (actor.FindStatus((uint)SID.WillOfTheWater) != null)
            hints.Add("Will of the Water: attack So'sanuwa (wind), not Ul'sanuwa!", false);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var forbidden = actor.FindStatus((uint)SID.WillOfTheWind) != null ? (uint)OID.Sosanuwa : actor.FindStatus((uint)SID.WillOfTheWater) != null ? (uint)OID.Ulsanuwa : 0u;
        if (forbidden == 0u)
            return;
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            if (e.Actor.OID == forbidden)
                e.Priority = AIHints.Enemy.PriorityForbidden;
        }
    }
}

class SanuwaSeparation(BossModule module) : BossComponent(module)
{
    private const float MinDistance = 15f;

    private Actor? Dry => Ex1Bismarck.FirstAlive(Module, (uint)OID.Sosanuwa);
    private Actor? Wet => Ex1Bismarck.FirstAlive(Module, (uint)OID.Ulsanuwa);

    private static Actor? OtherSanuwa(Actor tank, Actor? dry, Actor? wet)
    {
        if (dry == null || wet == null)
            return null;
        return dry.TargetID == tank.InstanceID ? wet : wet.TargetID == tank.InstanceID ? dry : null;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var dry = Dry;
        var wet = Wet;
        if (OtherSanuwa(actor, dry, wet) != null && (dry!.Tether.ID == (uint)TetherID.SanuwaLink || dry.Position.InCircle(wet!.Position, MinDistance)))
            hints.Add("Pull the sanuwas apart!");
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        var dry = Dry;
        if (dry != null && Wet != null)
            hints.Add(dry.Tether.ID == (uint)TetherID.SanuwaLink ? "Sanuwas linked: they take less damage!" : "Keep the sanuwas apart");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (OtherSanuwa(actor, Dry, Wet) is not Actor other)
            return;
        hints.AddForbiddenZone(ShapeDistance.Circle(other.Position, MinDistance));
        if (hints.FindEnemy(other) is AIHints.Enemy e)
        {
            e.Priority = AIHints.Enemy.PriorityUndesirable;
            e.ShouldBeTanked = false;
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (OtherSanuwa(pc, Dry, Wet) is Actor other)
            Arena.AddCircle(other.Position, MinDistance, ArenaColor.Danger);
    }
}

// TODO: Weather (BMR BossComponent) not ported

class Writhe(BossModule module) : BossComponent(module)
{
    public bool Active;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.Writhe:
                Active = true;
                break;
            case (uint)AID.Shrug:
                Active = false;
                break;
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Active && actor.FindStatus((uint)SID.Whaleback) != null)
            hints.Add("Bismarck is shaking: get off its back now!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Active)
            hints.ActionsToExecute.Push(ActionID.MakeSpell(ClassShared.AID.Sprint), actor, ActionQueue.Priority.High);
    }
}

class Whaleback(BossModule module) : BossComponent(module)
{
    private static readonly WPos _backCenter = new(6f, -6f);

    private bool ShellUp => (Ex1Bismarck.AnyTargetable(Module, (uint)OID.ChitinCarapace) || Ex1Bismarck.AnyTargetable(Module, (uint)OID.Corona)) && !(Module.FindComponent<Writhe>()?.Active ?? false);

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.FindStatus((uint)SID.Whaleback) == null && ShellUp)
            hints.Add("Get on Bismarck's back!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (actor.FindStatus((uint)SID.Whaleback) == null && ShellUp)
            hints.AddForbiddenZone(ShapeDistance.InvertedCircle(_backCenter, 5f));
    }
}

class DeckArena(BossModule module) : BossComponent(module)
{
    public override void Update()
    {
        var shellUp = Module.Enemies(OID.Dragonkiller).Any(c => c.Tether.ID != 0) && !(Module.FindComponent<Writhe>()?.Active ?? false);
        var bounds = shellUp ? Ex1Bismarck.ShellBounds : Ex1Bismarck.DeckBounds;
        if (!ReferenceEquals(Arena.Bounds, bounds))
            Arena.Bounds = bounds;
    }
}

// TODO: Interactables (BMR BossComponent) not ported

class BismarckAdds(BossModule module) : Components.AddsMulti(module, [(uint)OID.LanmaiiVundu, (uint)OID.VukmaiiVundu, (uint)OID.Sosanuwa, (uint)OID.Ulsanuwa,
(uint)OID.ChitinCarapace, (uint)OID.Corona], 1)
{
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        hints.PrioritizeTargetsByOID((uint)OID.NatmaiiVundu, 2);
    }
}

class Ex1BismarckStates : StateMachineBuilder
{
    public Ex1BismarckStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DeckArena>()
            .ActivateOnEnter<Writhe>()
            .ActivateOnEnter<BaleenBomb>()
            .ActivateOnEnter<LightningBolt>()
            .ActivateOnEnter<Thunderhead>()
            .ActivateOnEnter<HowlingWing>()
            .ActivateOnEnter<ExtremeWind>()
            .ActivateOnEnter<FallingSky>()
            .ActivateOnEnter<DeathBlossom>()
            .ActivateOnEnter<RainStorm>()
            .ActivateOnEnter<PrimalTears>()
            .ActivateOnEnter<CetaceanRageFirst>()
            .ActivateOnEnter<CetaceanRage>()
            .ActivateOnEnter<PowerfulGust>()
            .ActivateOnEnter<DryFin>()
            .ActivateOnEnter<WetFin>()
            .ActivateOnEnter<DeadWindWater>()
            .ActivateOnEnter<SanuwaSeparation>()
            .ActivateOnEnter<Whaleback>()
            .ActivateOnEnter<BismarckAdds>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 89, NameID = 3649, Incomplete = true)]
public class Ex1Bismarck(ModuleInit init) : BossModule(init, IslandCenter, DeckBounds)
{
    public static readonly WPos IslandCenter = new(-15, 0);

    private static readonly WPos[] _deck = [
        new(-15, 19.1f), new(-11.7f, 18.5f), new(-9.9f, 13.9f), new(-5.7f, 16.2f), new(-3.1f, 14.2f), new(-1.7f, 11.2f), new(-1, 8.1f), new(-0.7f, 5.2f),
        new(-3, 2.1f), new(-2.6f, 0), new(-0.5f, -2.6f), new(-1.5f, -4.9f), new(-1.1f, -8), new(-2.1f, -10.8f), new(-3.9f, -13.3f), new(-6.4f, -14.8f),
        new(-9.1f, -16.3f), new(-12, -17.1f), new(-15, -17.9f), new(-18, -17), new(-21.3f, -17.3f), new(-24.2f, -16), new(-26.7f, -14), new(-27.7f, -10.6f),
        new(-28.3f, -7.7f), new(-29.3f, -5.2f), new(-29.7f, -2.6f), new(-30.1f, 0), new(-30.7f, 2.8f), new(-30, 5.4f), new(-28.5f, 7.8f), new(-26.7f, 9.8f),
        new(-25.2f, 12.2f), new(-23.3f, 14.3f), new(-21, 16.5f), new(-18.3f, 18.5f)];
    private static readonly WPos[] _back = [new(-3, -24), new(10, -24), new(14, -20), new(15, -10), new(16, -2), new(14, 6), new(10, 10),
        new(4, 10), new(1, 4), new(-1, -4), new(-5, -6), new(-5, -16)];

    public static readonly ArenaBoundsCustom DeckBounds = Build(_deck);
    public static readonly ArenaBoundsCustom ShellBounds = Build(_deck, _back);

    private static ArenaBoundsCustom Build(params WPos[][] parts)
    {
        var op = new PolygonClipper.Operand();
        foreach (var p in parts)
            op.AddContour(p.Select(v => v - IslandCenter));
        return new(32, new PolygonClipper().UnionAll(op));
    }

    public static Actor? FirstAlive(BossModule module, uint oid) => module.Enemies(oid).FirstOrDefault(a => !a.IsDead);
    public static bool AnyTargetable(BossModule module, uint oid) => module.Enemies(oid).Any(a => a.IsTargetable);

    protected override bool CheckPull() => Raid.WithoutSlot().Any(p => p.InCombat);
}
