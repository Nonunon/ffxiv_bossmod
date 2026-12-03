namespace BossMod.Heavensward.Alliance.A34Scathach;

public enum OID : uint
{
    Boss = 0x194F,
    Connla = 0x19A,
    Connla2 = 0x1952,
    ShadowLimb = 0x1950,
    ShadowcourtJester = 0x1953,
    ChimeraPoppet = 0x1954,
    ShadowcourtHound = 0x1955,
    MeteorTower = 0x1EA24E,
}

public enum AID : uint
{
    AutoAttack = 7760,
    AutoAttack2 = 870,
    AutoAttack3 = 871,

    BigHug = 7631,
    BlindingShadow1 = 7476,
    BlindingShadow2 = 7598,

    Blizzard = 7777,
    Manos = 7379,
    MarrowDrain1 = 3342,
    MarrowDrain2 = 3340,

    NoxAOEFirst = 7458,
    NoxAOERest = 7457,

    ParticleBeam1 = 7463,
    ParticleBeam2 = 7464,
    Pitfall = 7377,
    FullSwing = 7378,

    Shadesmite1 = 7453,
    Shadesmite2 = 7636,
    Shadesmite3 = 7637,

    Shadespin = 7455,
    Shadespin1 = 7454,
    Shadespin2 = 7456,

    Shadethrust = 7459,
    ShadowRelease = 7380,
    Shred = 7460,
    Snuggle = 7630,
    Soar = 7451,
    TheDragonsVoice = 3344,
    TheRamsVoice = 3343,

    ThirtyArrows1 = 7471,
    ThirtyArrows2 = 7472,

    ThirtyCries = 7475,
    ThirtySickles = 7473,
    ThirtySouls = 7474,

    ThirtyThorns1 = 7467,
    ThirtyThorns2 = 7468,
    ThirtyThorns3 = 7469,
    ThirtyThorns4 = 7470,
    Unhand = 7461,

    Unknown = 7452,
    Unknown2 = 7376,

    VoidBlizzard = 7778,
}

public enum SID : uint
{
    VulnerabilityUp = 202,
    ShadowLimb = 1148,
    ShadowLinks = 1147,
    Weakness = 43,
    Transcendent = 418,
    Riled = 1146,
    Petrification = 610,
    EvasionDown = 32,
}

public enum IconID : uint
{
    Nox = 197,
    Icon62 = 62,
}

public enum TetherID : uint
{
    Tether2 = 2,
    Tether1 = 1,
}

class A34ScathachStates : StateMachineBuilder
{
    public A34ScathachStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ThirtyThorns>()
            .ActivateOnEnter<ThirtySouls>()
            .ActivateOnEnter<ThirtyArrows2>()
            .ActivateOnEnter<ThirtyArrows1>()
            .ActivateOnEnter<TheDragonsVoice>()
            .ActivateOnEnter<TheRamsVoice>()
            .ActivateOnEnter<Shadethrust>()
            .ActivateOnEnter<BlindingShadow1>()
            .ActivateOnEnter<Shadespin>()
            .ActivateOnEnter<ThirtySickles>()
            .ActivateOnEnter<Shadesmite>()
            .ActivateOnEnter<Shadesmite2>()
            .ActivateOnEnter<Shadesmite3>()
            .ActivateOnEnter<Nox>()
            .ActivateOnEnter<ThirtyCries>()
            .ActivateOnEnter<ShadowLinks>()
            .ActivateOnEnter<ShadowLimbGaze>()
            .ActivateOnEnter<ParticleBeamTowers>()
            .ActivateOnEnter<ConnlaSeparation>()
            .ActivateOnEnter<MarrowDrain1>()
            .ActivateOnEnter<MarrowDrain2>()
            .ActivateOnEnter<Pitfall>()
            .ActivateOnEnter<FullSwing>()
            .ActivateOnEnter<BigHug>()
            .ActivateOnEnter<Adds>();
    }
}

class ThirtySouls(BossModule module) : Components.RaidwideCast(module, AID.ThirtySouls);
class ThirtyArrows2(BossModule module) : Components.StandardAOEs(module, AID.ThirtyArrows2, new AOEShapeRect(35.5f, 4));
class ThirtyArrows1(BossModule module) : Components.StandardAOEs(module, AID.ThirtyArrows1, 8);
class TheDragonsVoice(BossModule module) : Components.StandardAOEs(module, AID.TheDragonsVoice, new AOEShapeDonut(8f, 30f));
class TheRamsVoice(BossModule module) : Components.StandardAOEs(module, AID.TheRamsVoice, 10.44f);
class Shadethrust(BossModule module) : Components.StandardAOEs(module, AID.Shadethrust, new AOEShapeRect(45f, 2.5f));
class BlindingShadow1(BossModule module) : Components.RaidwideCast(module, AID.BlindingShadow1);

