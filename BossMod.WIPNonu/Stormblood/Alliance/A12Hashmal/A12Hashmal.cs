namespace BossMod.Stormblood.Alliance.A12Hashmal;

public enum OID : uint
{
    Boss = 0x1F83,
    CommandTower1 = 0x18D6,
    LinaMewrilah = 0x23E,
    CommandTower2 = 0x1F86,
    SandSphere = 0x1F84,
    PennantstoneGolem = 0x1F85,
    ControlTowerObject = 0x1EA7DF,
    EarthHammerObject = 0x1EA7E1,
    TowerCollision = 0x1EA1A1,
}

public enum AID : uint
{
    AutoAttack = 870,

    ControlTower1 = 9665,
    ControlTower2 = 9666,
    CommandTower3 = 9660,
    CommandTower4 = 9838,

    EarthHammer = 9675,
    EarthShaker = 9672,
    ExtremeEdge1 = 9680,
    ExtremeEdge2 = 9678,
    FallingRock = 9683,
    FallingBoulder = 9682,
    Hammerfall = 9676,
    Impact = 9671,
    JaggedEdge = 9677,
    Landwaster1 = 9669,
    Landwaster2 = 9670,
    QuakeIV = 9688,
    RockCutter = 9687,
    Sanction1 = 9667,
    Sanction2 = 9987,
    SubmissionTower = 9837,
    Summon = 9684,
    ToDust = 9673,
    Towerfall1 = 9668,
    Towerfall2 = 9674,

    GolemAutoAttack = 872,
    Demolish = 9686,
    Might = 9685,
}

public enum SID : uint
{
    BrinkOfDeath = 44,
    Transcendent = 418,
    Weakness = 43,
    FleshWound = 264,
    TheHeatOfBattle = 365,
    ThatWhichBindsUs = 361,
    ReducedRates = 364,
}

public enum IconID : uint
{
    Icon62 = 62,
    Icon120 = 120,
    Icon230 = 230,
}

class A12HashmalStates : StateMachineBuilder
{
    public A12HashmalStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<QuakeIV>()
            .ActivateOnEnter<Landwaster2>()
            .ActivateOnEnter<Demolish>()
            .ActivateOnEnter<ControlTower1>()
            .ActivateOnEnter<CommandTower3>()
            .ActivateOnEnter<SubmissionTower>()
            .ActivateOnEnter<ToDust>()
            .ActivateOnEnter<Sanction>()
            .ActivateOnEnter<Towerfall>()
            .ActivateOnEnter<Towerfall2>()
            .ActivateOnEnter<TowerObstacles>()
            .ActivateOnEnter<RockCutter>()
            .ActivateOnEnter<JaggedEdge>()
            .ActivateOnEnter<ControlTower2>()
            .ActivateOnEnter<CommandTower4>()
            .ActivateOnEnter<ExtremeEdge>()
            .ActivateOnEnter<Hammerfall>()
            .ActivateOnEnter<EarthShaker>()
            .ActivateOnEnter<FallingRock>()
            .ActivateOnEnter<FallingBoulder>()
            .ActivateOnEnter<Adds>();
    }
}

class QuakeIV(BossModule module) : Components.RaidwideCast(module, AID.QuakeIV);
class Landwaster2(BossModule module) : Components.RaidwideCast(module, AID.Landwaster2);
class Demolish(BossModule module) : Components.RaidwideCast(module, AID.Demolish);
class ControlTower1(BossModule module) : Components.RaidwideCast(module, AID.ControlTower1);
class CommandTower3(BossModule module) : Components.RaidwideCast(module, AID.CommandTower3);
class SubmissionTower(BossModule module) : Components.RaidwideCast(module, AID.SubmissionTower);
class ToDust(BossModule module) : Components.RaidwideCast(module, AID.ToDust);

class Sanction(BossModule module) : Components.RaidwideInstant(module, AID.Sanction1, 3.1f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action.ID == (uint)AID.ControlTower1)
            Activation = WorldState.FutureTime(Delay);
    }
}

