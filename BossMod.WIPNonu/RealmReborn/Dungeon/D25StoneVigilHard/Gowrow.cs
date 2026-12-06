namespace BossMod.RealmReborn.Dungeon.D25StoneVigilHard.Gowrow;

public enum OID : uint
{
    Boss = 0xBA9, // R7.000, untargetable, outside the hallway wall in one of three spots
    Cannon = 0xBAA, // R3.700, x3, the three cannons along the wall (no actions)
    DragonflyHunter = 0xBA1, // R0.800, 5 per knockdown
    WatchWyvern = 0xBA8, // R3.600, with the third wave
    Bertha = 0x1E9254, // EventObj, interactable while he's up
}

public enum AID : uint
{
    Iceball = 2223, // Boss->player, no cast, single-target, about every 5s while he's up
}

// The hallway before Cuca Fera: Gowrow rises outside the wall three times (at z -131, -145 or -158). A few seconds in, the
// Bertha by the south cannon lights up; firing it (interact, no targeting) knocks him down and a wave of adds comes in from both
// ends (5 Dragonfly Hunters, 5 more, then 2 and a Watch Wyvern). Only the one Bertha EventObj at (31.9, -151.6) ever turned
// interactable, whichever spot he used (12-03 AST96, 12-04 12:39 MCH, 12-05 12:43 AST and 16:04 MCH), so that's the one used.
class Bertha(BossModule module) : BossComponent(module)
{
    private Actor? Ready => Module.Enemies(OID.Bertha).FirstOrDefault(b => b.IsTargetable);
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
            hints.Add(Ready != null ? "Fire the Bertha (interact) to knock Gowrow down" : "Gowrow is up: the Bertha lights up soon");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        // the adds of the last wave are dead by the time he rises, so wait by the Bertha; core walks to it once it's interactable
        if (_fired)
            return;
        if (Ready is { } b)
            hints.InteractWithTarget = b;
        else if (Module.Enemies(OID.Bertha).FirstOrDefault() is { } idle)
            hints.GoalZones.Add(AIHints.GoalSingleTarget(idle.Position, 3, 0.5f));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var b in Module.Enemies(OID.Bertha))
            Arena.Actor(b, b.IsTargetable ? ArenaColor.Safe : ArenaColor.Object, true);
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
public class Gowrow(ModuleInit init) : BossModule(init, new(32, -145), new ArenaBoundsRect(12, 32))
{
    // he's never targetable; the module lives while he's up (each rise is a new actor)
    protected override bool CheckPull() => !PrimaryActor.IsDestroyed;

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.DragonflyHunter).Concat(Enemies(OID.WatchWyvern)), ArenaColor.Enemy);
    }
}
