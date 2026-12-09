namespace BossMod.Heavensward.Alliance.A12IrminsulSawtooth;

public enum OID : uint
{
    Irminsul = 0x13F1,
    Sawtooth = 0x13EF,
    SawtoothHelper = 0x1B2,
    SawtoothHelper2 = 0x13F0,
    ArkKed = 0x13F2,
}

public enum AID : uint
{
    Attack1 = 5210,
    Attack2 = 5207,
    Attack3 = 878,

    Ambush = 5172,
    MeanThrash = 5209,
    MucusBomb = 5205,
    MucusSpray1 = 5206,
    MucusSpray2 = 5472,
    PulseOfTheVoid = 5211,
    Rootstorm = 5212,
    ShockwaveStomp = 5213,
    Thunderstrike = 5244,
    Unknown1 = 5332,
    Unknown2 = 5173,
    Unknown3 = 5339,
    Unknown4 = 5368,
    VoidWall = 5203,
    VoidWard = 5204,
    WhiteBreath = 5208,
}

public enum SID : uint
{
    Invincibility1 = 1570,
    RangedResistance = 941,
    MagicResistance = 942,
    Seized = 961,
    TheHeatOfBattle = 365,
    ReducedRates = 364,
    Invincibility2 = 325,
    Weakness = 43,
    Transcendent = 418,
    Devoured = 421,
    DamageUp = 443,
    Poison = 18,
    UnwillingHost = 937,
}

public enum IconID : uint
{
    Icon60 = 60,
}

public enum TetherID : uint
{
    Tether44 = 44,
}

class A12IrminsulSawtoothStates : StateMachineBuilder
{
    public A12IrminsulSawtoothStates(A12IrminsulSawtooth module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<WhiteBreath>()
            .ActivateOnEnter<MeanThrash>()
            .ActivateOnEnter<MeanThrashKnockback>()
            .ActivateOnEnter<SawtoothCleave>()
            .ActivateOnEnter<Rootstorm>()
            .ActivateOnEnter<Ambush>()
            .ActivateOnEnter<ShockwaveStomp>()
            .ActivateOnEnter<MucusBomb>()
            .ActivateOnEnter<MucusBombTether>()
            .ActivateOnEnter<MucusSpray>()
            .ActivateOnEnter<ResistanceHint>()
            .ActivateOnEnter<Adds>()
            .Raw.Update = () => module.PrimaryActor.IsDeadOrDestroyed && (module.Sawtooth()?.IsDeadOrDestroyed ?? true);
    }
}

class WhiteBreath(BossModule module) : Components.StandardAOEs(module, AID.WhiteBreath, new AOEShapeCone(28f, 60f.Degrees()));
class MeanThrash(BossModule module) : Components.StandardAOEs(module, AID.MeanThrash, new AOEShapeCone(12f, 60f.Degrees()));
class MeanThrashKnockback(BossModule module) : Components.KnockbackFromCastTarget(module, AID.MeanThrash, 10f, shape: new AOEShapeCone(12f, 60f.Degrees()), stopAtWall: true);
class SawtoothCleave(BossModule module) : Components.Cleave(module, AID.Attack2, new AOEShapeCone(12f, 60f.Degrees()), (uint)OID.Sawtooth);
class Rootstorm(BossModule module) : Components.RaidwideCast(module, AID.Rootstorm);
class Ambush(BossModule module) : Components.StandardAOEs(module, AID.Ambush, 9f);
class MucusBomb(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon60, AID.MucusBomb, 12f, 3.7f);
class Adds(BossModule module) : Components.Adds(module, (uint)OID.ArkKed);

