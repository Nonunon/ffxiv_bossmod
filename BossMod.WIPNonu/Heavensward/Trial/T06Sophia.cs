namespace BossMod.Heavensward.Trial.T06Sophia;

public enum OID : uint
{
    Boss = 0x178A,
    Barbelo = 0x178B,
    TheSecondDemiurge = 0x178D,
    TheThirdDemiurge = 0x178E,
    TheFirstDemiurge = 0x178F,
    Helper1 = 0x19A,
    Helper2 = 0x1B2,
    ArenaTilt = 0x1EA12C,
    RingOfPain = 0x1EA199
}

public enum AID : uint
{
    AutoAttackBoss = 6534,
    AutoAttackFirst = 870,
    AutoAttackThird = 871,
    AutoAttackSecond = 872,
    QuasarVisual = 6510,
    QuasarMeteor = 6511,
    QuasarKnockbackShort = 6512,
    QuasarKnockbackLong = 6513,
    ThunderIII = 6514,
    AeroIII = 6515,
    ThunderII = 6516,
    DischordantDamnation1 = 6517,
    DischordantCleansing1 = 6518,
    DischordantDamnation2 = 6519,
    DischordantCleansing2 = 6520,
    DivineSpark = 6521,
    CureII = 6522,
    GnosticSpear = 6523,
    RingOfPain = 6524,
    VerticalKenoma = 6525,
    HorizontalKenoma = 6526,
    Revengeance = 6527,
    CloudyHeavens = 6528,
    ScalesOfWisdomStart = 6529,
    LightDew = 6530,
    BarbeloSeparate = 6531,
    BarbeloRejoin = 6532,
    Onrush = 6533,
    Cintamani = 6535,
    QuasarKnockbackMicro = 6537,
    QuasarTilt = 6732,
    QuasarProximity = 6792,
    ScalesOfWisdomRaidwide = 6881
}

public enum IconID : uint
{
    Pairs1 = 77,
    Pairs2 = 78
}

class ThunderIII(BossModule module) : Components.StandardAOEs(module, AID.ThunderIII, new AOEShapeDonut(5f, 20f));
class AeroIII(BossModule module) : Components.StandardAOEs(module, AID.AeroIII, 10f);
class ThunderII(BossModule module) : Components.StandardAOEs(module, AID.ThunderII, new AOEShapeCone(20f, 45f.Degrees()));
class QuasarProximity(BossModule module) : Components.StandardAOEs(module, AID.QuasarProximity, 15f);
class LightDew(BossModule module) : Components.GenericAOEs(module, AID.LightDew)
{
    private static readonly AOEShapeRect _shape = new(55f, 9f);
    private AOEInstance[] _aoe = [];
    private DateTime _pending;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void Update()
    {
        if (_pending != default && _aoe.Length == 0)
            Predict();
    }

    private void Predict()
    {
        var barbelo = Module.Enemies((uint)OID.Barbelo);
        if (barbelo.Count == 0)
            return;
        var b = barbelo[0];
        if (Math.Abs(b.Position.Z - Arena.Center.Z) < 12f)
            return;
        _aoe = [new(_shape, (b.Position - 3.1f * b.Rotation.ToDirection()), b.Rotation, _pending)];
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _aoe = [new(_shape, spell.LocXZ, spell.Rotation, Module.CastFinishAt(spell))];
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.BarbeloSeparate)
        {
            _pending = WorldState.FutureTime(5.1f);
            Predict();
        }
        else if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _aoe = [];
            _pending = default;
        }
    }
}

class Onrush(BossModule module) : Components.GenericAOEs(module, AID.Onrush)
{
    private static readonly AOEShapeRect _shape = new(55f, 8f);
    private AOEInstance[] _aoe = [];
    private bool _armed = true;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void Update()
    {
        var boss = Module.PrimaryActor;
        if (boss.IsTargetable)
        {
            _armed = true;
            return;
        }
        if (_armed && _aoe.Length == 0 && Math.Abs(boss.Position.X - Arena.Center.X) > 18f)
        {
            _aoe = [new(_shape, (boss.Position - 3f * boss.Rotation.ToDirection()), boss.Rotation, WorldState.FutureTime(3.1f))];
            _armed = false;
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _aoe = [new(_shape, spell.LocXZ, spell.Rotation, Module.CastFinishAt(spell))];
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _aoe = [];
            _armed = false;
        }
    }
}
class CloudyHeavens(BossModule module) : Components.RaidwideCast(module, AID.CloudyHeavens);
class DivineSpark(BossModule module) : Components.CastGaze(module, AID.DivineSpark);
class CureII(BossModule module) : Components.CastInterruptHint(module, AID.CureII);
class GnosticSpear(BossModule module) : Components.StandardAOEs(module, AID.GnosticSpear, new AOEShapeRect(20.75f, 2f));

class RingOfPainCast(BossModule module) : Components.StandardAOEs(module, AID.RingOfPain, 5);
class RingOfPain(BossModule module) : Components.VoidzoneAtCastTarget(module, 5, AID.RingOfPain, OID.RingOfPain, 1.7f, a => a.EventState == 7);

