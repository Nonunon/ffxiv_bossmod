namespace BossMod.RealmReborn.Dungeon.D18CopperbellHard.D182Gogmagolem;

public enum OID : uint
{
    Boss = 0x94D, // R2.200, x1
    Biggy = 0x94E, // R0.600, x1, spawns dead where Gogmagolem died, gets up ~8s later and must be killed before the room unseals
    ImprovedBlastingDevice = 0xA65, // R1.500, x1, spawns with Biggy, who smashes it
    BlastingCap = 0x94F, // R0.600, x4
    KindlingSprite = 0x951, // R0.800, x6
    ShatteringCap = 0x950, // R1.500, appears when Biggy smashes the Improved Blasting Device
    WaymakerBomb = 0xA7B, // R0.500, x1
    WaymakerBomb1 = 0x1E8FB7, // R0.500, x6, EventObj type
    BlastingDeviceObj = 0x1E8FB6, // R0.500, EventObj type, the Improved Blasting Device at (39.6,113.6): targetable when it can make a bomb
    EarthenHeartFire = 0x1E8FEA, // R0.500, EventObj type, left where Earthen Heart lands ~2s after, stays the whole fight
}

public enum SID : uint
{
    Carrying = 404, // player, carrying something: extra 1 a Waymaker Bomb (this fight), 3 a Crystallized Rock (Ouranos)
}

public enum AID : uint
{
    Romp = 399, // Biggy->self, 2.5s cast, range 6+R 90-degree cone
    StoneSkull = 443, // Boss->player, no cast, single-target
    AutoAttack = 872, // Boss->player, no cast, single-target
    Fire = 966, // KindlingSprite->player, 1.0s cast, single-target
    Rockslide = 1681, // Boss->self, no cast, range 45+R width 8 rect
    Plaincracker = 1682, // Boss->self, 1.0s cast, range 6+R circle
    EarthenHeart = 1683, // Boss->location, 2.5s cast, range 6 circle
    DarkFireIII = 1685, // KindlingSprite->location, no cast, range 5 circle
    Burst = 1691, // WaymakerBomb->location, no cast, range 6 circle
    SelfDestruct = 1693, // BlastingCap->self, 2.0s cast, range 6+R circle
    ShatteringSelfDestruct = 1684, // ShatteringCap->self, 3.7s cast, range 20 circle
}

public enum IconID : uint
{
    Icon1 = 1, // player
}

class Plaincracker(BossModule module) : Components.StandardAOEs(module, AID.Plaincracker, 8.2f);
class EarthenHeart(BossModule module) : Components.StandardAOEs(module, AID.EarthenHeart, 6);
class SelfDestruct(BossModule module) : Components.StandardAOEs(module, AID.SelfDestruct, 6.6f);
// the fire Earthen Heart leaves: Burns came at 3.4-5.3y from it and went at 6.0-6.5y (2026-11-30 PLD run), so the cast's 6y
class EarthenHeartFire(BossModule module) : Components.Voidzone(module, 6, (uint)OID.EarthenHeartFire);
// Biggy's device brings a Shattering Cap whose Self-destruct (20y) goes off as it dies at the cast's end (twice in the 11-28 MCH
// run, cut short by Biggy's death in the 11-30 run): kill it first, or get out
class ShatteringSelfDestruct(BossModule module) : Components.StandardAOEs(module, AID.ShatteringSelfDestruct, 21.5f);
class ShatteringCap(BossModule module) : Components.Adds(module, (uint)OID.ShatteringCap, 2);
class Romp(BossModule module) : Components.StandardAOEs(module, AID.Romp, new AOEShapeCone(6.6f, 45.Degrees()));

// Icon1 marks the player a Kindling Sprite targets with Fire (1s single-target cast); nothing to dodge

// Someone works the Improved Blasting Device (EventObj, targetable when ready), which puts a Waymaker Bomb next to it; picking
// that up gives Carrying (404) and swaps the hotbar to one button that puts it down where you stand. A bomb near Gogmagolem arms
// (timeline state 0x10) and bursts 0.7-3.1s later; one far from him lies unarmed and can be picked up again (2026-11-30 PLD run).
// The burst caught Nonu at 6.6y, so it's drawn 7y.
// The AI runs it: the closest non-healer works the device and picks the bomb up, carries it to 8y in front of Gogmagolem on his
// way to his target, and uses event item 2001222 (Waymaker Bomb, the only one in the sheet; a guess until seen working) to put it
// down. A bomb lying within 12y of him is left alone and kept 7y off; one dropped further away is picked up again.
class WaymakerBomb(BossModule module) : Components.GenericAOEs(module, AID.Burst)
{
    private static readonly AOEShapeCircle _shape = new(7);
    private static readonly ActionID _putDown = new(ActionType.KeyItem, 2001222);
    private const float Lead = 8;
    private readonly List<(Actor Bomb, DateTime Burst)> _armed = [];

