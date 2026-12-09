namespace BossMod.Heavensward.Alliance.A22Forgall;

public enum OID : uint
{
    Boss = 0x1627,
    ShriveledTalon1 = 0x1629,
    ShriveledTalon2 = 0x162A,
    ShriveledTalon3 = 0x162B,
    ShriveledTalon4 = 0x1628,
    Forgall = 0x1631,
    PoisonMist = 0x1630,
    SummonedDahak = 0x162E,
    SummonedSuccubus = 0x162D,
    SummonedHaagenti = 0x162F,
    BloodPuddle = 0x1EA086,
}

public enum AID : uint
{
    AutoAttack = 6101,
    AutoAttack2 = 870,

    Necropurge = 6103,

    MegiddoFlame1 = 6080,
    MegiddoFlame2 = 6081,

    Necropurge1 = 6078,
    Necropurge2 = 6079,

    BrandOfTheFallen = 6092,
    DarkEruption1 = 6082,
    DarkEruption2 = 6083,
    EvilMist = 6085,
    HellWind = 6091,
    ManaExplosion = 6088,
    MegaDeath = 6090,

    MortalRay = 6100,
    Mow = 6098,

    Necropurge3 = 6104,
    PunishingRay = 6084,
    RottenBreath = 6096,

    SweetSteel = 6093,
    BeguilingMist = 6094,
    VoidFireIV = 6095,
    TailDrive = 6097,

    Unknown = 6087,
    Voidblood = 6099,
    VoidCall = 6086,
}

public enum SID : uint
{
    GradualZombification = 1045,
    TheHeatOfBattle = 365,
    ReducedRates = 364,
    Invincibility = 1570,
    VulnerabilityUp = 202,
    Weakness = 43,
    Transcendent = 418,
    Zombification = 371,
    Bleeding = 320,
    BrandOfTheFallen = 1065,
    Toad = 439,
    Poison = 559,
    Concussion = 266,
    Doom = 910,
    BrinkOfDeath = 44,
}

public enum IconID : uint
{
    DoritoStack = 55,
    Icon23 = 23,
    Icon25 = 25,
}

public enum TetherID : uint
{
    Tether37 = 37,
}

class A22ForgallStates : StateMachineBuilder
{
    public A22ForgallStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BrandOfTheFallen>()
            .ActivateOnEnter<MegiddoFlame2>()
            .ActivateOnEnter<DarkEruption2>()
            .ActivateOnEnter<DarkEruptionBait>()
            .ActivateOnEnter<MortalRay>()
            .ActivateOnEnter<Mow>()
            .ActivateOnEnter<TailDrive>()
            .ActivateOnEnter<RottenBreath>()
            .ActivateOnEnter<Necropurge>()
            .ActivateOnEnter<ShriveledTalonTether>()
            .ActivateOnEnter<VoidCall>()
            .ActivateOnEnter<Voidblood>()
            .ActivateOnEnter<SweetSteel>()
            .ActivateOnEnter<BeguilingMist>()
            .ActivateOnEnter<VoidFireIV>()
            .ActivateOnEnter<EvilMist>()
            .ActivateOnEnter<HellWind>()
            .ActivateOnEnter<ManaExplosion>()
            .ActivateOnEnter<MegaDeath>()
            .ActivateOnEnter<MegaDeathPuddles>()
            .ActivateOnEnter<PunishingRay>()
            .ActivateOnEnter<Adds>();
    }
}

class BrandOfTheFallen(BossModule module) : Components.StackTogether(module, (uint)IconID.DoritoStack, 6f);
class MegiddoFlame2(BossModule module) : Components.StandardAOEs(module, AID.MegiddoFlame2, new AOEShapeRect(52.6f, 4));
class DarkEruption2(BossModule module) : Components.StandardAOEs(module, AID.DarkEruption2, 6);

class DarkEruptionBait(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon25, AID.DarkEruption2, 6f, 5.3f)
{
    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.DarkEruption2)
            Spreads.Clear();
    }
}