class RockCutter(BossModule module) : Components.BaitAwayCast(module, AID.RockCutter, new AOEShapeCone(10f, 45f.Degrees()));
class JaggedEdge(BossModule module) : Components.StandardAOEs(module, AID.JaggedEdge, 8f);
class ControlTower2(BossModule module) : Components.StandardAOEs(module, AID.ControlTower2, 6f);
class CommandTower4(BossModule module) : Components.StandardAOEs(module, AID.CommandTower4, 10f);
class ExtremeEdge(BossModule module) : Components.GroupedAOEs(module, [AID.ExtremeEdge1, AID.ExtremeEdge2], new AOEShapeRect(66f, 18f));
class EarthShaker(BossModule module) : Components.StandardAOEs(module, AID.EarthShaker, new AOEShapeCone(60.5f, 30f.Degrees()));
class FallingRock(BossModule module) : Components.SpreadFromCastTargets(module, AID.FallingRock, 8f);
class FallingBoulder(BossModule module) : Components.StackWithCastTargets(module, AID.FallingBoulder, 6f, 8);
class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.SandSphere, (uint)OID.PennantstoneGolem, (uint)OID.CommandTower2]);

class Towerfall(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeRect _shape = new(40.5f, 5f);
    private readonly List<(ulong id, AOEInstance aoe)> _aoes = [];
    private readonly List<AOEInstance> _active = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _active.Clear();
        var count = _aoes.Count;
        for (var i = 0; i < count; ++i)
            _active.Add(_aoes[i].aoe);
        return _active;
    }

    public override void Update()
    {
        var now = WorldState.CurrentTime;
        for (var i = _aoes.Count - 1; i >= 0; --i)
        {
            if (now > _aoes[i].aoe.Activation.AddSeconds(2f))
                _aoes.RemoveAt(i);
        }
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID != (uint)OID.ControlTowerObject)
            return;

        if (state == 0x00100020u)
        {
            _aoes.Add((actor.InstanceID, new(_shape, actor.Position, actor.Rotation, WorldState.FutureTime(6.7f))));
        }
        else if (state == 0x00400080u)
        {
            var count = _aoes.Count;
            for (var i = 0; i < count; ++i)
            {
                if (_aoes[i].id == actor.InstanceID)
                {
                    _aoes[i] = (actor.InstanceID, new(_shape, actor.Position, actor.Rotation, WorldState.FutureTime(2.7f), ArenaColor.Danger));
                    return;
                }
            }
            _aoes.Add((actor.InstanceID, new(_shape, actor.Position, actor.Rotation, WorldState.FutureTime(2.7f), ArenaColor.Danger)));
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID != (uint)AID.Towerfall1)
            return;

        ++NumCasts;
        for (var i = _aoes.Count - 1; i >= 0; --i)
        {
            if (_aoes[i].aoe.Origin.AlmostEqual(caster.Position, 2f))
                _aoes.RemoveAt(i);
        }
    }
}

class Towerfall2(BossModule module) : Components.StandardAOEs(module, AID.Towerfall2, new AOEShapeRect(40.5f, 8f));

class Hammerfall(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _shape = new(20f);
    private readonly List<(ulong id, AOEInstance aoe)> _aoes = [];
    private readonly List<AOEInstance> _active = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _active.Clear();
        var count = _aoes.Count;
        for (var i = 0; i < count; ++i)
            _active.Add(_aoes[i].aoe);
        return _active;
    }

    public override void Update()
    {
        var now = WorldState.CurrentTime;
        for (var i = _aoes.Count - 1; i >= 0; --i)
        {
            if (now > _aoes[i].aoe.Activation.AddSeconds(2f))
                _aoes.RemoveAt(i);
        }
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID != (uint)OID.EarthHammerObject)
            return;

        if (state == 0x00100020u)
        {
            _aoes.Add((actor.InstanceID, new(_shape, actor.Position, default, WorldState.FutureTime(7.2f))));
        }
        else if (state == 0x00400080u)
        {
            var count = _aoes.Count;
            for (var i = 0; i < count; ++i)
            {
                if (_aoes[i].id == actor.InstanceID)
                {
                    _aoes[i] = (actor.InstanceID, new(_shape, _aoes[i].aoe.Origin, default, WorldState.FutureTime(4.2f)));
                    return;
                }
            }
            _aoes.Add((actor.InstanceID, new(_shape, actor.Position, default, WorldState.FutureTime(4.2f))));
        }
        else if (state == 0x01000200u)
        {
            var count = _aoes.Count;
            for (var i = 0; i < count; ++i)
            {
                if (_aoes[i].id == actor.InstanceID)
                {
                    _aoes[i] = (actor.InstanceID, new(_shape, _aoes[i].aoe.Origin, default, WorldState.FutureTime(1.3f), ArenaColor.Danger));
                    return;
                }
            }
            _aoes.Add((actor.InstanceID, new(_shape, actor.Position, default, WorldState.FutureTime(1.3f), ArenaColor.Danger)));
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID != (uint)AID.Hammerfall)
            return;

        var count = _aoes.Count;
        for (var i = 0; i < count; ++i)
        {
            if (_aoes[i].aoe.Origin.AlmostEqual(spell.LocXZ, 2f))
            {
                _aoes[i] = (caster.InstanceID, new(_shape, spell.LocXZ, default, Module.CastFinishAt(spell), ArenaColor.Danger));
                return;
            }
        }
        _aoes.Add((caster.InstanceID, new(_shape, spell.LocXZ, default, Module.CastFinishAt(spell), ArenaColor.Danger)));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID != (uint)AID.Hammerfall)
            return;

        ++NumCasts;
        for (var i = _aoes.Count - 1; i >= 0; --i)
        {
            var (id, aoe) = _aoes[i];
            if (id == caster.InstanceID || aoe.Origin.AlmostEqual(spell.LocXZ, 2f))
                _aoes.RemoveAt(i);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID != (uint)AID.Hammerfall)
            return;

        for (var i = _aoes.Count - 1; i >= 0; --i)
        {
            if (_aoes[i].aoe.Origin.AlmostEqual(caster.Position, 2f))
                _aoes.RemoveAt(i);
        }
    }
}

