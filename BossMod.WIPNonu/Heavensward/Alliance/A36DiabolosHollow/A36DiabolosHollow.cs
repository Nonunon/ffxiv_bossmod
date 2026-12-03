namespace BossMod.Heavensward.Alliance.A36DiabolosHollow;

public enum OID : uint
{
    Boss = 0x1908,
    Helper = 0x19A,
    Deathgate = 0x190A,
    DiabolicGate = 0x190B,
    Shadowsphere = 0x19AF,
    NightHound = 0x190E,
    ParticleBeamTower = 0x1EA24E,
    ParticleBeamTankTower = 0x1EA24F,
}

public enum AID : uint
{
    AutoAttack = 7742,
    Blindside = 7208,
    CriticalGravity = 7767,
    DeepFlow = 7189,
    DoubleEdge = 7211,
    EarthShaker1 = 7209,
    EarthShaker2 = 7210,
    HollowCamisado = 7193,
    HollowNight = 7197,
    HollowNightmare = 7200,
    HollowTerror = 7201,
    HollowOmen1 = 7202,
    HollowOmen2 = 7203,
    Hollowshield = 7198,
    NoxAOEFirst = 7196,
    NoxAOERest = 7195,
    ParticleBeam1 = 7204,
    ParticleBeam2 = 7205,
    ParticleBeam3 = 7206,
    ParticleBeam4 = 7207,
    PavorInanis = 7199,
    Shadethrust = 7194,
    UnknownAbility = 7192,
    VoidCall = 7188,
    Attack = 870,
    RavenousBite = 7687,
}

public enum SID : uint
{
    BrinkOfDeath = 44,
    DiabolicCurse = 424,
    Doom = 910,
    FleshWound = 264,
    Hysteria = 296,
    Invincibility1 = 325,
    Invincibility2 = 776,
    KeenEdge = 1145,
    MeatAndMead = 360,
    ReducedRates = 364,
    TheHeatOfBattle = 365,
    Transcendent = 418,
    VulnerabilityDown = 929,
    Weakness = 43,
}

public enum IconID : uint
{
    Nox = 197,
    Icon91 = 91,
    Icon93 = 93,
    Icon40 = 40,
}

class A36DiabolosHollowStates : StateMachineBuilder
{
    public A36DiabolosHollowStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Shadethrust>()
            .ActivateOnEnter<HollowCamisado>()
            .ActivateOnEnter<HollowNightmare>()
            .ActivateOnEnter<HollowOmen1>()
            .ActivateOnEnter<HollowOmen2>()
            .ActivateOnEnter<Nox>()
            .ActivateOnEnter<EarthShaker>()
            .ActivateOnEnter<PavorInanis>()
            .ActivateOnEnter<HollowTerror>()
            .ActivateOnEnter<HollowNight>()
            .ActivateOnEnter<HollowNightGaze>()
            .ActivateOnEnter<ParticleBeamTowers>()
            .ActivateOnEnter<ShadowsphereOrbs>()
            .ActivateOnEnter<Blindside>()
            .ActivateOnEnter<DoubleEdge>()
            .ActivateOnEnter<VoidCall>()
            .ActivateOnEnter<DeepFlow>()
            .ActivateOnEnter<Adds>();
    }
}

class Shadethrust(BossModule module) : Components.StandardAOEs(module, AID.Shadethrust, new AOEShapeRect(43, 2.5f));
class HollowCamisado(BossModule module) : Components.SingleTargetCast(module, AID.HollowCamisado);
class HollowNightmare(BossModule module) : Components.CastGaze(module, AID.HollowNightmare);
class HollowOmen1(BossModule module) : Components.RaidwideCast(module, AID.HollowOmen1);
class HollowOmen2(BossModule module) : Components.RaidwideCast(module, AID.HollowOmen2);
class EarthShaker(BossModule module) : Components.BaitAwayIcon(module, new AOEShapeCone(60f, 15f.Degrees()), (uint)IconID.Icon40, AID.EarthShaker2, 4.9f);
class PavorInanis(BossModule module) : Components.RaidwideCast(module, AID.PavorInanis);
class HollowTerror(BossModule module) : Components.StandardAOEs(module, AID.HollowTerror, new AOEShapeDonut(5f, 20f));
class HollowNight(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon91, AID.HollowNight, 8f, 6.1f);

class Blindside(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon93, AID.Blindside, 6f, 5.1f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == StackAction)
        {
            Stacks.Clear();
            ++NumFinishedStacks;
        }
    }
}
class DoubleEdge(BossModule module) : Components.CastHint(module, AID.DoubleEdge, "Boss buffs own damage");
class VoidCall(BossModule module) : Components.CastHint(module, AID.VoidCall, "Kill Deathgates!", showCastTimeLeft: true);
class DeepFlow(BossModule module) : Components.CastHint(module, AID.DeepFlow, "Enter Diabolic Gate & kill add!", showCastTimeLeft: true);
class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Deathgate, (uint)OID.DiabolicGate, (uint)OID.NightHound]);

class HollowNightGaze(BossModule module) : Components.GenericGaze(module, AID.HollowNight)
{
    private Actor? _target;
    private DateTime _activation;
    private readonly List<Eye> _eyes = [];

    public override IEnumerable<Eye> ActiveEyes(int slot, Actor actor)
    {
        _eyes.Clear();
        if (_target != null && _target != actor)
            _eyes.Add(new(_target.Position, _activation));
        return _eyes;
    }

