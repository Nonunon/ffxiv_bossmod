namespace BossMod.Heavensward.Alliance.A25Calofisteri;

public enum OID : uint
{
    Boss = 0x1661,
    CalofisteriHelper1 = 0x1B2,
    CalofisteriHelper2 = 0x138F,
    LurkingLock = 0x1667,
    Entanglement = 0x1668,
    GrandBijou = 0x1666,
    Bijou1 = 0x1665,
    Bijou2 = 0x1682,
    LivingLock1 = 0x1663,
    LivingLock2 = 0x1664,
    LivingLock3 = 0x1662,
}

public enum AID : uint
{
    AuraBurst = 6177,
    BloodiedNail = 6175,

    CoifChange1 = 6154,
    CoifChange2 = 6158,

    DancingMad = 6168,
    DancingMad1 = 6170,
    DancingMad2 = 6171,

    DepthCharge = 6176,

    EvilCurl = 6166,
    EvilSwitch = 6165,
    EvilTress = 6167,

    Extension1 = 6162,
    Extension2 = 6163,

    FeintParticleBeam1 = 6439,
    FeintParticleBeam2 = 6440,

    Garrotte1 = 6407,
    Garrotte2 = 6174,

    Graft = 6172,

    Haircut1 = 6155,
    Haircut2 = 6159,

    ManaDrain = 6169,
    Penetration = 6178,

    Recharge1 = 6437,
    Recharge2 = 6438,

    SplitEnd1 = 6156,
    SplitEnd2 = 6160,

    Unknown1 = 6157,
    Unknown2 = 6173,
    Unknown3 = 6161,
}

public enum SID : uint
{
    Invincibility = 1570,
    BrinkOfDeath = 44,
    Fetters = 668,
    FleshWound = 264,
    VulnerabilityUp1 = 202,
    VulnerabilityUp2 = 714,
    Stun = 149,
    Weakness = 43,
    Transcendent = 418,
}

public enum IconID : uint
{
    Nox = 197,
}

class A25CalofisteriStates : StateMachineBuilder
{
    public A25CalofisteriStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DepthCharge>()
            .ActivateOnEnter<Extension2>()
            .ActivateOnEnter<FeintParticleBeam>()
            .ActivateOnEnter<Penetration>()
            .ActivateOnEnter<Graft>()
            .ActivateOnEnter<AuraBurst>()
            .ActivateOnEnter<DancingMad>()
            .ActivateOnEnter<Garrotte>()
            .ActivateOnEnter<Haircut>()
            .ActivateOnEnter<BloodiedNail>()
            .ActivateOnEnter<LivingLocks>()
            .ActivateOnEnter<Adds>()
            .Raw.Update = () => module.PrimaryActor.IsDeadOrDestroyed || (!module.PrimaryActor.IsTargetable && !module.PrimaryActor.InCombat && module.PrimaryActor.HPMP.CurHP <= 1);
    }
}

class DepthCharge(BossModule module) : Components.ChargeAOEs(module, AID.DepthCharge, 5);
class Extension2(BossModule module) : Components.StandardAOEs(module, AID.Extension2, 6);
class FeintParticleBeam(BossModule module) : Components.StandardChasingAOEs(module, new AOEShapeCircle(3f), AID.FeintParticleBeam1, AID.FeintParticleBeam2, 3f, 0.7f, 17)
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

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        // Mana Drain can land mid-cast: the opening hit still fires, nothing follows it
        if (spell.Action.ID is (uint)AID.ManaDrain or (uint)AID.DancingMad1)
            foreach (var c in Chasers)
                c.NumRemaining = Math.Min(c.NumRemaining, 1);
    }
}
class Penetration(BossModule module) : Components.CastGaze(module, AID.Penetration);
class Graft(BossModule module) : Components.StandardAOEs(module, AID.Graft, 5);
class AuraBurst(BossModule module) : Components.RaidwideCast(module, AID.AuraBurst);
class Garrotte(BossModule module) : Components.CastHint(module, AID.Garrotte2, "Kill Entanglement!", showCastTimeLeft: true);

class DancingMad(BossModule module) : Components.RaidwideInstant(module, AID.DancingMad1, 4.1f)
{
    private int _hits;

    public override void Update()
    {
        if (Activation != default && WorldState.CurrentTime > Activation.AddSeconds(6f))
        {
            Activation = default;
            _hits = 0;
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.ManaDrain:
                Activation = WorldState.FutureTime(Delay);
                _hits = 0;
                break;
            case (uint)AID.DancingMad1:
                ++NumCasts;
                Activation = WorldState.FutureTime(2.5f);
                break;
            case (uint)AID.DancingMad2:
                ++NumCasts;
                if (++_hits >= 4)
                {
                    Activation = default;
                    _hits = 0;
                }
                break;
        }
    }
}

