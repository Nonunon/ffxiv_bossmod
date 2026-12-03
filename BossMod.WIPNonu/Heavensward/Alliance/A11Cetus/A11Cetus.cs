namespace BossMod.Heavensward.Alliance.A11Cetus;

public enum OID : uint
{
    Boss = 0x13F7,
    Cetus = 0x13FB,
    Actor1401 = 0x1401,
    HybodusPup = 0x13F9,
    Hybodus = 0x13F8,
    Hydrocore = 0x13FA,
    Hydrosphere = 0xEEE,
    WaterPuddle = 0x1E9E3D,
}

public enum AID : uint
{
    AutoAttack1 = 872,
    AutoAttack2 = 870,

    BiteAndRun = 5166,
    BodySlam = 5158,
    ElectricSwipe = 5156,
    ElectricWhorl = 5161,
    Expulsion = 5160,
    FeedingCall1 = 5163,
    FeedingCall2 = 5395,
    FeedingCall3 = 5164,
    Hydrobomb = 5162,
    Hydrocannon = 5155,
    Immersion = 5159,
    Jaws = 5165,
    Symbiosis = 5157,
    Water = 5168,
}

public enum SID : uint
{
    Paralysis = 17,
    Dropsy1 = 272,
    Hover = 412,
    Electrocution = 271,
    Stun1 = 149,
    Dropsy2 = 531,
    Throttle = 938,
    VulnerabilityDown = 406,
    Windburn = 269,
    Stun2 = 2,
    Invincibility = 1570,
}

public enum IconID : uint
{
    Icon20 = 20,
}

public enum TetherID : uint
{
    Tether3 = 3,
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
            .ActivateOnEnter<BiteAndRun>()
            .ActivateOnEnter<Hydrocannon>()
            .ActivateOnEnter<WaterPuddle>()
            .ActivateOnEnter<HydrobombBait>()
            .ActivateOnEnter<HydrobombAOE>()
            .ActivateOnEnter<HydrosphereTether>()
            .ActivateOnEnter<Adds>();
    }
}

class ElectricSwipe(BossModule module) : Components.StandardAOEs(module, AID.ElectricSwipe, new AOEShapeCone(25f, 30f.Degrees()));
class BodySlam(BossModule module) : Components.StandardAOEs(module, AID.BodySlam, 10f);
class Immersion(BossModule module) : Components.RaidwideCast(module, AID.Immersion);
class ElectricWhorl(BossModule module) : Components.StandardAOEs(module, AID.ElectricWhorl, new AOEShapeDonut(7f, 60f));
class ExpulsionAOE(BossModule module) : Components.StandardAOEs(module, AID.Expulsion, 14f);
class ExpulsionKnockback(BossModule module) : Components.KnockbackFromCastTarget(module, AID.Expulsion, 18f, shape: new AOEShapeCircle(14f), stopAtWall: true);
class BiteAndRun(BossModule module) : Components.ChargeAOEs(module, AID.BiteAndRun, 2.5f);
class Hydrocannon(BossModule module) : Components.Cleave(module, AID.Hydrocannon, new AOEShapeRect(30f, 3f), activeWhileCasting: false);

class WaterPuddle(BossModule module) : Components.Voidzone(module, 4f, (uint)OID.WaterPuddle, e => e.EventState == 7);

class HydrobombBait(BossModule module) : Components.GenericBaitAway(module)
{
    private static readonly AOEShapeRect _shape = new(50f, 10f);

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Icon20)
            CurrentBaits.Add(new(Module.PrimaryActor, actor, _shape, WorldState.FutureTime(6.2f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Hydrobomb)
            CurrentBaits.Clear();
    }

    public override void Update()
    {
        if (CurrentBaits.Count > 0 && WorldState.CurrentTime > CurrentBaits[0].Activation.AddSeconds(2f))
            CurrentBaits.Clear();
    }
}

class HydrobombAOE(BossModule module) : Components.GenericAOEs(module)
{
    private readonly List<AOEInstance> _aoes = [];
    private int _count;
    private WPos _firstPos;
    private static readonly AOEShapeCircle _shape = new(10f);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void Update()
    {
        if (_aoes.Count > 0 && WorldState.CurrentTime > _aoes[^1].Activation.AddSeconds(2f))
        {
            _aoes.Clear();
            _count = 0;
        }
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Icon20)
        {
            _count = 0;
            _aoes.Clear();
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Hydrobomb)
        {
            if (_count == 0)
            {
                _firstPos = caster.Position;
                var dir = Module.PrimaryActor.Rotation.ToDirection();
                for (var i = 1; i <= 5; ++i)
                    _aoes.Add(new(_shape, (caster.Position + i * 8f * dir), default, WorldState.FutureTime(i * 1.6f)));
            }
            else if (_count == 1)
            {
                _aoes.Clear();
                var delta = caster.Position - _firstPos;
                var dir = delta.LengthSq() > 0.01f ? delta.Normalized() : Module.PrimaryActor.Rotation.ToDirection();
                for (var i = 1; i <= 4; ++i)
                    _aoes.Add(new(_shape, (caster.Position + i * 8f * dir), default, WorldState.FutureTime(i * 1.6f)));
            }
            else if (_aoes.Count > 0)
            {
                _aoes.RemoveAt(0);
            }

            ++_count;
            if (_count >= 6)
            {
                _count = 0;
                _aoes.Clear();
            }
        }
    }
}

class HydrosphereTether(BossModule module) : BossComponent(module)
{
    private readonly List<(Actor source, ulong targetId)> _tethers = [];

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID != (uint)TetherID.Tether3)
            return;

        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            if (_tethers[i].source == source)
            {
                _tethers[i] = (source, tether.Target);
                return;
            }
        }
        _tethers.Add((source, tether.Target));
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID != (uint)TetherID.Tether3)
            return;

        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            if (_tethers[i].source == source)
                _tethers.RemoveAt(i);
        }
    }

    public override void Update()
    {
        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            var (s, targetId) = _tethers[i];
            if (s.IsDeadOrDestroyed || (WorldState.Actors.Find(targetId) is { } tid && tid.IsDeadOrDestroyed))
                _tethers.RemoveAt(i);
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (s, targetId) = _tethers[i];
            if (WorldState.Actors.Find(targetId) is { } t)
                Arena.AddLine(s.Position, t.Position, ArenaColor.Danger);
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_tethers.Count > 0)
            hints.Add("Kill tethered Hydrospheres!");
    }
}

class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Hydrocore, (uint)OID.Hydrosphere, (uint)OID.Hybodus, (uint)OID.HybodusPup]);

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 120, NameID = 4613, Incomplete = true)]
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

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.Hydrosphere => 2,
                (uint)OID.Hydrocore or (uint)OID.Hybodus or (uint)OID.HybodusPup => 1,
                _ => 0
            };
        }
    }
}
