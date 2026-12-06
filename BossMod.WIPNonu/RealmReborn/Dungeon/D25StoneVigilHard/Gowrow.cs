namespace BossMod.RealmReborn.Dungeon.D25StoneVigilHard.Gowrow;

public enum OID : uint
{
    Boss = 0xBA9, // R7.000, untargetable, outside the hallway wall in one of three spots
    Cannon = 0xBAA, // R3.700, x3, the three cannons along the wall (no actions)
    DragonflyHunter = 0xBA1, // R0.800, 5 per knockdown
    WatchWyvern = 0xBA8, // R3.600, with the third wave
    BerthaNorth = 0x1E9254, // EventObj at (31.9, -151.6), for his north spot (z -157.8)
    BerthaMiddle = 0x1E9255, // EventObj at (34.3, -143.9), for his middle spot (z -145.3)
    BerthaSouth = 0x1E9256, // EventObj at (31.7, -136.3), for his south spot (z -131.4)
}

public enum AID : uint
{
    Iceball = 2223, // Boss->player, no cast, single-target, about every 5s while he's up
}

// The hallway before Cuca Fera: Gowrow rises outside the east wall three times, at one of three spots, each level with one of
// the three cannons. A few seconds in, all three Berthas (interact, no targeting) light up together; the right one is the one
// level with him (the shooter stood by it every time: 12-03 AST96, 12-04 12:39 MCH, 12-05 12:43 AST and 16:04 MCH). Firing it
// knocks him down and a wave of adds comes in (5 Dragonfly Hunters from both ends, 5 more, then 2 and a Watch Wyvern).
class Bertha(BossModule module) : BossComponent(module)
{
    private IEnumerable<Actor> All => Module.Enemies(OID.BerthaNorth).Concat(Module.Enemies(OID.BerthaMiddle)).Concat(Module.Enemies(OID.BerthaSouth));
    private Actor? Correct => All.MinBy(b => MathF.Abs(b.Position.Z - Module.PrimaryActor.Position.Z));
    private Actor? Ready => Correct is { IsTargetable: true } b ? b : null;
    private bool _lit;
    private bool _fired; // he stays up ~6s after the shot while the adds come in

    public override void Update()
    {
        var ready = Ready != null;
        _fired |= _lit && !ready;
        _lit = ready;
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (!_fired)
            hints.Add(Ready != null ? "Fire the Bertha level with Gowrow (interact)" : "Gowrow is up: the Bertha level with him lights up soon");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        // the adds of the last wave are dead by the time he rises, so wait by the Bertha; core walks to it once it's interactable
        if (_fired)
            return;
        if (Ready is { } b)
            hints.InteractWithTarget = b;
        else if (Correct is { } idle)
            hints.GoalZones.Add(AIHints.GoalSingleTarget(idle.Position, 3, 0.5f));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var correct = Correct;
        foreach (var b in All)
            Arena.Actor(b, b == correct && !_fired ? ArenaColor.Safe : ArenaColor.Object, true);
    }
}

class GowrowStates : StateMachineBuilder
{
    public GowrowStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Bertha>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2780, Incomplete = true)]
public class Gowrow(ModuleInit init) : BossModule(init, new(27, -145), new ArenaBoundsRect(9, 35))
{
    // he's never targetable; the module lives while he's up (each rise is a new actor)
    protected override bool CheckPull() => !PrimaryActor.IsDestroyed;

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.DragonflyHunter).Concat(Enemies(OID.WatchWyvern)), ArenaColor.Enemy);
    }
}
