namespace BossMod.Heavensward.Trial.T07Zurvan;

public enum OID : uint
{
    Boss = 0x1996,
    BossP2 = 0x1997,
    Infinity = 0x1998,
    ExecratedWill = 0x1999,
    ExecratedWit = 0x199A,
    ExecratedThew = 0x199C,
    Helper = 0x199D,
    ExecratedWitHelper = 0x19A,
    PlatformE = 0x1EA28A,
    PlatformN = 0x1EA28B,
    PlatformW = 0x1EA28C,
    FlamingHalberdVoidzone = 0x1EA2A4,
    IcyVoidzone = 0x1EA2A5,
    SouthernCrossVoidzone = 0x1EA2A6,
    FireTower = 0x1EA2A7,
    IceTower = 0x1EA2A8
}

public enum AID : uint
{
    AutoAttackP2 = 872,
    AutoAttackAdd = 6498,
    Soar = 7689,
    FlareStarVisual = 7710,
    FlareStar = 7711,
    ThePurge = 7712,
    Sarva1 = 7713,
    TwinSpiritFirst = 7714,
    TwinSpiritSecond = 7715,
    FlamingHalberd = 7716,
    DemonicDive = 7717,
    Sarva2 = 7719,
    IceAndFire = 7720,
    Ciclicle = 7723,
    SouthernCrossVisual = 7724,
    SouthernCross = 7725,
    Sarva3 = 7727,
    AhuraMazda = 7728,
    HardThrust = 7729,
    Berserk = 7730,
    MeracydianMeteor = 7731,
    Comet = 7732,
    Tyrfing = 7735,
    TyrfingRest = 7736,
    FireIII = 7737,
    MetalCutterP2 = 7738,
    WaveCannon = 7741,
    MetalCutterP1 = 7744,
    InfiniteFire = 7770,
    InfiniteIce = 7771,
    TheSouthStar = 7772,
    TheNorthStar = 7773,
    BrokenSeal = 7776
}

public enum SID : uint
{
    InfiniteFire = 1143,
    InfiniteIce = 1144
}

public enum IconID : uint
{
    FlamingHalberd = 44,
    DemonicDive = 62
}

class MetalCutterP1(BossModule module) : Components.Cleave(module, AID.MetalCutterP1, new AOEShapeCone(37.4f, 45f.Degrees()));
class MetalCutterP2(BossModule module) : Components.Cleave(module, AID.MetalCutterP2, new AOEShapeCone(35.3f, 45f.Degrees()), (uint)OID.BossP2);
class FlareStar(BossModule module) : Components.StandardAOEs(module, AID.FlareStar, 6f);
class TwinSpiritFirst(BossModule module) : Components.ChargeAOEs(module, AID.TwinSpiritFirst, 5);
class TwinSpiritSecond(BossModule module) : Components.ChargeAOEs(module, AID.TwinSpiritSecond, 5);
class DemonicDive(BossModule module) : Components.StackWithIcon(module, (uint)IconID.DemonicDive, AID.DemonicDive, 7f, 5.2f, 7);
class Ciclicle(BossModule module) : Components.StandardAOEs(module, AID.Ciclicle, new AOEShapeDonut(10f, 20f));
class SouthernCross(BossModule module) : Components.StandardAOEs(module, AID.SouthernCross, 6f);
class Comet(BossModule module) : Components.StandardAOEs(module, AID.Comet, 4f);
class MeracydianMeteor(BossModule module) : Components.CastHint(module, AID.MeracydianMeteor, "Kill the Execrated Wit!", true);
class Tyrfing(BossModule module) : Components.SingleTargetCast(module, AID.Tyrfing);
// TODO: FireIII (BMR Cleave) not ported
class WaveCannon(BossModule module) : Components.StandardAOEs(module, AID.WaveCannon, new AOEShapeRect(55.3f, 5f));

class FlamingHalberd(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.FlamingHalberd, AID.FlamingHalberd, 12f, 5.1f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.FlamingHalberd)
            Spreads.Clear();
    }
}

