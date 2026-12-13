namespace BossMod.Heavensward.Dungeon.D12LostCityOfAmdaporHard.D121Achamoth;

public enum OID : uint
{
    Boss = 0x14CF,
    WhisperOfExistence = 0x1510,
    ToxicSquama = 0x14D0,
    PollenPuddle = 0x1E9F40
}

public enum AID : uint
{
    AutoAttack = 872,

    Proboscis = 5572,
    NeuroSquama = 5573,
    PsychoSquama = 5574,
    ToxicSquamaVisual = 5575,
    Dissipate = 5576,
    Enthrallment = 5571
}

public enum SID : uint
{
    VulnerabilityUp = 714,
    Heavy = 240
}

public enum IconID : uint
{
    ToxicSquama = 1
}

public enum TetherID : uint
{
    ToxicSquama = 17
}

class NeuroSquama(BossModule module) : Components.RaidwideCast(module, AID.NeuroSquama);
class Enthrallment(BossModule module) : Components.StandardAOEs(module, AID.Enthrallment, new AOEShapeCone(30.5f, 45f.Degrees()));
class PsychoSquama(BossModule module) : Components.StandardAOEs(module, AID.PsychoSquama, new AOEShapeCone(33.6f, 45f.Degrees()));

class NeuroSquamaFacing(BossModule module) : Components.CastCounter(module, AID.NeuroSquama)
{
    private DateTime _activation;
    private static readonly Angle a90 = 90f.Degrees();

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
        {
            _activation = Module.CastFinishAt(spell);
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
        {
            _activation = default;
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_activation != default)
        {
            hints.Add("Face a wall so your ghost's cone points outward!");
        }
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_activation != default)
        {
            hints.ForbiddenDirections.Add((Angle.FromDirection(Arena.Center - actor.Position), a90, _activation));
        }
    }
}

class ToxicCloud(BossModule module) : Components.Voidzone(module, 4, OID.ToxicSquama, moveHintLength: 3);

class PollenPuddle(BossModule module) : Components.Voidzone(module, 6f, (uint)OID.PollenPuddle, a => a.EventState == 7);

class D121AchamothStates : StateMachineBuilder
{
    public D121AchamothStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<NeuroSquama>()
            .ActivateOnEnter<NeuroSquamaFacing>()
            .ActivateOnEnter<Enthrallment>()
            .ActivateOnEnter<PsychoSquama>()
            .ActivateOnEnter<PollenPuddle>()
            .ActivateOnEnter<ToxicCloud>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 140, NameID = 4744, Incomplete = true)]
public class D121Achamoth(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos[] vertices = [new(-220f, -259.5f), new(-212.7f, -260.9f), new(-205.1f, -266.1f), new(-201f, -272.2f), new(-200.7f, -286.2f), new(-201.1f, -287.9f),
        new(-206.1f, -294.9f), new(-211.8f, -298.7f), new(-220f, -300.5f), new(-228.2f, -298.7f), new(-233.9f, -294.9f), new(-235.1f, -293.6f), new(-238.9f, -287.9f), new(-239.1f, -274f),
        new(-239f, -272.2f), new(-234.9f, -266.1f), new(-233.5f, -264.9f), new(-227.3f, -260.9f)];
    private static readonly WPos ArenaCenter = new(-219.9f, -280.0f);
    private static readonly ArenaBoundsCustom arena = new(20.6f, new PolygonClipper().Simplify(new(vertices.Select(v => v - ArenaCenter))));
}
