namespace BossMod.Heavensward.Alliance.A13Cuchulainn;

public enum OID : uint
{
    Boss = 0x1413,
    CuchulainnHelper = 0x1418,
    Gyrtower = 0x1414,
    PlanarFissure = 0x1416,
    Foobar = 0x1417,
    BlackPhlegm = 0x1415,
    BilePuddle = 0x1E9E4C,
}

public enum AID : uint
{
    AutoAttack = 872,
    Beckon = 5184,
    BileBelow = 5181,
    BileBombardment = 5177,
    BlackLung = 5182,
    CorrosiveBile1 = 5174,
    CorrosiveBile2 = 5175,
    Corruption = 5191,
    Devour = 5185,
    Expel = 5186,
    FlailingTentacles1 = 5178,
    FlailingTentacles2 = 5179,
    GrandCorruption = 5192,
    IdolOfImpurity = 5180,
    Malaise = 5176,
    Pestilence = 5188,
    VoidPact = 5183,
}

public enum SID : uint
{
    Bleeding = 940,
    Poison1 = 560,
    Concussion = 266,
    VulnerabilityDown = 350,
    Weakness = 43,
    Transcendent = 418,
    StoneskinPhysical = 152,
    StoneskinMagical = 153,
    Poison2 = 18,
    MagicVulnerabilityUp = 658,
    OutOfTheAction = 939,
    Bind = 13,
    TheHeatOfBattle = 365,
    ReducedRates = 364,
}

class A13CuchulainnStates : StateMachineBuilder
{
    public A13CuchulainnStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<CorrosiveBile>()
            .ActivateOnEnter<FlailingTentacles2>()
            .ActivateOnEnter<Beckon>()
            .ActivateOnEnter<Devour>()
            .ActivateOnEnter<BileBombardment>()
            .ActivateOnEnter<BileBelow>()
            .ActivateOnEnter<Pestilence>()
            .ActivateOnEnter<BlackLung>()
            .ActivateOnEnter<BlackPhlegm>()
            .ActivateOnEnter<Adds>();
    }
}

class CorrosiveBile(BossModule module) : Components.GenericAOEs(module)
{
    private readonly List<AOEInstance> _aoes = [];
    private static readonly AOEShapeCone _shape = new(25f, 45f.Degrees());
    private int _ticks;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void Update()
    {
        if (_aoes.Count > 0 && (WorldState.CurrentTime > _aoes[0].Activation.AddSeconds(1f) || Module.PrimaryActor.IsDead))
            _aoes.Clear();
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.CorrosiveBile1)
        {
            _aoes.Clear();
            _aoes.Add(new(_shape, caster.Position, spell.Rotation, Module.CastFinishAt(spell, 5.5f)));
            _ticks = 0;
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.CorrosiveBile2)
        {
            ++NumCasts;
            if (++_ticks >= 5)
                _aoes.Clear();
        }
    }
}

class FlailingTentacles2(BossModule module) : Components.StandardAOEs(module, AID.FlailingTentacles2, new AOEShapeRect(32.5f, 3.5f));
class Beckon(BossModule module) : Components.StandardAOEs(module, AID.Beckon, new AOEShapeCone(36.875f, 30f.Degrees()));
class Pestilence(BossModule module) : Components.RaidwideCast(module, AID.Pestilence);
class BlackLung(BossModule module) : Components.RaidwideCast(module, AID.BlackLung);
class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Gyrtower, (uint)OID.PlanarFissure, (uint)OID.Foobar]);

class Devour(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _shape = new(10f);
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void Update()
    {
        if (_aoes.Count > 0 && WorldState.CurrentTime > _aoes[0].Activation.AddSeconds(1.5f))
            _aoes.Clear();
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Beckon)
        {
            _aoes.Clear();
            _aoes.Add(new(_shape, caster.Position, default, WorldState.FutureTime(2.3f)));
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Devour)
        {
            ++NumCasts;
            _aoes.Clear();
        }
    }
}

class BileBombardment(BossModule module) : Components.VoidzoneAtCastTarget(module, 8f, AID.BileBombardment, (uint)OID.BilePuddle, 1.0f, e => e.EventState == 7);