class Haircut(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCone _shape = new(65.5f, 90f.Degrees());
    private readonly List<AOEInstance> _aoes = [];
    private Angle? _pendingOffset;
    private DateTime _pendingActivation;
    private AOEInstance? _locked;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        if (_locked is AOEInstance locked)
            _aoes.Add(locked);
        else if (_pendingOffset is Angle offset && Module.PrimaryActor.CastInfo?.Action.ID != (uint)AID.DepthCharge)
            _aoes.Add(new(_shape, Module.PrimaryActor.Position, Module.PrimaryActor.Rotation + offset, _pendingActivation));
        return _aoes;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.CoifChange1:
                _pendingOffset = 90f.Degrees();
                _pendingActivation = WorldState.FutureTime(9f);
                break;
            case (uint)AID.CoifChange2:
                _pendingOffset = -90f.Degrees();
                _pendingActivation = WorldState.FutureTime(9f);
                break;
            case (uint)AID.Unknown1:
            case (uint)AID.Unknown3:
                _pendingOffset = null;
                break;
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID is (uint)AID.Haircut1 or (uint)AID.Haircut2)
        {
            _pendingOffset = null;
            _locked = new(_shape, spell.LocXZ, spell.Rotation, Module.CastFinishAt(spell));
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID is (uint)AID.Haircut1 or (uint)AID.Haircut2)
        {
            _locked = null;
            _pendingOffset = null;
            ++NumCasts;
        }
    }
}

class BloodiedNail(BossModule module) : Components.Cleave(module, AID.BloodiedNail, new AOEShapeCone(15.5f, 45f.Degrees()), activeWhileCasting: false)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action.ID is (uint)AID.SplitEnd1 or (uint)AID.SplitEnd2)
            ++NumCasts;
    }
}

class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Entanglement, (uint)OID.GrandBijou, (uint)OID.Bijou1, (uint)OID.Bijou2, (uint)OID.LurkingLock]);

class LivingLocks(BossModule module) : Components.GenericAOEs(module)
{
    private readonly List<(ulong actorID, AOEShape shape, WPos pos, Angle rot, DateTime activation)> _entries = [];
    private readonly List<AOEInstance> _aoes = [];
    private DateTime _penetrationEnd;
    private static readonly AOEShapeDonut _shapeCurl = new(5f, 15f);
    private static readonly AOEShapeCircle _shapeTress = new(12f);
    private static readonly AOEShapeRect _shapeSwitch = new(63.6f, 9f);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        var count = _entries.Count;
        var span = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_entries);
        for (var i = 0; i < count; ++i)
        {
            ref readonly var e = ref span[i];
            _aoes.Add(new(e.shape, e.pos, e.rot, e.activation));
        }
        return _aoes;
    }

    public override void OnActorCreated(Actor actor)
    {
        AOEShape? shape = actor.OID switch
        {
            (uint)OID.LivingLock1 => _shapeCurl,
            (uint)OID.LivingLock2 => _shapeTress,
            (uint)OID.LivingLock3 => _shapeSwitch,
            _ => null
        };
        if (shape != null)
        {
            var delay = actor.OID == (uint)OID.LivingLock2 && _penetrationEnd != default && Math.Abs((WorldState.CurrentTime - _penetrationEnd).TotalSeconds) < 3f ? 3.7f : 9.5f;
            _entries.Add((actor.InstanceID, shape, actor.Position, actor.Rotation, WorldState.FutureTime(delay)));
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Penetration)
            _penetrationEnd = Module.CastFinishAt(spell);
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Penetration)
            _penetrationEnd = WorldState.CurrentTime;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.EvilCurl or (uint)AID.EvilTress or (uint)AID.EvilSwitch)
        {
            for (var i = _entries.Count - 1; i >= 0; --i)
            {
                if (_entries[i].actorID == caster.InstanceID)
                    _entries.RemoveAt(i);
            }
        }
    }

    public override void Update()
    {
        for (var i = _entries.Count - 1; i >= 0; --i)
        {
            var a = WorldState.Actors.Find(_entries[i].actorID);
            if (a == null || a.IsDead || a.IsDestroyed)
                _entries.RemoveAt(i);
        }
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 168, NameID = 4897, Incomplete = true)]
public class A25Calofisteri(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    private static readonly WPos ArenaCenter = new(-300.0f, -34.0f);
    private static readonly ArenaBoundsCustom ArenaShape = BuildArena();

    private static ArenaBoundsCustom BuildArena()
    {
        var keep = new PolygonClipper().UnionAll(new PolygonClipper.Operand(CurveApprox.Circle(29.5f, 0.05f).Select(d => d + (new WPos(-300.0f, -34.0f) - ArenaCenter))));
        var cuts = new PolygonClipper().UnionAll(new PolygonClipper.Operand(CurveApprox.Rect(new WPos(-300.0f, -4.26167f) - ArenaCenter, 0.0f.Degrees().ToDirection(), 16.5f, 1.25f)));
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
                (uint)OID.Entanglement => 3,
                (uint)OID.Bijou1 or (uint)OID.Bijou2 => 2,
                (uint)OID.GrandBijou or (uint)OID.LurkingLock => 1,
                (uint)OID.Boss => 0,
                _ => e.Priority
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Bijou1), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Bijou2), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.GrandBijou), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.LivingLock1), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.LivingLock2), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.LivingLock3), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.LurkingLock), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Entanglement), ArenaColor.Enemy);
    }
}
