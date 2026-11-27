namespace BossMod.RealmReborn.Dungeon.D12AurumValeRework;

// Locksmith's Gold Lung and Miser's Mistress's Burrs stack on everyone; past 2 stacks they raise damage taken (wiki). Eating a
// Morbol Fruit (interact, 1s) clears them and gives Morbid Meal, a 20s lockout; the fruit stays for others. In Nonu's run
// (2026-11-27) the dragoon, paladin and astrologian each ate at 2 stacks and dropped back to 1 on the next tick.
// Non-tanks go eat at 2 stacks, tanks at 3 (they hold the boss).
public abstract class MorbolFruitCleanse(BossModule module, uint stackSID, uint[] fruits, string debuffName) : BossComponent(module)
{
    private const uint MorbidMeal = 4722;
    private readonly int[] _stacks = new int[PartyState.MaxAllianceSize];
    private readonly DateTime[] _lockedUntil = new DateTime[PartyState.MaxAllianceSize];

    private Actor? Closest(Actor actor) => fruits.SelectMany(Module.Enemies).Where(f => f.IsTargetable).MinBy(f => (f.Position - actor.Position).LengthSq());

    private bool ShouldEat(int slot, Actor actor)
    {
        if (slot < 0 || slot >= _stacks.Length || _lockedUntil[slot] > WorldState.CurrentTime)
            return false;
        var threshold = actor.Role == Role.Tank ? 3 : 2;
        return _stacks[slot] >= threshold;
    }

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (!Raid.TryFindSlot(actor, out var slot) || slot >= _stacks.Length)
            return;
        if (status.ID == stackSID)
            _stacks[slot] = status.Extra;
        else if (status.ID == MorbidMeal)
            _lockedUntil[slot] = status.ExpireAt;
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (!Raid.TryFindSlot(actor, out var slot) || slot >= _stacks.Length)
            return;
        if (status.ID == stackSID)
            _stacks[slot] = 0;
        else if (status.ID == MorbidMeal)
            _lockedUntil[slot] = default;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (ShouldEat(slot, actor) && Closest(actor) != null)
            hints.Add($"Eat a Morbol Fruit to clear {debuffName}!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (ShouldEat(slot, actor) && Closest(actor) is var fruit && fruit != null)
        {
            hints.GoalZones.Add(AIHints.GoalSingleTarget(fruit.Position, 2, 5));
            hints.InteractWithTarget = fruit;
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (ShouldEat(pcSlot, pc) && Closest(pc) is var fruit && fruit != null)
            Arena.AddCircle(fruit.Position, 1, ArenaColor.Safe);
    }
}