class MortalRay(BossModule module) : Components.CastGaze(module, AID.MortalRay);
class Mow(BossModule module) : Components.StandardAOEs(module, AID.Mow, new AOEShapeCone(13.8f, 60.Degrees()));
class TailDrive(BossModule module) : Components.StandardAOEs(module, AID.TailDrive, new AOEShapeCone(30, 45.Degrees()));
class RottenBreath(BossModule module) : Components.Cleave(module, AID.RottenBreath, new AOEShapeCone(11.5f, 60f.Degrees()), (uint)OID.SummonedDahak, activeWhileCasting: false);
class Necropurge(BossModule module) : Components.StandardAOEs(module, AID.Necropurge, 10f);
class VoidCall(BossModule module) : Components.StandardAOEs(module, AID.VoidCall, 15f);
class Voidblood(BossModule module) : Components.SpreadFromCastTargets(module, AID.Voidblood, 6f);
class SweetSteel(BossModule module) : Components.StandardAOEs(module, AID.SweetSteel, new AOEShapeCone(16.2f, 60f.Degrees()));
class BeguilingMist(BossModule module) : Components.CastInterruptHint(module, AID.BeguilingMist, canBeInterrupted: true, canBeStunned: true);
class VoidFireIV(BossModule module) : Components.StandardAOEs(module, AID.VoidFireIV, 10f);
class EvilMist(BossModule module) : Components.RaidwideCast(module, AID.EvilMist);
class HellWind(BossModule module) : Components.RaidwideCast(module, AID.HellWind, "Raidwide (set HP to critical!)");
class ManaExplosion(BossModule module) : Components.RaidwideCast(module, AID.ManaExplosion);
class MegaDeath(BossModule module) : Components.RaidwideCast(module, AID.MegaDeath);
class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.ShriveledTalon1, (uint)OID.ShriveledTalon2, (uint)OID.ShriveledTalon3, (uint)OID.ShriveledTalon4, (uint)OID.SummonedSuccubus, (uint)OID.SummonedHaagenti, (uint)OID.SummonedDahak]);

class ShriveledTalonTether(BossModule module) : BossComponent(module)
{
    private readonly List<(Actor source, ulong targetId)> _tethers = [];

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == (uint)TetherID.Tether37)
            _tethers.Add((source, tether.Target));
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == (uint)TetherID.Tether37)
        {
            for (var i = _tethers.Count - 1; i >= 0; --i)
            {
                if (_tethers[i].source == source)
                    _tethers.RemoveAt(i);
            }
        }
    }

    public override void Update()
    {
        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            if (_tethers[i].source.IsDestroyed)
                _tethers.RemoveAt(i);
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_tethers.Count > 0)
            hints.Add("Kill tethered Shriveled Talons!");
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (src, targetId) = _tethers[i];
            if (WorldState.Actors.Find(targetId) is Actor target)
                Arena.AddLine(src.Position, target.Position, ArenaColor.Danger);
        }
    }
}

class MegaDeathPuddles(BossModule module) : Components.GenericAOEs(module)
{
    private readonly List<(ulong casterID, AOEShapeCircle shape, WPos pos, DateTime activation)> _puddles = [];
    private readonly List<AOEInstance> _aoes = [];
    private bool _megaDeathCasting;
    private static readonly AOEShapeCircle _shapeNecro2 = new(8f);
    private static readonly AOEShapeCircle _shapeNecro3 = new(10f);

    private bool ShouldStandInPuddle(Actor actor) => _megaDeathCasting && actor.FindStatus((uint)SID.GradualZombification) == null && actor.FindStatus((uint)SID.Zombification) == null;