    private IEnumerable<Actor> Lying => WorldState.Actors.Where(a => a.OID == (uint)OID.WaymakerBomb1 && a.IsTargetable && !_armed.Any(x => x.Bomb == a));
    // a fresh bomb appears 2-3y from the device; anywhere else within 12y of Gogmagolem it was put down for him
    private static readonly WPos _device = new(39.6f, 113.6f);
    private bool InPath(Actor bomb) => !bomb.Position.InCircle(_device, 4) && bomb.Position.InCircle(Module.PrimaryActor.Position, 12);

    // where the bomb goes: 8y in front of Gogmagolem, towards whoever he's after
    private WPos DropSpot()
    {
        var boss = Module.PrimaryActor;
        var target = WorldState.Actors.Find(boss.TargetID);
        var dir = target != null && target != boss && !target.Position.AlmostEqual(boss.Position, 0.5f) ? (target.Position - boss.Position).Normalized() : boss.Rotation.ToDirection();
        return boss.Position + dir * Lead;
    }

    // the closest living non-healer to the spot does the job
    private bool Runner(Actor actor, WPos at)
        => actor.Role != Role.Healer && Raid.WithoutSlot().Where(p => p.Role != Role.Healer).MinBy(p => (p.Position - at).LengthSq()) == actor;

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        var boss = Module.PrimaryActor;
        if (boss.IsDead || !boss.IsTargetable)
            return;

        foreach (var b in Lying.Where(InPath))
            hints.AddForbiddenZone(_shape, b.Position);

        var carrying = actor.FindStatus(SID.Carrying) != null;
        if (carrying)
        {
            var spot = DropSpot();
            hints.GoalZones.Add(AIHints.GoalProximity(spot, 2, 10));
            if (actor.Position.InCircle(spot, 2.5f))
                hints.ActionsToExecute.Push(_putDown, actor, ActionQueue.Priority.High);
            return;
        }
        if (Raid.WithoutSlot().Any(p => p.FindStatus(SID.Carrying) != null) || _armed.Count > 0)
            return; // someone has it, or one is about to go off

        if (Lying.Where(b => !InPath(b)).MinBy(b => (b.Position - actor.Position).LengthSq()) is { } loose)
        {
            if (Runner(actor, loose.Position))
                hints.InteractWithTarget = loose;
        }
        else if (!Lying.Any() && WorldState.Actors.FirstOrDefault(a => a.OID == (uint)OID.BlastingDeviceObj && a.IsTargetable) is { } device && Runner(actor, device.Position))
        {
            hints.InteractWithTarget = device;
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (actor.FindStatus(SID.Carrying) != null)
            hints.Add(actor.Position.InCircle(DropSpot(), 2.5f) ? "Put the bomb down now, then step out of its ring" : "Carry the bomb in front of Gogmagolem", false);
    }

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _armed.Select(b => new AOEInstance(_shape, b.Bomb.Position, default, b.Burst));

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID == (uint)OID.WaymakerBomb1 && state == 0x00100000) // timeline state 0x10 (vbm packs it as state << 16 | mask)
            _armed.Add((actor, WorldState.FutureTime(3.1f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _armed.RemoveAll(b => b.Bomb.Position.AlmostEqual(spell.TargetXZ, 1));
        }
    }

    public override void OnActorDestroyed(Actor actor) => _armed.RemoveAll(b => b.Bomb == actor);

    // a faint ring the size of the blast on every bomb lying unarmed and round whoever carries one, to eyeball it walking away (Nonu)
    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var b in WorldState.Actors.Where(a => a.OID == (uint)OID.WaymakerBomb1 && a.IsTargetable && !_armed.Any(x => x.Bomb == a)))
            Arena.AddCircle(b.Position, _shape.Radius, ArenaColor.Object);
        foreach (var p in Raid.WithoutSlot().Where(p => p.FindStatus(SID.Carrying) != null))
            Arena.AddCircle(p.Position, _shape.Radius, ArenaColor.Object);
    }
}

// Rockslide (instant 45y line, 8y wide) has no cast, marker or visual tell in the logs: the boss turns to a player and fires.

class KindlingSpriteAdds(BossModule module) : Components.Adds(module, (uint)OID.KindlingSprite);

// When Gogmagolem dies, Biggy (the goblin who rode it) appears on the spot, dead. About 8s later he gets up, smashes the Improved
// Blasting Device and fights until killed; the room stays sealed until then (2026-11-27 run: up 466.6, dead 471.6).
class Biggy(BossModule module) : Components.Adds(module, (uint)OID.Biggy, 1);

