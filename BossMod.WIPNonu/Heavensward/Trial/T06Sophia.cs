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

// TODO: RingOfPain (BMR VoidzoneAtCastTarget) not ported; the lingering voidzone is not drawn, only the cast
class RingOfPain(BossModule module) : Components.StandardAOEs(module, AID.RingOfPain, 5);

// TODO: Demiurges (BMR DirectionalParry) not ported

// TODO: Pairs (BMR BossComponent) not ported

// TODO: Tilt (BMR GenericKnockback) not ported

// TODO: ScalesOfWisdom (BMR Tilt) not ported

// TODO: Quasar (BMR Tilt) not ported

class T06SophiaStates : StateMachineBuilder
{
    public T06SophiaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<RingOfPain>()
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