    private bool HasPuddle(ulong id)
    {
        var count = _puddles.Count;
        for (var i = 0; i < count; ++i)
        {
            if (_puddles[i].casterID == id)
                return true;
        }
        return false;
    }

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        var count = _puddles.Count;
        var safe = ShouldStandInPuddle(actor);
        var span = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_puddles);
        for (var i = 0; i < count; ++i)
        {
            ref readonly var p = ref span[i];
            _aoes.Add(new(p.shape, p.pos, default, p.activation, safe ? ArenaColor.SafeFromAOE : default, !safe));
        }
        if (_megaDeathCasting)
        {
            var mists = Module.Enemies((uint)OID.PoisonMist);
            var mistCount = mists.Count;
            var mistAct = WorldState.FutureTime(5f);
            for (var i = 0; i < mistCount; ++i)
            {
                var m = mists[i];
                if (!m.IsDead && !m.IsDestroyed && !HasPuddle(m.InstanceID))
                    _aoes.Add(new(_shapeNecro3, m.Position, default, mistAct, safe ? ArenaColor.SafeFromAOE : default, !safe));
            }
        }
        return _aoes;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var count = _puddles.Count;
        var mists = _megaDeathCasting ? Module.Enemies((uint)OID.PoisonMist) : null;
        var mistCount = mists?.Count ?? 0;
        if (ShouldStandInPuddle(actor))
        {
            var any = false;
            var inside = false;
            var span = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_puddles);
            for (var i = 0; i < count; ++i)
            {
                any = true;
                if (span[i].shape.Check(actor.Position, span[i].pos))
                {
                    inside = true;
                    break;
                }
            }
            if (!inside && mists != null)
            {
                for (var i = 0; i < mistCount; ++i)
                {
                    var m = mists[i];
                    if (!m.IsDead && !m.IsDestroyed && !HasPuddle(m.InstanceID))
                    {
                        any = true;
                        if (_shapeNecro3.Check(actor.Position, m.Position))
                        {
                            inside = true;
                            break;
                        }
                    }
                }
            }
            if (any)
            {
                hints.Add(inside ? "Stay in puddle" : "Stand in a puddle!", !inside);
                return;
            }
        }
        base.AddHints(slot, actor, hints);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (ShouldStandInPuddle(actor))
        {
            var count = _puddles.Count;
            var mists = Module.Enemies((uint)OID.PoisonMist);
            var mistCount = mists.Count;
            var extraMists = 0;
            for (var i = 0; i < mistCount; ++i)
            {
                var m = mists[i];
                if (!m.IsDead && !m.IsDestroyed && !HasPuddle(m.InstanceID))
                    ++extraMists;
            }
            var total = count + extraMists;
            if (total > 0)
            {
                List<DistFn> shapes = new(total);
                var minAct = DateTime.MaxValue;
                var span = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_puddles);
                for (var i = 0; i < count; ++i)
                {
                    ref readonly var p = ref span[i];
                    shapes.Add(ShapeDistance.Circle(p.pos, p.shape.Radius));
                    if (p.activation < minAct)
                        minAct = p.activation;
                }
                if (extraMists > 0)
                {
                    var mistAct = WorldState.FutureTime(5f);
                    if (mistAct < minAct)
                        minAct = mistAct;
                    for (var i = 0; i < mistCount; ++i)
                    {
                        var m = mists[i];
                        if (!m.IsDead && !m.IsDestroyed && !HasPuddle(m.InstanceID))
                            shapes.Add(ShapeDistance.Circle(m.Position, _shapeNecro3.Radius));
                    }
                }
                hints.AddForbiddenZone(ShapeDistance.Union(shapes).Inverted(true), minAct);
                return;
            }
        }
        base.AddAIHints(slot, actor, assignment, hints);
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.Necropurge2:
                _puddles.Add((caster.InstanceID, _shapeNecro2, spell.LocXZ, Module.CastFinishAt(spell)));
                break;
            case (uint)AID.Necropurge3:
                _puddles.Add((caster.InstanceID, _shapeNecro3, spell.LocXZ, Module.CastFinishAt(spell)));
                break;
            case (uint)AID.MegaDeath:
                _megaDeathCasting = true;
                break;
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.Necropurge2:
            case (uint)AID.Necropurge3:
                for (var i = _puddles.Count - 1; i >= 0; --i)
                {
                    if (_puddles[i].casterID == caster.InstanceID)
                        _puddles.RemoveAt(i);
                }
                break;
            case (uint)AID.MegaDeath:
                _megaDeathCasting = false;
                break;
        }
    }
}

class PunishingRay(BossModule module) : Components.GenericTowers(module)
{
    private readonly List<ulong> _ids = []; // parallel to Towers, puddle actor per tower
    private readonly HashSet<ulong> _soaked = [];

    private bool IsSoaked(int i) => _soaked.Contains(_ids[i]) || Towers[i].NumInside(Module) > 0;

