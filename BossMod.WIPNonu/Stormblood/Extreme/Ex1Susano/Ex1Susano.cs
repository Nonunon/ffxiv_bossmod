namespace BossMod.Stormblood.Extreme.Ex1Susano;

class RasenKaikyo(BossModule module) : Components.StandardAOEs(module, AID.RasenKaikyo, 6);
class Ukehi(BossModule module) : Components.RaidwideCast(module, AID.Ukehi);
class Brightstorm(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Brightstorm, AID.Brightstorm, 6, 5.1f, 8);
class ThePartingClouds(BossModule module) : Components.StandardAOEs(module, AID.ThePartingClouds, new AOEShapeRect(53, 5));
class Stormsplitter(BossModule module) : Components.BaitAwayCast(module, AID.Stormsplitter, new AOEShapeRect(23.5f, 2), endsOnCastEvent: true);

class Churn(BossModule module) : Components.StayMove(module, 4)
{
    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if ((SID)status.ID == SID.Churning)
            SetState(Raid.FindSlot(actor.InstanceID), new(Requirement.Stay, status.ExpireAt));
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if ((SID)status.ID == SID.Churning)
            ClearState(Raid.FindSlot(actor.InstanceID));
    }
}

class YataNoKagami(BossModule module) : Components.Knockback(module, AID.YataNoKagami, stopAtWall: true)
{
    private Actor? _target;
    private DateTime _activation;

    public override IEnumerable<Source> Sources(int slot, Actor actor)
    {
        if (actor == _target)
            yield return new(Module.PrimaryActor.Position, 20, _activation);
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.YataNoKagami)
        {
            _target = actor;
            _activation = WorldState.FutureTime(5.3f);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _target = null;
        }
    }
}

class Seasplitter(BossModule module) : Components.GenericAOEs(module, AID.Seasplitter)
{
    private readonly List<AOEInstance> _aoes = [];

    private const float SafeStrip = 0.6f;
    private static readonly AOEShapeRect _shape = new(21.5f - SafeStrip, 20);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _aoes.Add(new(_shape, caster.Position + SafeStrip * spell.Rotation.ToDirection(), spell.Rotation, Module.CastFinishAt(spell)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Seasplitter3)
        {
            ++NumCasts;
            _aoes.RemoveAll(aoe => aoe.Rotation.AlmostEqual(spell.Rotation, 0.1f));
        }
    }
}

// all four gates cast, only the one holding the trapped player matters
class TheSealedGate(BossModule module) : BossComponent(module)
{
    private readonly List<Actor> _gates = [];

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.TheSealedGate)
            _gates.Add(caster);
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.TheSealedGate)
            _gates.Remove(caster);
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_gates.Count > 0)
            hints.Add("Break the gate with the trapped player, last on the enmity list!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (TrappedGate() is not { } trapped)
            return;
        foreach (var gate in _gates)
            hints.SetPriority(gate, gate == trapped ? 2 : AIHints.Enemy.PriorityInvincible);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (TrappedGate() is { } gate)
            Arena.AddCircle(gate.Position, 2, ArenaColor.Danger);
    }

    private Actor? TrappedGate() => _gates.FirstOrDefault(g => !g.IsDead && Raid.WithoutSlot().Any(p => p.FindStatus(SID.Fetters) != null && p.Position.InCircle(g.Position, 2.5f)));
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 244, NameID = 6221, Incomplete = true)]
public class Ex1Susano(ModuleInit init) : BossModule(init, new(0, 0), new ArenaBoundsCircle(20));
