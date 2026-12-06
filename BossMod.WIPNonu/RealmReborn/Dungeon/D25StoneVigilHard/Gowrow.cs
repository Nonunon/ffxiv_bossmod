namespace BossMod.RealmReborn.Dungeon.D25StoneVigilHard.Gowrow;

public enum OID : uint
{
    Boss = 0xBA9, // R7.000, Gowrow, untargetable, outside the hallway wall in one of three spots; a new actor each rise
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
    private readonly HashSet<ulong> _rises = [];
    private bool _lit;
    private bool _fired; // he stays up ~6s after the shot while the adds come in

    public int Rises => _rises.Count;
    private Actor? Up => Module.Enemies(OID.Boss).FirstOrDefault(g => !g.IsDestroyed);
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
        // runs from his first rise until his third knockdown's wave is dead, so the map stays up between rises; an active module
        // stays loaded after its primary despawns, and the later rises' own instances never activate (one active per type) and
        // unload with their actor. Hanging it on the cannons instead left their idle instances on screen after Cuca Fera (Nonu).
        TrivialPhase()
            .ActivateOnEnter<Bertha>()
            .Raw.Update = () => Module.FindComponent<Bertha>()?.Rises >= 3 && !Module.Enemies(OID.Boss).Any(g => !g.IsDestroyed)
                && Module.Enemies(OID.DragonflyHunter).Concat(Module.Enemies(OID.WatchWyvern)).All(a => a.IsDeadOrDestroyed);
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2780, Incomplete = true)]
public class Gowrow(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    private static readonly WPos ArenaCenter = new(22.2f, -144f);
    // vnavmesh floor (inflated 0.5y), cut at x 9 and z -98/-192 so a bit of each bend shows (Nonu walked the edges 12-05 19:55)
    private static readonly ArenaBoundsCustom ArenaShape = new(48, new([new RelPolygonWithHoles([new(-13.2f, 46f), new(-13.2f, 32.14f), new(-11.48f, 33.75f), new(-11.25f, 35.32f), new(-8.45f, 35.75f), new(-7.68f, 34.72f), new(-5.49f, 34.96f), new(-5.26f, 34.5f), new(-3.84f, 34.5f), new(-3.22f, 32.02f), new(-3.7f, 30.85f), new(-3.7f, 16.94f), new(-3.2f, 16.69f), new(-3.75f, 12.72f), new(-3.2f, 12.44f), new(-3.2f, 10.89f), new(-2.45f, 10.64f), new(-2.76f, 9.5f), new(-3.41f, 9.5f), new(-4.35f, 11.06f), new(-8.16f, 7.25f), new(-8.62f, 5.16f), new(-9.7f, 4.89f), new(-9.7f, 3.7f), new(-11.95f, 3.45f), new(-11.95f, -3.36f), new(-9.3f, -2.84f), new(-9.02f, -3.81f), new(-10.64f, -5.02f), new(-8.7f, -5.41f), new(-8.7f, -6.46f), new(-4.65f, -10.51f), new(-3.7f, -9.25f), new(-2.97f, -9.25f), new(-2.38f, -10.13f), new(-3.2f, -10.75f), new(-3.2f, -12.44f), new(-3.7f, -12.69f), new(-3.7f, -14.9f), new(-3.2f, -15.65f), new(-3.2f, -16.69f), new(-3.7f, -16.94f), new(-3.7f, -31.11f), new(-2.95f, -31.35f), new(-2.95f, -32.64f), new(-3.65f, -32.87f), new(-3.88f, -34.57f), new(-6.14f, -34.98f), new(-7.38f, -34.49f), new(-13.09f, -34.75f), new(-13.2f, -34.42f), new(-13.2f, -45.96f), new(-12.76f, -44.51f), new(-10.23f, -44.72f), new(-9.69f, -45.54f), new(-6.26f, -45.01f), new(-5.05f, -45.5f), new(3.86f, -45.5f), new(5.48f, -45.1f), new(4.97f, -43.84f), new(5.8f, -43.64f), new(5.8f, -42.56f), new(7.3f, -41.81f), new(7.3f, -32.94f), new(6.79f, -32.68f), new(6.55f, -21.24f), new(6.79f, -10.88f), new(7.56f, -9.53f), new(9.23f, -9.78f), new(12f, -7.01f), new(12.47f, -5.33f), new(13.3f, -4.77f), new(13.3f, 4.52f), new(12.51f, 5.04f), new(12.27f, 6.98f), new(8.66f, 10.59f), new(7.96f, 9.2f), new(6.79f, 9.03f), new(6.16f, 9.98f), new(6.78f, 10.8f), new(7.05f, 12.73f), new(6.8f, 31.93f), new(7.3f, 33.42f), new(7.3f, 42.06f), new(6.9f, 43.68f), new(5.64f, 43.17f), new(5.44f, 44f), new(4.36f, 44f), new(3.61f, 45.5f), new(-5.26f, 45.5f), new(-5.51f, 45f), new(-7.7f, 45f), new(-8.45f, 44f), new(-9.39f, 44f), new(-9.89f, 45f), new(-11.27f, 45f), new(-11.41f, 46f)])]));

    // he's never targetable; the module starts as he first rises
    protected override bool CheckPull() => !PrimaryActor.IsDestroyed;

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Enemies(OID.Boss).Where(g => !g.IsDestroyed), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.DragonflyHunter).Concat(Enemies(OID.WatchWyvern)), ArenaColor.Enemy);
    }
}