class FlamingHalberdVoidzone(BossModule module) : Components.Voidzone(module, 8, OID.FlamingHalberdVoidzone, a => a.EventState == 7);
class IcyVoidzone(BossModule module) : Components.Voidzone(module, 5, OID.IcyVoidzone, a => a.EventState == 7);
class SouthernCrossVoidzone(BossModule module) : Components.Voidzone(module, 6, OID.SouthernCrossVoidzone, a => a.EventState == 7);

class Platforms(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCone _shape = new(20f, 45f.Degrees());
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (state != 0x00040008u)
            return;
        Angle? dir = actor.OID switch
        {
            (uint)OID.PlatformE => 90f.Degrees(),
            (uint)OID.PlatformN => 180f.Degrees(),
            (uint)OID.PlatformW => -90f.Degrees(),
            _ => null
        };
        if (dir is Angle d)
            _aoes.Add(new(_shape, Arena.Center, d, WorldState.FutureTime(5f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.ThePurge)
            _aoes.Clear();
    }
}

// Infinite Fire players soak fire towers, Infinite Ice players soak ice towers
class BrokenSeal(BossModule module) : BossComponent(module)
{
    private readonly IReadOnlyList<Actor> _fireTowers = module.Enemies(OID.FireTower);
    private readonly IReadOnlyList<Actor> _iceTowers = module.Enemies(OID.IceTower);
    private const float Radius = 2;

    private IReadOnlyList<Actor>? Towers(Actor actor) => actor.FindStatus(SID.InfiniteFire) != null ? _fireTowers : actor.FindStatus(SID.InfiniteIce) != null ? _iceTowers : null;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var active = Towers(actor)?.Where(t => t.EventState != 7).ToList();
        if (active is { Count: > 0 } && !active.Any(t => actor.Position.InCircle(t.Position, Radius)))
            hints.Add("Soak the tower!");
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var own = Towers(pc);
        DrawTowers(_fireTowers, own == _fireTowers);
        DrawTowers(_iceTowers, own == _iceTowers);
    }

    private void DrawTowers(IReadOnlyList<Actor> towers, bool safe)
    {
        foreach (var t in towers.Where(t => t.EventState != 7))
            Arena.AddCircle(t.Position, Radius, safe ? ArenaColor.Safe : ArenaColor.Danger, 2);
    }
}

class T07ZurvanStates : StateMachineBuilder
{
    public T07ZurvanStates(BossModule module) : base(module)
    {
        SimplePhase(default, id => SimpleState(id, 10000f, "Enrage")
            .ActivateOnEnter<MetalCutterP1>()
            .ActivateOnEnter<MetalCutterP2>()
            .ActivateOnEnter<FlareStar>()
            .ActivateOnEnter<DemonicDive>()
            .ActivateOnEnter<Ciclicle>()
            .ActivateOnEnter<SouthernCross>()
            .ActivateOnEnter<Comet>()
            .ActivateOnEnter<MeracydianMeteor>()
            .ActivateOnEnter<Tyrfing>()
            .ActivateOnEnter<WaveCannon>()
            .ActivateOnEnter<FlamingHalberd>()
            .ActivateOnEnter<Platforms>()
            .ActivateOnEnter<TwinSpiritFirst>()
            .ActivateOnEnter<TwinSpiritSecond>()
            .ActivateOnEnter<FlamingHalberdVoidzone>()
            .ActivateOnEnter<IcyVoidzone>()
            .ActivateOnEnter<SouthernCrossVoidzone>()
            .ActivateOnEnter<BrokenSeal>(), "Single phase")
            .Raw.Update = () =>
            {
                var p2 = module.Enemies((uint)OID.BossP2);
                return module.PrimaryActor.IsDestroyed || p2.Count != 0 && p2[0].IsDead;
            };
    }
}

[ModuleInfo(Contributors = "LTS, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 223, NameID = 5567, Incomplete = true)]
public class T07Zurvan(ModuleInit init) : BossModule(init, default, new ArenaBoundsCircle(20f))
{
    private static readonly uint[] _adds = [(uint)OID.ExecratedWit, (uint)OID.ExecratedWill, (uint)OID.ExecratedThew];

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.ExecratedWit => 2,
                (uint)OID.ExecratedWill or (uint)OID.ExecratedThew => 1,
                _ => e.Priority
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.BossP2), ArenaColor.Enemy);
        Arena.Actors(_adds.SelectMany(Enemies), ArenaColor.Enemy);
    }
}