    private void RemoveTower(int i)
    {
        Towers.RemoveAt(i);
        _ids.RemoveAt(i);
    }

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.BloodPuddle)
        {
            Towers.Add(new(actor.Position, 2.8f, 1, 24, activation: WorldState.FutureTime(14.5f)));
            _ids.Add(actor.InstanceID);
        }
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID != (uint)OID.BloodPuddle)
            return;
        if (state == 0x00100020)
            _soaked.Add(actor.InstanceID);
        else if (state == 0x00400080)
            _soaked.Remove(actor.InstanceID);
        else if (state == 0x01000200)
        {
            _soaked.Remove(actor.InstanceID);
            for (var i = Towers.Count - 1; i >= 0; --i)
                if (_ids[i] == actor.InstanceID)
                    RemoveTower(i);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.PunishingRay)
        {
            Towers.Clear();
            _ids.Clear();
            _soaked.Clear();
        }
    }

    public override void Update()
    {
        for (var i = Towers.Count - 1; i >= 0; --i)
        {
            var id = _ids[i];
            var a = WorldState.Actors.Find(id);
            if (a == null || a.IsDestroyed || a.IsDead || a.EventState == 7)
            {
                _soaked.Remove(id);
                RemoveTower(i);
            }
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Towers.Count == 0)
            return;
        if (Towers.Any(t => t.IsInside(actor)))
            hints.Add("Soak the puddle!", false);
        else if (Enumerable.Range(0, Towers.Count).Any(i => !IsSoaked(i)))
            hints.Add("Soak an empty puddle!");
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var inTower = Towers.Any(t => t.IsInside(pc));
        for (var i = 0; i < Towers.Count; ++i)
        {
            var t = Towers[i];
            var safe = t.IsInside(pc) || !inTower && !IsSoaked(i);
            Arena.AddCircle(t.Position, t.Radius, safe ? ArenaColor.Safe : ArenaColor.Object, 2f);
        }
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc) { }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Towers.Count == 0)
            return;
        foreach (var t in Towers)
        {
            if (t.IsInside(actor))
            {
                hints.AddForbiddenZone(ShapeDistance.InvertedCircle(t.Position, t.Radius), t.Activation);
                return;
            }
        }
        List<DistFn> shapes = [];
        var firstActivation = DateTime.MaxValue;
        for (var i = 0; i < Towers.Count; ++i)
        {
            if (!IsSoaked(i))
            {
                shapes.Add(ShapeDistance.Circle(Towers[i].Position, Towers[i].Radius));
                if (Towers[i].Activation < firstActivation)
                    firstActivation = Towers[i].Activation;
            }
        }
        if (shapes.Count > 0)
            hints.AddForbiddenZone(ShapeDistance.Union(shapes).Inverted(true), firstActivation);
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 168, NameID = 4878, Incomplete = true)]
public class A22Forgall(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    private static readonly WPos ArenaCenter = new(-300.00003f, -416.49481f);
    private static readonly ArenaBoundsCustom ArenaShape = BuildArena();

    private static ArenaBoundsCustom BuildArena()
    {
        var keep = new PolygonClipper().UnionAll(new PolygonClipper.Operand(CurveApprox.Circle(29.5f, 0.05f).Select(d => d + (new WPos(-300.00003f, -416.49481f) - ArenaCenter))));
        var cuts = new PolygonClipper().UnionAll(new PolygonClipper.Operand(CurveApprox.Rect(new WPos(-300.0f, -386.82932f) - ArenaCenter, 0.0f.Degrees().ToDirection(), 22.9f, 1.25f)), new PolygonClipper.Operand(CurveApprox.Rect(new WPos(-300.0f, -446.47095f) - ArenaCenter, 0.0f.Degrees().ToDirection(), 10.5f, 1.0f)));
        return new(29.5f, new PolygonClipper().Difference(new(keep), new(cuts)));
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.SummonedSuccubus => 3,
                (uint)OID.SummonedHaagenti or (uint)OID.SummonedDahak or (uint)OID.ShriveledTalon1 or (uint)OID.ShriveledTalon2 or (uint)OID.ShriveledTalon3 or (uint)OID.ShriveledTalon4 => 2,
                (uint)OID.Boss => 0,
                _ => e.Priority
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ShriveledTalon1), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ShriveledTalon2), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ShriveledTalon3), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ShriveledTalon4), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.SummonedDahak), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.SummonedSuccubus), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.SummonedHaagenti), ArenaColor.Enemy);
    }
}