class BileBelow(BossModule module) : Components.GenericAOEs(module)
{
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.BileBelow)
        {
            // the whole room except four 3.5y safe circles
            var center = Arena.Center;
            WPos[] safe = [new(273.85f, 124.59f), new(273.85f, 152.88f), new(302.11f, 124.59f), new(302.11f, 152.88f)];
            var clipper = new PolygonClipper();
            var holes = clipper.UnionAll(new(CurveApprox.Circle(3.5f, 0.05f).Select(d => d + (safe[0] - center))), [.. safe.Skip(1).Select(p => new PolygonClipper.Operand(CurveApprox.Circle(3.5f, 0.05f).Select(d => d + (p - center))))]);
            var poly = clipper.Difference(new(CurveApprox.Circle(29.5f, 0.05f).Select(d => d + (new WPos(288f, 138.75f) - center))), new(holes));
            _aoes.Clear();
            _aoes.Add(new(new AOEShapeCustom(poly), center, default, Module.CastFinishAt(spell)));
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.BileBelow)
        {
            ++NumCasts;
            _aoes.Clear();
        }
    }
}

class BlackPhlegm(BossModule module) : Components.GenericTowers(module)
{
    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.BlackPhlegm)
            Towers.Add(new(actor.Position, 3.5f, 1, 24, activation: WorldState.FutureTime(10f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.Corruption or (uint)AID.GrandCorruption)
        {
            var count = Towers.Count;
            for (var i = count - 1; i >= 0; --i)
            {
                if (Towers[i].Position.AlmostEqual(caster.Position, 0.5f))
                    Towers.RemoveAt(i);
            }
        }
    }

    public override void Update()
    {
        var count = Towers.Count;
        for (var i = count - 1; i >= 0; --i)
        {
            var a = Module.Enemies((uint)OID.BlackPhlegm).FirstOrDefault(x => x.Position.AlmostEqual(Towers[i].Position, 0.5f));
            if (a == null || a.IsDead || a.IsDestroyed)
                Towers.RemoveAt(i);
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (!EnableHints || Towers.Count == 0)
            return;
        var towers = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(Towers);
        for (var i = 0; i < towers.Length; ++i)
        {
            if (towers[i].IsInside(actor))
            {
                hints.Add("Soak the tower!", false);
                return;
            }
        }
        for (var i = 0; i < towers.Length; ++i)
        {
            if (towers[i].NumInside(Module) == 0)
            {
                hints.Add("Soak an empty tower!");
                return;
            }
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var towers = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(Towers);
        var inTower = false;
        for (var i = 0; i < towers.Length; ++i)
        {
            if (towers[i].IsInside(pc))
            {
                inTower = true;
                break;
            }
        }
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            var safe = t.IsInside(pc) || (!inTower && t.NumInside(Module) == 0);
            Arena.AddCircle(t.Position, t.Radius, safe ? ArenaColor.Safe : ArenaColor.Object, 2f);
        }
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc) { }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (!EnableHints || Towers.Count == 0)
            return;
        var towers = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(Towers);
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            if (t.IsInside(actor))
            {
                hints.AddForbiddenZone(ShapeDistance.InvertedCircle(t.Position, t.Radius), t.Activation);
                return;
            }
        }
        var emptyCount = 0;
        var firstActivation = DateTime.MaxValue;
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            if (t.NumInside(Module) == 0)
            {
                ++emptyCount;
                if (t.Activation < firstActivation)
                    firstActivation = t.Activation;
            }
        }
        if (emptyCount > 0)
        {
            List<DistFn> shapes = new(emptyCount);
            for (var i = 0; i < towers.Length; ++i)
            {
                ref readonly var t = ref towers[i];
                if (t.NumInside(Module) == 0)
                    shapes.Add(ShapeDistance.Circle(t.Position, 3.5f));
            }
            hints.AddForbiddenZone(ShapeDistance.Union(shapes).Inverted(true), firstActivation);
        }
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 120, NameID = 4626, Incomplete = true)]
public class A13Cuchulainn(ModuleInit init) : BossModule(init, new(288, 138.5f), new ArenaBoundsCircle(29.5f))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Gyrtower), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.PlanarFissure), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Foobar), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID is (uint)OID.Gyrtower or (uint)OID.PlanarFissure or (uint)OID.Foobar ? 1 : 0;
        }
    }
}
