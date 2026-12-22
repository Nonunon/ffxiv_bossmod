namespace BossMod.Heavensward.Dungeon.D16GreatGubalLibraryHard.D163Strix;

public enum OID : uint
{
    Boss = 0x176E,
    BehemothWard = 0x176F,
    Meteor = 0x1770,
    Helper = 0x1B2,
    LevitationCircle = 0x1E9582,
    WaterCircle = 0x1EA1D4,
    GravityCircle = 0x1EA1E2
}

public enum AID : uint
{
    AutoAttack = 872,
    CheckOut = 6478,
    Levitation = 6479,
    Gravity = 6480,
    Darkness = 6484,
    DarknessII = 6485,
    Quakes = 6486,
    TornadosVisual = 6487,
    Tornados = 6488,
    Imps = 6489,
    ThunderIIIVisual = 6490,
    ThunderIII = 6491,
    EclipticMeteor = 6492,
    EclipticMeteorVisual = 6493,
    MeteorImpact = 6494,
    Comet = 6505
}

public enum SID : uint
{
    Levitation = 12,
    Leaden = 67,
    LightningResistanceDownII = 1026,
    Imp = 1134
}

public enum IconID : uint
{
    ThunderIII = 24
}

class DarknessII(BossModule module) : Components.RaidwideCast(module, AID.DarknessII);
class Imps(BossModule module) : Components.CastHint(module, AID.Imps, "Turns players into imps");
class ThunderIII(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.ThunderIII, AID.ThunderIII, 3f, 7f);
class LevitationDrop(BossModule module) : Components.StandardAOEs(module, AID.Levitation, 6f);
class GravityDrop(BossModule module) : Components.StandardAOEs(module, AID.Gravity, 5f);
class MeteorImpact(BossModule module) : Components.ProximityAOEs(module, AID.MeteorImpact, 15f);
class Comet(BossModule module) : Components.StandardAOEs(module, AID.Comet, 4f);

// standing in a circle of the right kind gives the status that makes the next property harmless; it falls off within a second of stepping out, so stay in until it hits
abstract class PropertyCircles(BossModule module, OID circleOID, SID statusID, AID resolveCast, float radius, string hint) : BossComponent(module)
{
    private readonly IReadOnlyList<Actor> _circles = module.Enemies(circleOID);
    private DateTime _activation;

    private IEnumerable<Actor> ActiveCircles => _circles.Where(c => c.EventState != 7);
    private bool Active => WorldState.CurrentTime < _activation.AddSeconds(1.5f);

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == resolveCast)
            _activation = Module.CastFinishAt(spell);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Active && ActiveCircles.Any())
            hints.Add(hint, actor.FindStatus(statusID) == null);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var circles = ActiveCircles.ToList();
        if (Active && circles.Count > 0)
            hints.AddForbiddenZone(ShapeDistance.Union([.. circles.Select(c => ShapeDistance.Circle(c.Position, radius - 1))]).Inverted(), _activation);
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        foreach (var c in ActiveCircles)
        {
            if (Active)
                Arena.ZoneCircle(c.Position, radius, ArenaColor.SafeFromAOE);
            else
                Arena.AddCircle(c.Position, radius, ArenaColor.Object);
        }
    }
}

class Quakes(BossModule module) : PropertyCircles(module, OID.LevitationCircle, SID.Levitation, AID.Quakes, 6, "Stay in a levitation circle!");
class Tornados(BossModule module) : PropertyCircles(module, OID.GravityCircle, SID.Leaden, AID.TornadosVisual, 5, "Stay in a gravity circle!");

// stepping into water toggles Imp: it cures imps and turns everyone else into one
class WaterCircles(BossModule module) : BossComponent(module)
{
    private readonly IReadOnlyList<Actor> _circles = module.Enemies(OID.WaterCircle);
    private const float Radius = 4;

    private IEnumerable<Actor> ActiveCircles => _circles.Where(c => c.EventState != 7);
    private static bool IsImp(Actor actor) => actor.FindStatus(SID.Imp) != null;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (IsImp(actor))
        {
            if (ActiveCircles.Any())
                hints.Add("Step in the water to cure Imp!");
        }
        else if (ActiveCircles.Any(c => actor.Position.InCircle(c.Position, Radius)))
            hints.Add("GTFO from water, it turns you into an imp!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var imp = IsImp(actor);
        foreach (var c in ActiveCircles)
        {
            if (imp)
                hints.GoalZones.Add(AIHints.GoalSingleTarget(c.Position, 2.5f, 10));
            else
                hints.AddForbiddenZone(ShapeDistance.Circle(c.Position, Radius));
        }
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        var color = IsImp(pc) ? ArenaColor.SafeFromAOE : ArenaColor.AOE;
        foreach (var c in ActiveCircles)
            Arena.ZoneCircle(c.Position, Radius, color);
    }
}

// TODO: TornadosSpread (BMR GenericStackSpread) not ported

class EclipticMeteor(BossModule module) : Components.GenericLineOfSightAOE(module, AID.EclipticMeteor, 100, false)
{
    private static readonly WPos _origin = new(364, -154);
    private Actor? _caster;

    private void Refresh()
    {
        if (_caster?.CastInfo == null)
            return;
        var blockers = Module.Enemies(OID.Meteor).Where(m => !m.IsDeadOrDestroyed).Select(m => (m.Position, m.HitboxRadius)).ToList();
        if (blockers.Count > 0)
            Modify(_origin, blockers, Module.CastFinishAt(_caster.CastInfo, 1));
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.EclipticMeteorVisual)
        {
            _caster = caster;
            Refresh();
        }
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.Meteor)
            Refresh();
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _caster = null;
            Modify(null, []);
        }
    }
}

class D163StrixStates : StateMachineBuilder
{
    public D163StrixStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DarknessII>()
            .ActivateOnEnter<Imps>()
            .ActivateOnEnter<ThunderIII>()
            .ActivateOnEnter<LevitationDrop>()
            .ActivateOnEnter<GravityDrop>()
            .ActivateOnEnter<MeteorImpact>()
            .ActivateOnEnter<Comet>()
            .ActivateOnEnter<Quakes>()
            .ActivateOnEnter<Tornados>()
            .ActivateOnEnter<WaterCircles>()
            .ActivateOnEnter<EclipticMeteor>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 196, NameID = 5219, Incomplete = true)]
public class D163Strix(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos ArenaCenter = new(364, -154);
    private static readonly ArenaBoundsCustom arena = new(25.2f, new PolygonClipper().Union(new(CurveApprox.Circle(24.5f, 1 / 90f)),
        new(new WPos[] { new(338.9f, -158.9f), new(342.1f, -158.9f), new(342.1f, -149.1f), new(338.9f, -149.1f) }.Select(p => p - ArenaCenter))));

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.Meteor), ArenaColor.Object, true);
    }
}