class MucusBombTether(BossModule module) : BossComponent(module)
{
    private readonly List<(Actor a, Actor b)> _tethers = [];

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID != (uint)TetherID.Tether44 || WorldState.Actors.Find(tether.Target) is not { } target)
            return;

        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (a, b) = _tethers[i];
            if ((a == source && b == target) || (a == target && b == source))
                return;
        }
        _tethers.Add((source, target));
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID != (uint)TetherID.Tether44)
            return;

        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            var (a, b) = _tethers[i];
            if (a == source || b == source)
                _tethers.RemoveAt(i);
        }
    }

    public override void Update()
    {
        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            var (a, b) = _tethers[i];
            if (a.IsDeadOrDestroyed || b.IsDeadOrDestroyed)
                _tethers.RemoveAt(i);
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (a, b) = _tethers[i];
            if (a == pc || b == pc)
                Arena.AddLine(a.Position, b.Position, ArenaColor.Danger);
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (a, b) = _tethers[i];
            if (a == actor || b == actor)
            {
                hints.Add("Stretch tether to break Seized!");
                return;
            }
        }
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var deadline = WorldState.FutureTime(3f);
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (a, b) = _tethers[i];
            if (a == actor)
                hints.AddForbiddenZone(ShapeDistance.Circle(b.Position, 12f), deadline);
            else if (b == actor)
                hints.AddForbiddenZone(ShapeDistance.Circle(a.Position, 12f), deadline);
        }
    }
}

class ResistanceHint(BossModule module) : BossComponent(module)
{
    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var target = WorldState.Actors.Find(actor.TargetID);
        if (target == null || target.OID is not ((uint)OID.Irminsul or (uint)OID.Sawtooth))
            return;

        if (target.FindStatus((uint)SID.Invincibility2) != null)
            hints.Add("Target is invincible - switch target!");
        else if (actor.ClassCategory == ClassCategory.PhysRanged && target.FindStatus((uint)SID.RangedResistance) != null)
            hints.Add("Target resists ranged - switch target!");
        else if (actor.ClassCategory is ClassCategory.Caster or ClassCategory.Healer && target.FindStatus((uint)SID.MagicResistance) != null)
            hints.Add("Target resists magic - switch target!");
    }
}

class MucusSpray(BossModule module) : Components.GenericAOEs(module)
{
    private readonly List<AOEInstance> _aoes = [];
    private static readonly AOEShapeDonut _shape = new(8f, 20f);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.MucusSpray1)
            _aoes.Add(new(_shape, caster.Position, default, Module.CastFinishAt(spell, 2.2f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.MucusSpray2)
            _aoes.Clear();
    }
}

class ShockwaveStomp(BossModule module) : Components.CastLineOfSightAOE(module, AID.ShockwaveStomp, 70f, false)
{
    private readonly List<Actor> _actorsBuffer = [];
    public override IEnumerable<Actor> BlockerActors()
    {
        var boulders = Module.Enemies((uint)OID.Irminsul);
        var count = boulders.Count;
        if (count == 0)
            return [];
        var actors = _actorsBuffer;
        actors.Clear();
        for (var i = 0; i < count; ++i)
        {
            var b = boulders[i];
            if (!b.IsDead)
                actors.Add(b);
        }
        return actors;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", PrimaryActorOID = (uint)OID.Irminsul, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 120, NameID = 4623, Incomplete = true)]
public class A12IrminsulSawtooth(ModuleInit init) : BossModule(init, new(0, 130), arena)
{
    private static readonly ArenaBoundsCustom arena = new(39.5f, new PolygonClipper().UnionAll(new PolygonClipper.Operand(CurveApprox.Donut(8f, 39.5f, 1 / 90f))));
    private Actor? _sawtooth;

    public Actor? Irminsul() => PrimaryActor;
    public Actor? Sawtooth() => _sawtooth;

    protected override void UpdateModule()
    {
        _sawtooth ??= Enemies(OID.Sawtooth).FirstOrDefault();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actor(_sawtooth, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ArkKed), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            if (e.Actor.FindStatus((uint)SID.Invincibility2) != null)
                e.Priority = AIHints.Enemy.PriorityInvincible;
            else if (actor.ClassCategory == ClassCategory.PhysRanged && e.Actor.FindStatus((uint)SID.RangedResistance) != null)
                e.Priority = AIHints.Enemy.PriorityInvincible;
            else if (actor.ClassCategory is ClassCategory.Caster or ClassCategory.Healer && e.Actor.FindStatus((uint)SID.MagicResistance) != null)
                e.Priority = AIHints.Enemy.PriorityInvincible;
            else if (e.Actor.OID == (uint)OID.ArkKed)
                e.Priority = 2;
            else
                e.Priority = 1;
        }
    }
}