    public override void Update()
    {
        if (_target != null && (_target.IsDead || _target.IsDestroyed || WorldState.CurrentTime > _activation.AddSeconds(1f)))
            _target = null;
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Icon91)
        {
            _target = actor;
            _activation = WorldState.FutureTime(6.1f);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            _target = null;
            ++NumCasts;
        }
    }
}

class ParticleBeamTowers(BossModule module) : Components.GenericTowers(module)
{
    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.ParticleBeamTower)
        {
            Towers.Add(new(actor.Position, 5f, 1, 24, activation: WorldState.FutureTime(9.7f)));
        }
        else if (actor.OID == (uint)OID.ParticleBeamTankTower)
        {
            BitMask nonTanks = default;
            foreach (var (i, p) in Raid.WithSlot())
                if (p.Role != Role.Tank)
                    nonTanks.Set(i);
            Towers.Add(new(actor.Position, 5f, 1, 24, forbiddenSoakers: nonTanks, activation: WorldState.FutureTime(9.7f)));
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.ParticleBeam1 or (uint)AID.ParticleBeam2 or (uint)AID.ParticleBeam3 or (uint)AID.ParticleBeam4)
            Towers.Clear();
    }

    public override void Update()
    {
        for (var i = Towers.Count - 1; i >= 0; --i)
        {
            var a = Module.Enemies((uint)OID.ParticleBeamTower).Concat(Module.Enemies((uint)OID.ParticleBeamTankTower)).FirstOrDefault(x => x.Position.AlmostEqual(Towers[i].Position, 0.5f));
            if (a == null || a.IsDestroyed || a.IsDead || a.EventState == 7)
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
            ref readonly var t = ref towers[i];
            if (t.ForbiddenSoakers[slot] && t.IsInside(actor))
            {
                hints.Add("GTFO from tower!");
                return;
            }
        }
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            if (!t.ForbiddenSoakers[slot] && t.IsInside(actor))
            {
                hints.Add("Soak the tower!", false);
                return;
            }
        }
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            if (!t.ForbiddenSoakers[slot] && t.NumInside(Module) == 0)
            {
                hints.Add("Soak an empty tower!");
                return;
            }
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var towers = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(Towers);
        var inAllowedTower = false;
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            if (!t.ForbiddenSoakers[pcSlot] && t.IsInside(pc))
            {
                inAllowedTower = true;
                break;
            }
        }
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            if (t.ForbiddenSoakers[pcSlot])
                continue;
            var safe = t.IsInside(pc) || (!inAllowedTower && t.NumInside(Module) == 0);
            Arena.AddCircle(t.Position, t.Radius, safe ? ArenaColor.Safe : ArenaColor.Object, 2f);
        }
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        var towers = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(Towers);
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            if (t.ForbiddenSoakers[pcSlot])
                Arena.ZoneCircle(t.Position, t.Radius, ArenaColor.AOE);
        }
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (!EnableHints || Towers.Count == 0)
            return;
        var towers = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(Towers);
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            if (t.ForbiddenSoakers[slot])
                hints.AddForbiddenZone(ShapeDistance.Circle(t.Position, t.Radius), t.Activation);
        }
        for (var i = 0; i < towers.Length; ++i)
        {
            ref readonly var t = ref towers[i];
            if (!t.ForbiddenSoakers[slot] && t.IsInside(actor))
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
            if (!t.ForbiddenSoakers[slot] && t.NumInside(Module) == 0)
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
                if (!t.ForbiddenSoakers[slot] && t.NumInside(Module) == 0)
                    shapes.Add(ShapeDistance.Circle(t.Position, 5f));
            }
            hints.AddForbiddenZone(ShapeDistance.Union(shapes).Inverted(true), firstActivation);
        }
    }
}

class ShadowsphereOrbs(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _shape = new(9.5f);
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        var orbs = Module.Enemies((uint)OID.Shadowsphere);
        var act = WorldState.FutureTime(3f);
        for (var i = 0; i < orbs.Count; ++i)
        {
            var orb = orbs[i];
            if (!orb.IsDead && !orb.IsDestroyed)
                _aoes.Add(new(_shape, orb.Position, default, act));
        }
        return _aoes;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.CriticalGravity)
            ++NumCasts;
    }
}

class Nox(BossModule module) : Components.StandardChasingAOEs(module, new AOEShapeCircle(10f), AID.NoxAOEFirst, AID.NoxAOERest, 4.5f, 1.0f, 6)
{
    public override void Update()
    {
        base.Update();
        var now = WorldState.CurrentTime;
        for (var i = Chasers.Count - 1; i >= 0; --i)
        {
            if (now > Chasers[i].NextActivation.AddSeconds(2.5f))
                Chasers.RemoveAt(i);
        }
        if (Chasers.Count == 0 && ExcludedTargets.Any())
        {
            ExcludedTargets = default;
            NumCasts = 0;
        }
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 220, NameID = 5526, Incomplete = true)]
public class A36DiabolosHollow(ModuleInit init) : BossModule(init, new(-350, -445), new ArenaBoundsCircle(35))
{
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.Deathgate => 3,
                (uint)OID.NightHound or (uint)OID.DiabolicGate => 2,
                (uint)OID.Boss => 0,
                _ => e.Priority
            };
        }
    }
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Deathgate), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.DiabolicGate), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Shadowsphere), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.NightHound), ArenaColor.Enemy);
    }
}
