namespace BossMod.RealmReborn.Dungeon.D22BrayfloxHard;

// Illuminati Snipers tether a player (84) and keep shooting them (Sniper Shot, no cast); the tether jumps to whoever crosses it.
// They die fast, so they're killed first, and the tank is told to take the tether meanwhile.
class Snipers(BossModule module, uint oid) : Components.Adds(module, oid, 2)
{
    private readonly Dictionary<ulong, Actor> _targets = [];

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == 84 && WorldState.Actors.Find(tether.Target) is { } t)
            _targets[source.InstanceID] = t;
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == 84)
            _targets.Remove(source.InstanceID);
    }

    private IEnumerable<(Actor sniper, Actor target)> Tethers()
    {
        foreach (var s in ActiveActors)
            if (_targets.TryGetValue(s.InstanceID, out var t))
                yield return (s, t);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.Role == Role.Tank && Tethers().Any(e => e.target.Role != Role.Tank))
            hints.Add("Take the Sniper's tether (walk through it) or kill the Sniper", false);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        base.DrawArenaForeground(pcSlot, pc);
        foreach (var (s, t) in Tethers())
            Arena.AddLine(s.Position, t.Position, t == pc ? ArenaColor.Danger : ArenaColor.Safe);
    }
}