class Shadespin(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCone _shape = new(30f, 45f.Degrees());
    private readonly List<AOEInstance> _aoes = [];
    private readonly List<(WPos pos, Angle rot, DateTime act)> _pending = [];
    private readonly List<(ulong id, WPos pos, Angle rot, DateTime act)> _locked = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        if (_locked.Count > 0)
        {
            for (var i = 0; i < _locked.Count; ++i)
            {
                var l = _locked[i];
                _aoes.Add(new(_shape, l.pos, l.rot, l.act));
            }
        }
        else
        {
            for (var i = 0; i < _pending.Count; ++i)
            {
                var p = _pending[i];
                _aoes.Add(new(_shape, p.pos, p.rot, p.act));
            }
        }
        return _aoes;
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Shadespin)
        {
            _pending.Clear();
            var act = Module.CastFinishAt(spell, 1.2f);
            _pending.Add((spell.LocXZ, spell.Rotation + 45f.Degrees(), act));
            _pending.Add((spell.LocXZ, spell.Rotation - 135f.Degrees(), act));
        }
        else if (spell.Action.ID == (uint)AID.Shadespin1)
        {
            _pending.Clear();
            var act = Module.CastFinishAt(spell, 1.2f);
            _pending.Add((spell.LocXZ, spell.Rotation - 45f.Degrees(), act));
            _pending.Add((spell.LocXZ, spell.Rotation + 135f.Degrees(), act));
        }
        else if (spell.Action.ID == (uint)AID.Shadespin2)
        {
            _pending.Clear();
            _locked.Add((caster.InstanceID, spell.LocXZ, spell.Rotation, Module.CastFinishAt(spell)));
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Shadespin2)
        {
            for (var i = _locked.Count - 1; i >= 0; --i)
            {
                if (_locked[i].id == caster.InstanceID)
                    _locked.RemoveAt(i);
            }
            ++NumCasts;
        }
    }
}

class ThirtyThorns(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _shape = new(8f);
    private readonly List<AOEInstance> _aoes = [];
    private (ulong id, WPos pos, DateTime act)? _entry;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        if (_entry is var (_, pos, act))
            _aoes.Add(new(_shape, pos, default, act));
        return _aoes;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.ThirtyThorns1)
            _entry = (0, caster.Position, WorldState.FutureTime(4.4f));
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.ThirtyThorns4)
            _entry = (caster.InstanceID, spell.LocXZ, Module.CastFinishAt(spell));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.ThirtyThorns4)
        {
            _entry = null;
            ++NumCasts;
        }
    }
}

class Shadesmite(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _shape = new(15f);
    private readonly List<AOEInstance> _aoes = [];
    private (ulong id, WPos pos, DateTime act)? _entry;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        if (_entry is var (_, pos, act))
            _aoes.Add(new(_shape, pos, default, act));
        return _aoes;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Soar)
            _entry = (0, spell.TargetXZ, WorldState.FutureTime(5f));
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Shadesmite1)
            _entry = (caster.InstanceID, spell.LocXZ, Module.CastFinishAt(spell));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Shadesmite1)
        {
            _entry = null;
            ++NumCasts;
        }
    }
}

class ThirtySickles(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle circle = new(15f);
    private AOEInstance[] _aoe = [];
    private bool _resolved;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.Shadespin:
            case (uint)AID.Shadespin1:
                if (!_resolved)
                {
                    _aoe = [new(circle, caster.Position, default, WorldState.FutureTime(5.2f))];
                }
                break;
            case (uint)AID.ThirtySickles:
                _aoe = [];
                _resolved = true;
                ++NumCasts;
                break;
        }
    }
}

class Shadesmite2(BossModule module) : Components.StandardAOEs(module, AID.Shadesmite2, 3);
class Shadesmite3(BossModule module) : Components.StandardAOEs(module, AID.Shadesmite3, 3);

class Pitfall(BossModule module) : Components.ProximityAOEs(module, AID.Pitfall, 25f);
class FullSwing(BossModule module) : Components.RaidwideCast(module, AID.FullSwing);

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
class ThirtyCries(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon62, AID.ThirtyCries, 6f, 5.1f);

abstract class MarrowDrain(BossModule module, Enum aid) : Components.StandardAOEs(module, aid, new AOEShapeCone(10.44f, 60.Degrees()));
class MarrowDrain1(BossModule module) : MarrowDrain(module, AID.MarrowDrain1);
class MarrowDrain2(BossModule module) : MarrowDrain(module, AID.MarrowDrain2);

class BigHug(BossModule module) : Components.StandardAOEs(module, AID.BigHug, new AOEShapeRect(5.25f, 1.5f));
class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Connla2, (uint)OID.ShadowLimb, (uint)OID.ShadowcourtJester, (uint)OID.ChimeraPoppet, (uint)OID.ShadowcourtHound]);

