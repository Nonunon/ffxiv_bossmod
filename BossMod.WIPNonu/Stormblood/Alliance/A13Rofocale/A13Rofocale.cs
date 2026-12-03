namespace BossMod.Stormblood.Alliance.A13Rofocale;

public enum OID : uint
{
    Boss = 0x1FAF,
    Rofocale1 = 0x18D6,
    Rofocale2 = 0x2026,
    LinaMewrilah = 0x23E,
    Archaeodemon = 0x1FC3,
    Embrace = 0x20B7,
    DarkCircle1 = 0x1EA877,
    DarkCircle2 = 0x1EA879,
    DarkCircle3 = 0x1EA7F4,
    DarkCircle4 = 0x1EA873,
    DarkCircle5 = 0x1EA87A,
    DarkCircle6 = 0x1EA87B,
    DarkCircle7 = 0x1EA87D,
    DarkCircle8 = 0x1EA87C,
    DarkCircle9 = 0x1EA875,
    DarkCircle10 = 0x1EA878,
    DarkCircle11 = 0x1EA876,
    DarkCircle12 = 0x1EA874,
}

public enum AID : uint
{
    AutoAttack = 871,
    AutoAttackArchaeodemon = 872,

    CrushHelm1 = 9856,
    CrushHelm2 = 9857,
    CrushHelm3 = 9858,
    Chariot = 9844,

    CryOfVictory1 = 9845,
    CryOfVictory2 = 10060,

    CrushWeapon1 = 9859,
    CrushWeapon2 = 9860,

    Trample1 = 9846,
    Trample2 = 9847,
    Trample3 = 9848,
    Trample4 = 9849,
    Trample5 = 9850,
    Trample6 = 9851,
    Trample7 = 9852,
    Trample8 = 9853,
    Trample9 = 9854,
    Trample10 = 9855,

    Maverick1 = 9865,
    Maverick2 = 10022,

    Unknown = 9868,
    Karma = 9842,
    UnholyDarkness = 9843,
    HeavenlySubjugation1 = 9866,
    HeavenlySubjugation2 = 9867,
    Embrace1 = 9861,
    Embrace2 = 9862,
    Embrace3 = 9863,
    PompAndCircumstance = 9869,
    DarkGeas = 9864,
}

public enum SID : uint
{
    PhysicalVulnerabilityUp = 200,
    VulnerabilityUp = 714,
    DamageDown = 696,
    Weakness = 43,
    Transcendent = 418,
    Sprint = 481,
    Stun = 149,
    BrinkOfDeath = 44,
    Bind = 564,
    Bleeding = 320,
}

public enum IconID : uint
{
    Icon381 = 381,
    Icon23 = 23,
}

class A13RofocaleStates : StateMachineBuilder
{
    public A13RofocaleStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<CrushHelm>()
            .ActivateOnEnter<Chariot>()
            .ActivateOnEnter<ChariotBait>()
            .ActivateOnEnter<TrampleHint>()
            .ActivateOnEnter<ChariotRush>()
            .ActivateOnEnter<CryOfVictory>()
            .ActivateOnEnter<HeavenlySubjugation>()
            .ActivateOnEnter<HeavenlySubjugationAOE>()
            .ActivateOnEnter<PompAndCircumstance>()
            .ActivateOnEnter<PompAndCircumstanceAOE>()
            .ActivateOnEnter<DarkGeas>()
            .ActivateOnEnter<CrushWeapon2>()
            .ActivateOnEnter<Maverick>()
            .ActivateOnEnter<Karma>()
            .ActivateOnEnter<UnholyDarkness>()
            .ActivateOnEnter<Embrace2>()
            .ActivateOnEnter<EmbraceTraps>()
            .ActivateOnEnter<Adds>();
    }
}