// wiki kill order: Second (heals, gaze) first, Third (ice puddles) next, First (parry) last
class SecondDemiurge(BossModule module) : Components.Adds(module, (uint)OID.TheSecondDemiurge, 3);
class ThirdDemiurge(BossModule module) : Components.Adds(module, (uint)OID.TheThirdDemiurge, 2);
class Demiurges(BossModule module) : Components.DirectionalParry(module, (uint)OID.TheFirstDemiurge, normalPriority: 1)
{
    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        var sides = (AID)spell.Action.ID switch
        {
            AID.VerticalKenoma => Side.Front | Side.Back,
            AID.HorizontalKenoma => Side.Left | Side.Right,
            _ => Side.None
        };
        if (sides != Side.None)
            PredictParrySide(caster.InstanceID, sides);
    }
}

// two colours of marker, each player has to stand next to someone of the other colour and away from their own
class Pairs(BossModule module) : BossComponent(module)
{
    private const float Radius = 4;
    private BitMask _players1;
    private BitMask _players2;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (!Raid.TryFindSlot(actor.InstanceID, out var slot))
            return;
        if (iconID == (uint)IconID.Pairs1)
            _players1.Set(slot);
        else if (iconID == (uint)IconID.Pairs2)
            _players2.Set(slot);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.DischordantDamnation1 or AID.DischordantCleansing1 or AID.DischordantDamnation2 or AID.DischordantCleansing2)
        {
            _players1.Reset();
            _players2.Reset();
        }
    }

    private bool AtRisk(int slot, Actor actor)
    {
        var same = _players1[slot] ? _players1 : _players2;
        var opposite = _players1[slot] ? _players2 : _players1;
        var paired = false;
        foreach (var (s, p) in Raid.WithSlot().Exclude(slot).InRadius(actor.Position, Radius))
        {
            if (same[s])
                return true;
            paired |= opposite[s];
        }
        return !paired;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if ((_players1 | _players2)[slot] && AtRisk(slot, actor))
            hints.Add("Stack with opposite color!");
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var all = _players1 | _players2;
        if (!all[pcSlot])
            return;
        foreach (var (s, p) in Raid.WithSlot().Exclude(pcSlot).IncludedInMask(all))
            Arena.AddCircle(p.Position, Radius, _players1[s] == _players1[pcSlot] ? ArenaColor.Danger : ArenaColor.Safe);
    }
}

// the scales tilt the whole arena towards the heavier side and everyone slides that way
abstract class Tilt(BossModule module, bool walls) : Components.Knockback(module, AID.QuasarTilt, stopAtWall: walls)
{
    protected const float DistanceShort = 19;
    protected const float DistanceLong = 25;
    protected float Distance;
    protected Angle Direction;
    protected DateTime Activation;

    public override IEnumerable<Source> Sources(int slot, Actor actor)
    {
        if (Distance > 0)
            yield return new(Module.Center, Distance, Activation, null, Direction, Kind.DirForward);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action == WatchedAction)
            Distance = 0;
    }
}

class ScalesOfWisdom(BossModule module) : Tilt(module, true)
{
    private bool _active;
    private int _tilts;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        switch ((AID)spell.Action.ID)
        {
            case AID.ScalesOfWisdomStart:
                _active = true;
                _tilts = 0;
                Distance = DistanceShort;
                Direction = -90.Degrees();
                Activation = WorldState.FutureTime(7.9f);
                break;
            case AID.QuasarTilt:
                if (_active && ++_tilts == 1)
                {
                    Distance = DistanceShort;
                    Direction = 90.Degrees();
                    Activation = WorldState.FutureTime(5);
                }
                break;
            case AID.ScalesOfWisdomRaidwide:
                _active = false;
                break;
        }
    }
}

// each meteor lands on one pan; one extra on a side is a short slide, two or more is a long one
class Quasar(BossModule module) : Tilt(module, false)
{
    private int _left;
    private int _right;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID != AID.QuasarMeteor)
            return;
        if (spell.LocXZ.X < Module.Center.X)
            ++_left;
        else
            ++_right;
        var diff = Math.Abs(_left - _right);
        Distance = diff == 0 ? 0 : diff == 1 ? DistanceShort : DistanceLong;
        Direction = (_left > _right ? -90 : 90).Degrees();
        Activation = Module.CastFinishAt(spell, 0.7f);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action == WatchedAction)
        {
            _left = 0;
            _right = 0;
        }
    }
}

class T06SophiaStates : StateMachineBuilder
{
    public T06SophiaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<RingOfPain>()
            .ActivateOnEnter<RingOfPainCast>()
            .ActivateOnEnter<Demiurges>()
            .ActivateOnEnter<SecondDemiurge>()
            .ActivateOnEnter<ThirdDemiurge>()
            .ActivateOnEnter<Pairs>()
            .ActivateOnEnter<ScalesOfWisdom>()
            .ActivateOnEnter<Quasar>()
            .ActivateOnEnter<ThunderIII>()
            .ActivateOnEnter<AeroIII>()
            .ActivateOnEnter<ThunderII>()
            .ActivateOnEnter<QuasarProximity>()
            .ActivateOnEnter<LightDew>()
            .ActivateOnEnter<Onrush>()
            .ActivateOnEnter<CloudyHeavens>()
            .ActivateOnEnter<DivineSpark>()
            .ActivateOnEnter<CureII>()
            .ActivateOnEnter<GnosticSpear>();
    }
}

[ModuleInfo(Contributors = "LTS, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 183, NameID = 5199, Incomplete = true)]
public class T06Sophia(ModuleInit init) : BossModule(init, default, new ArenaBoundsRect(20f, 15f));