class ShadowLinks(BossModule module) : Components.StayMove(module)
{
    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.ShadowLinks && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0)
            PlayerStates[slot] = new(Requirement.Stay, status.ExpireAt);
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.ShadowLinks && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0)
            PlayerStates[slot] = default;
    }
}

class ShadowLimbGaze(BossModule module) : Components.GenericGaze(module, inverted: true)
{
    private readonly List<(Actor limb, ulong targetId)> _tethers = [];
    private readonly List<Eye> _eyes = [];

    public override IEnumerable<Eye> ActiveEyes(int slot, Actor actor)
    {
        _eyes.Clear();
        for (var i = 0; i < _tethers.Count; ++i)
        {
            var (limb, targetId) = _tethers[i];
            if (targetId == actor.InstanceID)
                _eyes.Add(new(limb.Position, WorldState.FutureTime(5f)));
        }
        return _eyes;
    }

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (source.OID == (uint)OID.ShadowLimb && tether.ID is (uint)TetherID.Tether1 or (uint)TetherID.Tether2)
        {
            for (var i = 0; i < _tethers.Count; ++i)
            {
                if (_tethers[i].limb == source)
                {
                    _tethers[i] = (source, tether.Target);
                    return;
                }
            }
            _tethers.Add((source, tether.Target));
        }
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (source.OID == (uint)OID.ShadowLimb && tether.ID is (uint)TetherID.Tether1 or (uint)TetherID.Tether2)
        {
            for (var i = _tethers.Count - 1; i >= 0; --i)
            {
                if (_tethers[i].limb == source)
                    _tethers.RemoveAt(i);
            }
        }
    }

    public override void Update()
    {
        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            var limb = _tethers[i].limb;
            if (limb.IsDead || limb.IsDestroyed)
                _tethers.RemoveAt(i);
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        base.DrawArenaForeground(pcSlot, pc);
        for (var i = 0; i < _tethers.Count; ++i)
        {
            var (limb, targetId) = _tethers[i];
            if (targetId == pc.InstanceID)
                Arena.AddLine(limb.Position, pc.Position, ArenaColor.Danger);
        }
    }
}

class ParticleBeamTowers(BossModule module) : Components.GenericTowers(module)
{
    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.MeteorTower)
            Towers.Add(new(actor.Position, 5f, 1, 24, activation: WorldState.FutureTime(9.8f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.ParticleBeam1 or (uint)AID.ParticleBeam2)
        {
            for (var i = Towers.Count - 1; i >= 0; --i)
            {
                if (Towers[i].Position.InCircle(spell.TargetXZ, 2f))
                    Towers.RemoveAt(i);
            }
        }
    }

    public override void Update()
    {
        for (var i = Towers.Count - 1; i >= 0; --i)
        {
            var a = Module.Enemies((uint)OID.MeteorTower).FirstOrDefault(x => x.Position.AlmostEqual(Towers[i].Position, 0.5f));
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
                    shapes.Add(ShapeDistance.Circle(t.Position, 5f));
            }
            hints.AddForbiddenZone(ShapeDistance.Union(shapes).Inverted(true), firstActivation);
        }
    }
}

class ConnlaSeparation(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        var conns = Module.Enemies((uint)OID.Connla2);
        var bpos = Module.PrimaryActor.Position;
        for (var i = 0; i < conns.Count; ++i)
        {
            var c = conns[i];
            if (!c.IsDead && !c.IsDestroyed && c.Position.InCircle(bpos, 15f))
            {
                hints.Add("Pull Connla away from Scathach!");
                break;
            }
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var conns = Module.Enemies((uint)OID.Connla2);
        var bpos = Module.PrimaryActor.Position;
        for (var i = 0; i < conns.Count; ++i)
        {
            var c = conns[i];
            if (!c.IsDead && !c.IsDestroyed && c.Position.InCircle(bpos, 15f))
                Arena.AddLine(bpos, c.Position, ArenaColor.Danger);
        }
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 220, NameID = 5515, Incomplete = true)]
public class A34Scathach(ModuleInit init) : BossModule(init, new(0, -50), new ArenaBoundsCircle(30))
{
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.Connla2 => 3,
                (uint)OID.ShadowLimb or (uint)OID.ShadowcourtJester or (uint)OID.ChimeraPoppet or (uint)OID.ShadowcourtHound => 2,
                (uint)OID.Boss => 0,
                _ => e.Priority
            };
        }
    }
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Connla), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Connla2), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ShadowLimb), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ShadowcourtJester), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ChimeraPoppet), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ShadowcourtHound), ArenaColor.Enemy);
    }
}