class CrushHelm(BossModule module) : Components.SingleTargetCast(module, AID.CrushHelm1);
class Chariot(BossModule module) : Components.ChargeAOEs(module, AID.Chariot, 5f);
class CryOfVictory(BossModule module) : Components.GroupedAOEs(module, [AID.CryOfVictory1, AID.CryOfVictory2], new AOEShapeCone(60f, 90f.Degrees()));
class HeavenlySubjugation(BossModule module) : Components.RaidwideCast(module, AID.HeavenlySubjugation1);
class HeavenlySubjugationAOE(BossModule module) : Components.StandardAOEs(module, AID.HeavenlySubjugation1, new AOEShapeRect(100f, 15f));
class PompAndCircumstance(BossModule module) : Components.RaidwideCast(module, AID.PompAndCircumstance);
class PompAndCircumstanceAOE(BossModule module) : Components.StandardAOEs(module, AID.PompAndCircumstance, 20f);
class CrushWeapon2(BossModule module) : Components.StandardAOEs(module, AID.CrushWeapon2, 6f);
class Maverick(BossModule module) : Components.GroupedAOEs(module, [AID.Maverick1, AID.Maverick2], new AOEShapeRect(60f, 8f));
class Karma(BossModule module) : Components.StandardAOEs(module, AID.Karma, new AOEShapeCone(30f, 45f.Degrees()));
class UnholyDarkness(BossModule module) : Components.StandardAOEs(module, AID.UnholyDarkness, 8f);
class Embrace2(BossModule module) : Components.StandardAOEs(module, AID.Embrace2, 3f);

class ChariotBait(BossModule module) : Components.BaitAwayIcon(module, new AOEShapeRect(60f, 5f), (uint)IconID.Icon23, AID.Chariot, 8.3f)
{
    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Chariot)
            CurrentBaits.Clear();
    }
}

class TrampleHint(BossModule module) : BossComponent(module)
{
    private bool _active;

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_active)
            hints.Add("Figure-8 trample - stand in inner loops or outside!");
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Trample1)
            _active = true;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Trample10)
            _active = false;
    }
}

// the boss sprints along the arena ring; BMR draws an arc capsule (tube around an orbit arc), vbm has none,
// so it is a donut sector around the orbit center plus a circle at each end
class ChariotRush(BossModule module) : Components.GenericAOEs(module)
{
    private const float Tube = 5f;
    private static readonly Angle a25 = 25f.Degrees();
    private static readonly Angle a45 = 45f.Degrees();
    private static readonly Angle a70 = 70f.Degrees();

    private bool IsActive(Actor boss) => !boss.IsTargetable && boss.InCombat && !boss.IsDeadOrDestroyed && boss.FindStatus((uint)SID.Sprint) != null;
    private float Direction(Actor boss) => boss.Rotation.ToDirection().OrthoR().Dot(boss.Position - Arena.Center) < 0f ? -1f : 1f;

    private (WPos end, float radius, Angle mid, Angle half) Arc(WPos start, Angle length)
    {
        var r0 = start - Arena.Center;
        return (Arena.Center + r0.Rotate(length), r0.Length(), Angle.FromDirection(r0) + length * 0.5f, length.Abs() * 0.5f);
    }

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        var boss = Module.PrimaryActor;
        if (!IsActive(boss))
            yield break;
        var act = WorldState.FutureTime(0.6f);
        var (end, r, mid, half) = Arc(boss.Position, Direction(boss) * a45);
        yield return new(new AOEShapeDonutSector(Math.Max(r - Tube, 0f), r + Tube, half), Arena.Center, mid, act);
        yield return new(new AOEShapeCircle(Tube), boss.Position, default, act);
        yield return new(new AOEShapeCircle(Tube), end, default, act);
    }

    private DistFn ArcDistance(WPos start, Angle length)
    {
        var (end, r, mid, half) = Arc(start, length);
        return ShapeDistance.Union([ShapeDistance.DonutSector(Arena.Center, Math.Max(r - Tube, 0f), r + Tube, mid, half), ShapeDistance.Circle(start, Tube), ShapeDistance.Circle(end, Tube)]);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var boss = Module.PrimaryActor;
        if (!IsActive(boss))
            return;
        var pos = boss.Position;
        var mult = Direction(boss);
        hints.AddForbiddenZone(ArcDistance(pos, mult * a25), WorldState.FutureTime(0.6f));
        hints.AddForbiddenZone(ArcDistance(pos, mult * a45), WorldState.FutureTime(1.2f));
        hints.AddForbiddenZone(ArcDistance(pos, mult * a70), WorldState.FutureTime(2f));
        hints.TemporaryObstacles.Add(ShapeDistance.Circle(pos, 6f));
    }
}