class TowerObstacles(BossModule module) : BossComponent(module)
{
    private bool _commandTower;
    private readonly List<(ulong id, WPos pos)> _controlTowers = [];

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID != (uint)OID.TowerCollision)
            return;

        var distSq = (actor.Position - A12Hashmal.ArenaCenter).LengthSq();
        if (distSq < 1f)
        {
            if (state == 0x00040008u && !_commandTower)
            {
                _commandTower = true;
                RebuildBounds();
            }
            else if (state is 0x04000800u or 0x00010002u && _commandTower)
            {
                _commandTower = false;
                RebuildBounds();
            }
        }
        else if (distSq is > 25f and < 225f)
        {
            if (state == 0x00040008u)
            {
                var count = _controlTowers.Count;
                for (var i = 0; i < count; ++i)
                {
                    if (_controlTowers[i].id == actor.InstanceID)
                        return;
                }
                _controlTowers.Add((actor.InstanceID, actor.Position));
                RebuildBounds();
            }
            else if (state == 0x00010002u)
            {
                for (var i = _controlTowers.Count - 1; i >= 0; --i)
                {
                    if (_controlTowers[i].id == actor.InstanceID)
                    {
                        _controlTowers.RemoveAt(i);
                        RebuildBounds();
                        return;
                    }
                }
            }
        }
    }

    private void RebuildBounds()
    {
        if (!_commandTower && _controlTowers.Count == 0)
        {
            Arena.Bounds = A12Hashmal.DefaultBounds;
            Arena.Center = A12Hashmal.ArenaCenter;
            return;
        }

        var c = A12Hashmal.ArenaCenter;
        List<PolygonClipper.Operand> holes = [.. _controlTowers.Select(t => new PolygonClipper.Operand(CurveApprox.Circle(5f, 0.05f).Select(d => d + (t.pos - c))))];
        if (_commandTower)
            holes.Add(new(CurveApprox.Circle(6f, 0.05f)));
        var clipper = new PolygonClipper();
        var hole = clipper.UnionAll(holes[0], [.. holes.Skip(1)]);
        Arena.Bounds = new ArenaBoundsCustom(29.5f, clipper.Difference(new(CurveApprox.Circle(29.5f, 0.05f)), new(hole)));
        Arena.Center = A12Hashmal.ArenaCenter;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 281, NameID = 6922, Incomplete = true)]
public class A12Hashmal(ModuleInit init) : BossModule(init, ArenaCenter, DefaultBounds)
{
    public static readonly WPos ArenaCenter = new(-320f, -46f);
    public static readonly ArenaBoundsCircle DefaultBounds = new(29.5f);
    private static readonly uint[] trash = [(uint)OID.SandSphere, (uint)OID.PennantstoneGolem, (uint)OID.CommandTower2];

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        foreach (var oid in trash)
            Arena.Actors(Enemies(oid), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.Boss => 0,
                _ => 1
            };
        }
    }
}
