namespace BossMod.RealmReborn.Trial.T08BigBridge;

public enum OID : uint
{
    Boss = 0xB07, // R2.000, x1 per part: the bridge (part 1) and the round room at the far end (part 3)
    Enkidu = 0xB08, // R0.600, 1 in part 1, 6 in part 3; untargetable, chase and hit toads
    Bomb = 0xB09, // R0.400, spawn during fight, part 1 ends with it
    Whirlwind = 0xB72, // R1.000, spawn during fight (part 3), explode on whoever walks in
    CrossingBateleur = 0xB0A, // R0.900, part 2 adds on the bridge
    CrossingHippocerf = 0xB0B, // R1.650, part 2 adds on the bridge
}

public enum AID : uint
{
    AutoAttack = 871, // Boss/Enkidu/CrossingBateleur->player, no cast, single-target
    AutoAttackHippocerf = 870, // CrossingHippocerf->player, no cast, single-target
    Peck = 965, // CrossingBateleur->player, no cast, single-target
    BeakSnap = 601, // CrossingHippocerf->player, no cast, single-target
    Shriek = 603, // CrossingHippocerf->self, 3.0s cast, range 3+R circle
    WhirlwindSlash = 2108, // Boss->self, no cast, range 6+R circle
    WhirlwindSlashCast = 2109, // Boss->self, 3.0s cast, range 6+R circle
    BitterEnd = 2110, // Boss->self, no cast, range 8+R cone, on the tank (another hit 21 degrees off)
    BitterEndCast = 2111, // Boss->self, 3.0s cast, range 8+R 90-degree cone
    Pradamante = 2112, // Boss->location, no cast, range 6 circle, lands on a player's spot
    PradamanteCast = 2159, // Boss->location, 3.0s cast, range 6 circle
    GigaJump = 2113, // Boss->player, no cast, range 8 circle, 5.6s after icon 1
    FrogSong = 2114, // Boss->self, no cast, Toad (20s) on 1-6 players
    TinySong = 2115, // Boss->self, no cast, Minimum (20s) on 1-8 players
    RocketPunch = 2116, // Boss->player, no cast, single-target, Confused
    Grovel = 2117, // Boss->self, 17.0s cast, range 8 circle, around 50%
    WindSlash = 2118, // Whirlwind->self, no cast, range 6 circle, when someone comes within ~3y (hits seen to 6.3y)
    Burst = 2119, // Bomb->self, 3.0s cast, range 8 circle, ends part 1
}

public enum SID : uint
{
    Confused = 11,
    Minimum = 438,
    Toad = 439,
}

public enum IconID : uint
{
    GigaJump = 1, // player
}

class WhirlwindSlashCast(BossModule module) : Components.StandardAOEs(module, AID.WhirlwindSlashCast, 8);
class BitterEndCast(BossModule module) : Components.StandardAOEs(module, AID.BitterEndCast, new AOEShapeCone(10, 45.Degrees()));
class BitterEnd(BossModule module) : Components.Cleave(module, AID.BitterEnd, new AOEShapeCone(10, 45.Degrees()));
class PradamanteCast(BossModule module) : Components.StandardAOEs(module, AID.PradamanteCast, 6);
class Grovel(BossModule module) : Components.StandardAOEs(module, AID.Grovel, 8);
class Burst(BossModule module) : Components.StandardAOEs(module, AID.Burst, 8);
class GigaJump(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.GigaJump, AID.GigaJump, 8, 5.6f);

// Whirlwinds drift about for up to ~25s and blow up for 6y once anyone comes within ~3y (three runs: popped as a player reached
// 2.8-3.0y, a Red Mage stood at 3.4y and nothing happened; players inside 1.1y at the moment one spawned didn't set it off).
// One that spawns on a player arms after ~3.7s and pops on them. The actor lingers ~12s after it pops, so stop drawing it then.
// The trigger is always out of bounds; the blast only while someone else is close enough to set it off (4.5y), else a warning.
class Whirlwind(BossModule module) : Components.GenericAOEs(module, AID.WindSlash)
{
    private static readonly AOEShapeCircle Trigger = new(3.5f);
    private static readonly AOEShapeCircle Blast = new(6);
    private readonly HashSet<ulong> _popped = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var w in Module.Enemies(OID.Whirlwind).Where(w => !_popped.Contains(w.InstanceID)))
        {
            yield return new(Blast, w.Position, Risky: Raid.WithoutSlot().Any(p => p != actor && p.Position.InCircle(w.Position, 4.5f)));
            yield return new(Trigger, w.Position);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
            _popped.Add(caster.InstanceID);
    }
}

// a toad can't act and Enkidu chases it (in part 1 he hit the toad every 3s); keep away from every Enkidu until it wears off
class Toad(BossModule module) : BossComponent(module)
{
    private const float Radius = 6;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.FindStatus(SID.Toad) != null)
            hints.Add("Toad: kite Enkidu!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (actor.FindStatus(SID.Toad) != null)
            foreach (var e in Module.Enemies(OID.Enkidu))
                hints.AddForbiddenZone(ShapeDistance.Circle(e.Position, Radius));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (pc.FindStatus(SID.Toad) != null)
            foreach (var e in Module.Enemies(OID.Enkidu))
                Arena.AddCircle(e.Position, Radius, ArenaColor.Danger);
    }
}

// Minimum: the wiki says Gilgamesh goes after the shrunk player, but in two runs Tiny Song mostly hit the tank (once the whole
// party) and nothing landed because of it, so this is only a reminder, with no AI
class Minimum(BossModule module) : BossComponent(module)
{
    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.FindStatus(SID.Minimum) != null && actor.Role != Role.Tank && Module.PrimaryActor.TargetID == actor.InstanceID)
            hints.Add("Minimum: he's on you, keep away!");
    }
}

class T08BigBridgeStates : StateMachineBuilder
{
    public T08BigBridgeStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<WhirlwindSlashCast>()
            .ActivateOnEnter<BitterEndCast>()
            .ActivateOnEnter<BitterEnd>()
            .ActivateOnEnter<PradamanteCast>()
            .ActivateOnEnter<Grovel>()
            .ActivateOnEnter<Burst>()
            .ActivateOnEnter<GigaJump>()
            .ActivateOnEnter<Whirlwind>()
            .ActivateOnEnter<Toad>()
            .ActivateOnEnter<Minimum>();
    }
}

// one Gilgamesh per part, so the arena follows where he spawns: part 1 on the round platform mid-bridge, part 3 the round
// room at the east end; part 2 is trash on the bridge between them, left to the normal AI
// (Gilgamesh isn't there, so no module runs). Both floors are 20y circles in the vnavmesh mesh
// (part 1 within 0.04y, part 3 within 0.25y), with the bridge or corridor running off the west side.
[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 76, NameID = 2665, Incomplete = true)]
public class T08BigBridge(ModuleInit init) : BossModule(init, init.Primary.Position.X < 0 ? PlatformCenter : RoomCenter, new ArenaBoundsCircle(20))
{
    private static readonly WPos PlatformCenter = new(-55.25f, 0);
    private static readonly WPos RoomCenter = new(126.55f, 0);

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.Enkidu), ArenaColor.Object);
    }
}
