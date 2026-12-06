namespace BossMod.RealmReborn.Dungeon.D25StoneVigilHard.Gowrow;

public enum OID : uint
{
    Boss = 0xBAA, // R3.700, x3, the three cannons along the wall (no actions); here for the whole hallway, so the module hangs on them
    Gowrow = 0xBA9, // R7.000, untargetable, outside the hallway wall in one of three spots; a new actor each rise
    DragonflyHunter = 0xBA1, // R0.800, 5 per knockdown
    WatchWyvern = 0xBA8, // R3.600, with the third wave
    BerthaNorth = 0x1E9254, // EventObj at (31.9, -151.6), for his north spot (z -157.8)
    BerthaMiddle = 0x1E9255, // EventObj at (34.3, -143.9), for his middle spot (z -145.3)
    BerthaSouth = 0x1E9256, // EventObj at (31.7, -136.3), for his south spot (z -131.4)
}

public enum AID : uint
{
    Iceball = 2223, // Gowrow->player, no cast, single-target, about every 5s while he's up
}

// The hallway before Cuca Fera: Gowrow rises outside the east wall three times, at one of three spots, each level with one of
// the three cannons. A few seconds in, all three Berthas (interact, no targeting) light up together; the right one is the one
// level with him (the shooter stood by it every time: 12-03 AST96, 12-04 12:39 MCH, 12-05 12:43 AST and 16:04 MCH). Firing it
// knocks him down and a wave of adds comes in (5 Dragonfly Hunters from both ends, 5 more, then 2 and a Watch Wyvern).
class Bertha(BossModule module) : BossComponent(module)
{
    private readonly HashSet<ulong> _rises = [];
    private bool _lit;
    private bool _fired; // he stays up ~6s after the shot while the adds come in

    public int Rises => _rises.Count;
    private Actor? Up => Module.Enemies(OID.Gowrow).FirstOrDefault(g => !g.IsDestroyed);
    private IEnumerable<Actor> All => Module.Enemies(OID.BerthaNorth).Concat(Module.Enemies(OID.BerthaMiddle)).Concat(Module.Enemies(OID.BerthaSouth));
    private Actor? Correct => Up is { } g && !_fired ? All.MinBy(b => MathF.Abs(b.Position.Z - g.Position.Z)) : null;
    private Actor? Ready => Correct is { IsTargetable: true } b ? b : null;

    public override void Update()
    {
        if (Up is { } g && _rises.Add(g.InstanceID))
            _fired = _lit = false;
        var ready = Ready != null;
        _fired |= _lit && !ready;
        _lit = ready;
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Correct != null)
            hints.Add(Ready != null ? "Fire the Bertha level with Gowrow (interact)" : "Gowrow is up: the Bertha level with him lights up soon");
    }

    // only once it's lit: walking over early (Nonu, 12-05 19:00) just stood the AI by a dead Bertha with Iceballs coming in
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Ready is { } b)
            hints.InteractWithTarget = b;
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var correct = Correct;
        foreach (var b in All)
            Arena.Actor(b, b == correct ? ArenaColor.Safe : ArenaColor.Object, true);
    }
}

class GowrowStates : StateMachineBuilder
{
    public GowrowStates(BossModule module) : base(module)
    {
        // runs from his first rise until his third knockdown's wave is dead, so the map stays up between rises
        TrivialPhase()
            .ActivateOnEnter<Bertha>()
            .Raw.Update = () => Module.PrimaryActor.IsDeadOrDestroyed || Module.FindComponent<Bertha>()?.Rises >= 3
                && !Module.Enemies(OID.Gowrow).Any(g => !g.IsDestroyed) && Module.Enemies(OID.DragonflyHunter).Concat(Module.Enemies(OID.WatchWyvern)).All(a => a.IsDeadOrDestroyed);
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2780, Incomplete = true)]
public class Gowrow(ModuleInit init) : BossModule(init, new(27, -145), new ArenaBoundsRect(9, 35))
{
    // Gowrow is never targetable and despawns between rises, so the module hangs on a cannon and starts at his first rise
    protected override bool CheckPull() => Enemies(OID.Gowrow).Any(g => !g.IsDestroyed);

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Enemies(OID.Gowrow).Where(g => !g.IsDestroyed), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.DragonflyHunter).Concat(Enemies(OID.WatchWyvern)), ArenaColor.Enemy);
    }
}
