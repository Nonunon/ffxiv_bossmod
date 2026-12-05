namespace BossMod.RealmReborn.Dungeon.D19HaukkeManorHard;

// a debuff the healer should Esuna off (Void Blizzard's Slow, Abyssal Transfixion's Paralysis)
class Cleanse(BossModule module, uint statusID, string name) : BossComponent(module)
{
    private BitMask _targets;

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == statusID && Raid.TryFindSlot(actor, out var slot))
            _targets.Set(slot);
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == statusID && Raid.TryFindSlot(actor, out var slot))
            _targets.Clear(slot);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var (i, _) in Raid.WithSlot().IncludedInMask(_targets))
            hints.SetCleanseDeadline(i, DateTime.MinValue);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.Role == Role.Healer && _targets.Any())
            hints.Add($"Esuna {name} off {string.Join(", ", Raid.WithSlot().IncludedInMask(_targets).Select(p => p.Item2.Name))}", false);
    }
}
