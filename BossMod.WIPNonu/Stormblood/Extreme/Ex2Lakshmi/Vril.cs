namespace BossMod.Stormblood.Extreme.Ex2Lakshmi;

// three charges that only come back in phase 2 and from orbs, so save them for what can't be survived without
class VrilUse(BossModule module) : BossComponent(module)
{
    private DateTime _embrace;
    private ulong _pathTarget;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.ThePathOfLight)
            _pathTarget = actor.InstanceID;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.AlluringEmbraceVisual:
                _embrace = WorldState.FutureTime(15.7f);
                break;
            case AID.AlluringEmbrace:
                _embrace = default;
                break;
            case AID.ThePathOfLight:
            case AID.ThePathOfLightChanchala:
                _pathTarget = 0;
                break;
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Module.PrimaryActor.FindStatus(SID.Chanchala) != null)
            hints.Add("Chanchala: next hits need Vril");
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Wanted(actor) && actor.FindStatus(SID.Vril) == null)
            hints.Add("Use Vril!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (actor == Raid.Player() && Charges > 0 && Wanted(actor) && actor.FindStatus(SID.Vril) == null)
            hints.ActionsToExecute.Push(ActionID.MakeSpell(AID.Vril), actor, ActionQueue.Priority.VeryHigh);
    }

    private int Charges => WorldState.Client.DutyActions.FirstOrDefault(a => a.Action.ID == (uint)AID.Vril).CurCharges;

    private bool Wanted(Actor actor)
    {
        if (_embrace != default)
            return true;
        if (Module.PrimaryActor.FindStatus(SID.Chanchala) == null)
            return false;
        if (_pathTarget == actor.InstanceID)
            return true;
        return Module.PrimaryActor.CastInfo is { } cast && (AID)cast.Action.ID switch
        {
            AID.DivineDenial or AID.DivineDesire or AID.DivineDoubt => true,
            AID.ThePullOfLightChanchala => cast.TargetID == actor.InstanceID,
            AID.Stotram or AID.ThePallOfLightChanchala => actor == Raid.Player() && Charges > 2,
            _ => false
        };
    }
}

// one orb fills all three charges, they sit in the middle of the spears and are gone well before those hit
class VrilOrbs(BossModule module) : BossComponent(module)
{
    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Wanted(actor))
            hints.Add("Touch an orb to refill Vril", false);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Wanted(actor))
            hints.AddForbiddenZone(ShapeDistance.Intersection([.. Orbs().Select(o => ShapeDistance.InvertedCircle(o.Position, 1.5f))]), WorldState.FutureTime(3));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var o in Orbs())
            Arena.AddCircle(o.Position, 1, Wanted(pc) ? ArenaColor.Safe : ArenaColor.Object);
    }

    private bool Wanted(Actor actor)
        => actor == Raid.Player() && Orbs().Any() && WorldState.Client.DutyActions.FirstOrDefault(a => a.Action.ID == (uint)AID.Vril) is { MaxCharges: > 0 } vril && vril.CurCharges < vril.MaxCharges;

    private IEnumerable<Actor> Orbs() => Module.Enemies(OID.Vril).Where(z => !z.IsDead);
}

// Lakshmi brings back whoever dies without Vril, tougher than before
class Dreamers(BossModule module) : Components.AddsMulti(module, [OID.DreamingBrahmin, OID.DreamingShudra], 1)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (ActiveActors.Any())
            hints.Add("Get all four low, only kill the one with Vril");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var add in ActiveActors)
            hints.SetPriority(add, add.FindStatus(SID.Vril) != null ? 2 : add.HPRatio < 0.15f ? AIHints.Enemy.PriorityPointless : 1);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        base.DrawArenaForeground(pcSlot, pc);
        foreach (var add in ActiveActors.Where(a => a.FindStatus(SID.Vril) != null))
            Arena.AddCircle(add.Position, 2, ArenaColor.Danger);
    }
}
