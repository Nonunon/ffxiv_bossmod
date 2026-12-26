namespace BossMod.Stormblood.Dungeon.D14SaintMociannesArboretumHard.D143Tokkapchi;

public enum OID : uint
{
    Boss = 0x242B, // R3.600, x1
    MuddyDorpokkur = 0x242C, // R1.200, x0 (spawn during fight)
    MudSlime = 0x242E, // R1.000, x0 (spawn during fight)
    MudFloor = 0x1EA1A1, // R2.000, EventObj type
    DirtyPlatform = 0x1EA9FA, // R0.500, x0 (spawn during fight), EventObj type
    Helper = 0x233C // R0.500, x24, Helper type
}

public enum AID : uint
{
    AutoAttack = 872, // Boss/MuddyDorpokkur->player, no cast, single-target
    MuddyPuddles = 12576, // MuddyDorpokkur->self, 5.0s cast, range 4 circle
    Mudsling = 12597, // Boss->player, 3.0s cast, single-target
    Quickmire = 12598, // Helper->self, no cast, range 50, everything but clean platforms
    MudPie = 12599, // Boss->self, 3.0s cast, single-target
    QuagmireVisual = 12600, // Boss->self, 5.0s cast, single-target
    QuagmirePlatform = 12601, // Helper->player, no cast, range 6 circle, dirties a platform
    RoyalFlush = 12602, // Boss->self, 5.0s cast, range 8 circle
    BogBequest = 12603, // Boss->self, 5.0s cast, range 10-20 donut
    FeculentFlood = 12604, // Boss->self, 8.0s cast, range 40 60-degree cone
    FromMud = 12605, // Boss->self, no cast, single-target
    Teleport = 12606, // Boss->location, no cast, single-target
    Quagmire = 12828, // Helper->players, no cast, range 6 circle
    Rapture = 13196, // MudSlime->self, 3.0s cast, range 6 circle
    CorruptureWeak = 13197, // MudSlime->self, 3.0s cast, range 60 circle
    CorruptureStrong = 13216 // MudSlime->self, 3.0s cast, range 60 circle, slime was off the platforms
}

public enum IconID : uint
{
    Quagmire = 139 // player
}

class Mudsling(BossModule module) : Components.SingleTargetCast(module, AID.Mudsling);
class RoyalFlush(BossModule module) : Components.StandardAOEs(module, AID.RoyalFlush, 8);
class BogBequest(BossModule module) : Components.StandardAOEs(module, AID.BogBequest, new AOEShapeDonut(10, 20));
class FeculentFlood(BossModule module) : Components.StandardAOEs(module, AID.FeculentFlood, new AOEShapeCone(40, 30.Degrees()));
class MuddyPuddles(BossModule module) : Components.StandardAOEs(module, AID.MuddyPuddles, 4);
class Rapture(BossModule module) : Components.StandardAOEs(module, AID.Rapture, 6);
class CorruptureWeak(BossModule module) : Components.RaidwideCast(module, AID.CorruptureWeak);
class CorruptureStrong(BossModule module) : Components.RaidwideCast(module, AID.CorruptureStrong);
class MuddyDorpokkur(BossModule module) : Components.Adds(module, (uint)OID.MuddyDorpokkur, 1);

// can't be killed, but every hit shoves it away from whoever hit it
class MudSlime(BossModule module) : Components.AddsPointless(module, (uint)OID.MudSlime)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (ActiveActors.Any(s => !D143Tokkapchi.CleanPlatforms(Module).Any(p => s.Position.InCircle(p, 6))))
            hints.Add("Push the slime onto a clean platform!");
    }
}

class DirtyPlatform(BossModule module) : Components.Voidzone(module, 6, OID.DirtyPlatform);

class Quagmire(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Quagmire, AID.Quagmire, 6, 5.2f)
{
    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (IsSpreadTarget(actor) && D143Tokkapchi.CleanPlatforms(Module).Any(p => actor.Position.InCircle(p, 6)))
            hints.Add("Stay off the platforms!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (IsSpreadTarget(actor))
            foreach (var p in D143Tokkapchi.CleanPlatforms(Module))
                hints.AddForbiddenZone(ShapeDistance.Circle(p, 6.5f), Spreads[0].Activation);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.Quagmire or AID.QuagmirePlatform)
        {
            Spreads.Clear();
            ++NumFinishedSpreads;
        }
    }
}

// the mud rises 8s after the floor starts bubbling, or 10s when a slime is up
class Quickmire(BossModule module) : Components.GenericAOEs(module, AID.Quickmire, invertedText: "Stand on a clean platform!")
{
    private DateTime _activation;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_activation == default)
            yield break;
        var clean = D143Tokkapchi.CleanPlatforms(Module).ToList();
        if (clean.Count > 0)
            yield return new(new AOEShapeCustom(new(clean.Select(c => new RelPolygonWithHoles([.. CurveApprox.Circle(c, 6, 0.05f).Select(p => p - Module.Center)])).ToList())), Module.Center, default, _activation, ArenaColor.SafeFromAOE, Inverted: true);
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if ((OID)actor.OID == OID.MudFloor && state == 0x00010002 && actor.Position.AlmostEqual(Module.Center, 1))
            _activation = WorldState.FutureTime(Module.Enemies(OID.MudSlime).Any(s => !s.IsDead && s.IsTargetable) ? 10 : 8);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _activation = default;
        }
    }

    public override void Update()
    {
        if (_activation != default && WorldState.CurrentTime > _activation.AddSeconds(1))
            _activation = default;
    }
}

class D143TokkapchiStates : StateMachineBuilder
{
    public D143TokkapchiStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Mudsling>()
            .ActivateOnEnter<RoyalFlush>()
            .ActivateOnEnter<BogBequest>()
            .ActivateOnEnter<FeculentFlood>()
            .ActivateOnEnter<MuddyPuddles>()
            .ActivateOnEnter<Rapture>()
            .ActivateOnEnter<CorruptureWeak>()
            .ActivateOnEnter<CorruptureStrong>()
            .ActivateOnEnter<MuddyDorpokkur>()
            .ActivateOnEnter<MudSlime>()
            .ActivateOnEnter<DirtyPlatform>()
            .ActivateOnEnter<Quagmire>()
            .ActivateOnEnter<Quickmire>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 584, NameID = 7662, Incomplete = true)]
public class D143Tokkapchi(ModuleInit init) : BossModule(init, new(352.63f, -350.73f), arena)
{
    private static readonly WDir _wall = (-45).Degrees().ToDirection();
    private static readonly ArenaBoundsCustom arena = new(19.5f, new PolygonClipper().Simplify(new(CurveApprox.Circle(19.5f, 0.05f).Select(p => p - Math.Max(p.Dot(_wall) - 18.36f, 0) * _wall))));
    private static readonly WDir[] _platforms = [new(0, -11.31f), new(11.31f, 0), new(0, 11.31f), new(-11.31f, 0)];

    public static IEnumerable<WPos> CleanPlatforms(BossModule module) => _platforms.Select(p => module.Center + p).Where(p => !module.Enemies(OID.DirtyPlatform).Any(d => d.EventState != 7 && d.Position.AlmostEqual(p, 2)));
}
