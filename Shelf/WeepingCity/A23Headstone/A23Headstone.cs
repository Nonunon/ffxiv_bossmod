namespace BossMod.Heavensward.Alliance.A23Headstone;

public enum OID : uint
{
    Boss = 0x166F,
    VoidFire = 0x1671,
    Parthenope = 0x1670,
    ButtonNW = 0x1EA04C,
    ButtonMid = 0x1EA04D,
    ButtonSE = 0x1EA04E,
    ProtectiveDome = 0x1EA04F,
}

public enum AID : uint
{
    AutoAttack = 872,
    FieryEpigraph = 6227,
    Epigraph = 6226,
    TremblingEpigraph = 6229,
    FlaringEpigraph = 6230,
    BigBurst = 6233,
}

public enum SID : uint
{
    BrinkOfDeath = 44,
    Weakness = 43,
    Invincibility = 1570,
    VulnerabilityDown = 350,
}

class A23HeadstoneStates : StateMachineBuilder
{
    public A23HeadstoneStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<TremblingEpigraph>()
            .ActivateOnEnter<FlaringEpigraph>()
            .ActivateOnEnter<FlaringEpigraphShield>()
            .ActivateOnEnter<BigBurst>()
            .ActivateOnEnter<Epigraph>()
            .ActivateOnEnter<Adds>();
    }
}

class TremblingEpigraph(BossModule module) : Components.RaidwideCast(module, AID.TremblingEpigraph);
class FlaringEpigraph(BossModule module) : Components.RaidwideCast(module, AID.FlaringEpigraph);
class BigBurst(BossModule module) : Components.RaidwideCast(module, AID.BigBurst);
class Epigraph(BossModule module) : Components.Cleave(module, AID.Epigraph, new AOEShapeRect(100f, 4f), activeWhileCasting: false);
class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.VoidFire, (uint)OID.Parthenope]);

class FlaringEpigraphShield(BossModule module) : BossComponent(module)
{
    private readonly List<Actor> _unpressedPads = [];
    private WPos? _domePos;
    private DateTime _resolveAt;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.FlaringEpigraph)
            _resolveAt = Module.CastFinishAt(spell);
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.FlaringEpigraph)
        {
            _resolveAt = default;
            _domePos = null;
            _unpressedPads.Clear();
        }
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        switch (actor.OID)
        {
            case (uint)OID.ButtonNW:
            case (uint)OID.ButtonMid:
            case (uint)OID.ButtonSE:
                if (state == 0x00040008 && !_unpressedPads.Contains(actor))
                    _unpressedPads.Add(actor);
                else if (state is 0x00200040 or 0x01000200)
                    _unpressedPads.Remove(actor);
                break;
            case (uint)OID.ProtectiveDome:
                if (state == 0x00100020)
                {
                    _domePos = actor.Position;
                    _unpressedPads.Clear();
                }
                else if (state == 0x00040008)
                {
                    _domePos = null;
                }
                break;
        }
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        if (_domePos is WPos dome)
        {
            Arena.ZoneCircle(dome, 9f, ArenaColor.SafeFromAOE);
        }
        else
        {
            var count = _unpressedPads.Count;
            for (var i = 0; i < count; ++i)
                Arena.ZoneCircle(_unpressedPads[i].Position, 2f, ArenaColor.SafeFromAOE);
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (_domePos is WPos dome)
        {
            Arena.AddCircle(dome, 9f, ArenaColor.Safe);
        }
        else
        {
            var count = _unpressedPads.Count;
            for (var i = 0; i < count; ++i)
                Arena.AddCircle(_unpressedPads[i].Position, 2f, ArenaColor.Safe);
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_domePos is WPos dome)
        {
            var inside = actor.FindStatus((uint)SID.VulnerabilityDown) != null || actor.Position.InCircle(dome, 9f);
            hints.Add(inside ? "Stay inside protective barrier" : "Stand inside protective barrier!", !inside);
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_domePos == null && _unpressedPads.Count > 0)
            hints.Add("Stand on glowing pads to activate barrier!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_domePos is WPos dome)
            hints.AddForbiddenZone(ShapeDistance.InvertedCircle(dome, 8.5f), _resolveAt != default ? _resolveAt : WorldState.FutureTime(10f));
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 168, NameID = 4868, Incomplete = true)]
public class A23Headstone(ModuleInit init) : BossModule(init, new(-184.52202f, 197.28719f), new ArenaBoundsCircle(16f)) // TODO: first shape of BMR's BuildArena; its cut-outs and unions not ported
{
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.VoidFire => 3,
                (uint)OID.Parthenope => 2,
                (uint)OID.Boss => 0,
                _ => e.Priority
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Parthenope), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.VoidFire), ArenaColor.Enemy);
    }
}