class D182GogmagolemStates : StateMachineBuilder
{
    public D182GogmagolemStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<KindlingSpriteAdds>()
            .ActivateOnEnter<Biggy>()
            .ActivateOnEnter<WaymakerBomb>()
            .ActivateOnEnter<Plaincracker>()
            .ActivateOnEnter<EarthenHeart>()
            .ActivateOnEnter<SelfDestruct>()
            .ActivateOnEnter<EarthenHeartFire>()
            .ActivateOnEnter<ShatteringSelfDestruct>()
            .ActivateOnEnter<ShatteringCap>()
            .ActivateOnEnter<Romp>()
            .Raw.Update = () => module.PrimaryActor.IsDeadOrDestroyed && ((D182Gogmagolem)module).BiggyDone;
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 18, NameID = 2285, Incomplete = true)]
public class D182Gogmagolem(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // Biggy is the second half of the fight: done once he has stood up and died, or if he never shows within 15s of the boss's death
    private bool _biggyUp;
    private DateTime _bossDied;
    public bool BiggyDone { get; private set; }

    protected override void UpdateModule()
    {
        if (!PrimaryActor.IsDeadOrDestroyed)
            return;
        if (_bossDied == default)
            _bossDied = WorldState.CurrentTime;
        var biggy = Enemies(OID.Biggy).FirstOrDefault();
        if (biggy != null && biggy.IsTargetable && !biggy.IsDead)
            _biggyUp = true;
        BiggyDone = _biggyUp ? biggy == null || biggy.IsDead : (WorldState.CurrentTime - _bossDied).TotalSeconds > 15;
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.Biggy), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.ShatteringCap), ArenaColor.Enemy);
    }

    // vnavmesh floor, closed at the west and north corridors (the east hook and south lobe are closed alcoves)
    // outline hand-edited in Arena Workbench (2026-11-29), 82 points
    private static readonly WPos ArenaCenter = new(28.7f, 111.9f);
    private static readonly ArenaBoundsCustom ArenaShape = new(27, new([new RelPolygonWithHoles([new(11.25f, -22.85f), new(11.94f, -21.48f), new(10.93f, -20.8f), new(10.34f, -19.62f), new(10.7f, -18.73f), new(12.44f, -17.57f), new(11.57f, -15.84f), new(12.74f, -11.42f), new(16.03f, -8.65f), new(16.6f, -3.66f), new(20.9f, -3.92f), new(21.8f, -1.23f), new(21.8f, 0.21f), new(21.05f, 0.45f), new(21.05f, 3.64f), new(22.8f, 5.39f), new(22.8f, 7.6f), new(16.9f, 7.6f), new(19.55f, 5.82f), new(19.55f, 4.8f), new(18.85f, 4.1f), new(17.98f, 4.1f), new(16.8f, 5.08f), new(16.8f, 6.1f), new(14.72f, 6.1f), new(13.99f, 6.63f), new(13.72f, 7.74f), new(13.05f, 7.95f), new(13.05f, 8.56f), new(12.09f, 9.5f), new(12.35f, 10.79f), new(10.8f, 12.08f), new(10.8f, 12.56f), new(12.08f, 13.33f), new(11.55f, 19.02f), new(12.52f, 21.6f), new(10.75f, 21.6f), new(9.71f, 22.64f), new(8.31f, 22.36f), new(4.58f, 23.36f), new(0.92f, 22.8f), new(-0.14f, 19.61f), new(-2.09f, 17.66f), new(-0.9f, 15.87f), new(-0.53f, 14.55f), new(-2.69f, 13.04f), new(-5.19f, 12.13f), new(-6.02f, 12.46f), new(-6.4f, 13.95f), new(-8.37f, 12.47f), new(-6.95f, 10.21f), new(-6.99f, 9.63f), new(-7.34f, 9.75f), new(-7.93f, 10.94f), new(-12.8f, 9.65f), new(-14.24f, 11.45f), new(-15.06f, 10.21f), new(-16.64f, 9.31f), new(-20.05f, 8.37f), new(-21.45f, 7.98f), new(-21.76f, 6.1f), new(-22.76f, 4.77f), new(-22.74f, -3.07f), new(-22.32f, -3.58f), new(-21.7f, -4.32f), new(-21.7f, -5.89f), new(-20.05f, -5.9f), new(-19.34f, -5.9f), new(-14.24f, -9.05f), new(-14.51f, -10.38f), new(-13.75f, -10.88f), new(-14.02f, -12.18f), new(-12.88f, -12.74f), new(-12.15f, -15.67f), new(-10.16f, -17.41f), new(-9.9f, -19.3f), new(-7.74f, -19.84f), new(-6.48f, -21.62f), new(-0.88f, -22.37f), new(-0.08f, -22.85f), new(0.68f, -23.31f), new(11.04f, -23.27f)])]));
}
