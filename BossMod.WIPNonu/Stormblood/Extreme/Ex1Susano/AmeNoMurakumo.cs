namespace BossMod.Stormblood.Extreme.Ex1Susano;

class BladesShadow(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Ready().Any())
            hints.Add("A tank takes the blade");
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var blade in Ready())
            Arena.AddCircle(blade.Position, 2, ArenaColor.Safe);
    }

    private IEnumerable<Actor> Ready() => Module.Enemies(OID.BladesShadow).Where(b => b.IsTargetable);
}

class AmeNoMurakumo(BossModule module) : Components.Adds(module, (uint)OID.AmeNoMurakumo, 2);
class AmeNoMurakumoWipe(BossModule module) : Components.CastHint(module, AID.AmeNoMurakumoWipe, "Break the sword!", true);
class AmeNoMurakumoRect(BossModule module) : Components.StandardAOEs(module, AID.AmeNoMurakumoRectAOE, new AOEShapeRect(40, 3));

class SheerForce(BossModule module) : Components.RaidwideInstant(module, AID.SheerForce, 5)
{
    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.AmeNoMurakumoWipe)
            Activation = WorldState.FutureTime(1);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action == WatchedAction)
            Activation = WorldState.FutureTime(Delay);
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.AmeNoMurakumoWipe)
            Activation = default;
    }
}

// they drift to whoever holds the sword and burst on the first player they touch, the free tank meets them on the way
class DarkLevin(BossModule module) : Components.GenericAOEs(module, AID.Shock)
{
    private static readonly AOEShapeCircle _shape = new(6);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
        => actor.Role != Role.Tank && actor.FindStatus(SID.Clashing) == null ? Orbs().Select(o => new AOEInstance(_shape, o.Position)) : [];

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (Pops(actor))
            hints.Add("Pop the orbs!", false);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (Pops(actor))
            hints.GoalZones.Add(AIHints.GoalSingleTarget(Orbs().First().Position, 1.5f, 10));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var o in Orbs())
            Arena.AddCircle(o.Position, 1, Pops(pc) ? ArenaColor.Safe : ArenaColor.Object);
    }

    private bool Pops(Actor actor) => actor.Role == Role.Tank && actor.FindStatus(SID.Clashing) == null && Orbs().Any();
    private IEnumerable<Actor> Orbs() => Module.Enemies(OID.DarkLevin).Where(o => !o.IsDead);
}