class DarkGeas(BossModule module) : Components.GenericTowers(module)
{
    private static bool IsDarkCircle(uint oid) => oid is (uint)OID.DarkCircle1 or (uint)OID.DarkCircle2 or (uint)OID.DarkCircle3 or (uint)OID.DarkCircle4
        or (uint)OID.DarkCircle5 or (uint)OID.DarkCircle6 or (uint)OID.DarkCircle7 or (uint)OID.DarkCircle8
        or (uint)OID.DarkCircle9 or (uint)OID.DarkCircle10 or (uint)OID.DarkCircle11 or (uint)OID.DarkCircle12;

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (!IsDarkCircle(actor.OID))
            return;

        if (state == 0x00040004u)
        {
            var pos = actor.Position;
            var count = Towers.Count;
            for (var i = 0; i < count; ++i)
            {
                if (Towers[i].Position.AlmostEqual(pos, 1f))
                    return;
            }
            Towers.Add(new(pos, 2f, 1, 1, default, WorldState.FutureTime(20f)));
        }
        else if (state == 0x00010002u)
        {
            for (var i = Towers.Count - 1; i >= 0; --i)
            {
                if (Towers[i].Position.AlmostEqual(actor.Position, 1f))
                    Towers.RemoveAt(i);
            }
        }
    }

    public override void Update()
    {
        var now = WorldState.CurrentTime;
        for (var i = Towers.Count - 1; i >= 0; --i)
        {
            if (now > Towers[i].Activation.AddSeconds(5f))
                Towers.RemoveAt(i);
        }
    }

    public override void OnActorDestroyed(Actor actor)
    {
        if (!IsDarkCircle(actor.OID))
            return;

        for (var i = Towers.Count - 1; i >= 0; --i)
        {
            if (Towers[i].Position.AlmostEqual(actor.Position, 1f))
                Towers.RemoveAt(i);
        }
    }
}

class EmbraceTraps(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _shape = new(7f);
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void Update()
    {
        var now = WorldState.CurrentTime;
        for (var i = _aoes.Count - 1; i >= 0; --i)
        {
            if (now > _aoes[i].Activation)
                _aoes.RemoveAt(i);
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Embrace2)
            _aoes.Add(new(_shape, spell.LocXZ, default, WorldState.FutureTime(18f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Embrace3)
        {
            var pos = caster.Position;
            for (var i = _aoes.Count - 1; i >= 0; --i)
            {
                if (_aoes[i].Origin.AlmostEqual(pos, 2f))
                {
                    _aoes.RemoveAt(i);
                    break;
                }
            }
        }
    }

    public override void OnActorDestroyed(Actor actor)
    {
        if (actor.OID == (uint)OID.Embrace)
        {
            var pos = actor.Position;
            for (var i = _aoes.Count - 1; i >= 0; --i)
            {
                if (_aoes[i].Origin.AlmostEqual(pos, 2f))
                {
                    _aoes.RemoveAt(i);
                    break;
                }
            }
        }
    }
}

class Adds(BossModule module) : Components.Adds(module, (uint)OID.Archaeodemon);

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 281, NameID = 6941, Incomplete = true)]
public class A13Rofocale(ModuleInit init) : BossModule(init, new(106f, -191f), new ArenaBoundsCircle(29.5f))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        if (!PrimaryActor.IsDeadOrDestroyed)
            Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Archaeodemon), ArenaColor.Enemy);
    }
}
