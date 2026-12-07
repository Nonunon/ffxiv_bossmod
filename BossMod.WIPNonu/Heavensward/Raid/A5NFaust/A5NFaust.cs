namespace BossMod.Heavensward.Raid.A5NFaust;

public enum OID : uint
{
    Boss = 0x150E, // R2.000, x2
}

public enum AID : uint
{
    AutoAttack = 871, // Boss->player, no cast, single-target
    Kaltstrahl = 5605, // Boss->self, no cast, range 6+R ?-degree cone
}

// untelegraphed frontal, ~7s after a Faust's first autoattack and every ~9.2s after; a Faust whose partner dies casts it again at once
class Kaltstrahl(BossModule module) : Components.GenericAOEs(module, AID.Kaltstrahl)
{
    private const float Interval = 9.2f;
    private const float ShowAhead = 3f;
    private static readonly AOEShapeCone _shape = new(8f, 45f.Degrees());
    private readonly Dictionary<ulong, DateTime> _next = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var f in Module.Enemies(OID.Boss))
            if (!f.IsDead && _next.TryGetValue(f.InstanceID, out var next) && (next - WorldState.CurrentTime).TotalSeconds < ShowAhead)
                yield return new(_shape, f.Position, f.Rotation, next);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.AutoAttack:
                if ((OID)caster.OID == OID.Boss)
                    _next.TryAdd(caster.InstanceID, WorldState.FutureTime(7f));
                break;
            case AID.Kaltstrahl:
                _next[caster.InstanceID] = WorldState.FutureTime(Interval);
                ++NumCasts;
                break;
        }
    }

    public override void OnActorDestroyed(Actor actor) => _next.Remove(actor.InstanceID);

    public override void OnIsDeadChanged(Actor actor)
    {
        if ((OID)actor.OID != OID.Boss || !actor.IsDead)
            return;
        _next.Remove(actor.InstanceID);
        foreach (var f in Module.Enemies(OID.Boss))
            if (!f.IsDead && _next.ContainsKey(f.InstanceID))
                _next[f.InstanceID] = WorldState.FutureTime(1.6f);
    }
}

class A5NFaustStates : StateMachineBuilder
{
    public A5NFaustStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Kaltstrahl>()
            .Raw.Update = () => module.Enemies(OID.Boss).All(e => e.IsDeadOrDestroyed);
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 136, NameID = 3745, Incomplete = true)]
public class A5NFaust(ModuleInit init) : BossModule(init, new(0f, -46f), new ArenaBoundsRect(12f, 18f))
{
    protected override void DrawEnemies(int pcSlot, Actor pc) => Arena.Actors(Enemies(OID.Boss), ArenaColor.Enemy);
}
