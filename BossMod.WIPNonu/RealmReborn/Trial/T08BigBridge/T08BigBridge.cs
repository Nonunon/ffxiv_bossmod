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
    WindSlash = 2118, // Whirlwind->self, no cast, range 6 circle, when someone touches it (hits seen to 4.7y)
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
class Shriek(BossModule module) : Components.StandardAOEs(module, AID.Shriek, 4.65f);
class GigaJump(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.GigaJump, AID.GigaJump, 8, 5.6f);

// Whirlwinds sit on the floor for ~12s and blow up (6y) on whoever touches them; Nonu walked into five of the eleven
class Whirlwind(BossModule module) : Components.Voidzone(module, 6, (uint)OID.Whirlwind);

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

// Minimum (wiki): Gilgamesh goes after the shrunk player with Bitter End; if he's targeting a shrunk non-tank, stay out of reach
class Minimum(BossModule module) : BossComponent(module)
{
    private bool Hunted(Actor actor) => actor.FindStatus(SID.Minimum) != null && actor.Role != Role.Tank && Module.PrimaryActor.TargetID == actor.InstanceID;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Hunted(actor))
            hints.Add("Minimum: kite Gilgamesh!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Hunted(actor))
            hints.AddForbiddenZone(ShapeDistance.Circle(Module.PrimaryActor.Position, 10.5f));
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
            .ActivateOnEnter<Shriek>()
            .ActivateOnEnter<GigaJump>()
            .ActivateOnEnter<Whirlwind>()
            .ActivateOnEnter<Toad>()
            .ActivateOnEnter<Minimum>();
    }
}

// one Gilgamesh per part, so the arena follows where he spawns: part 1 is the wide stretch of the bridge (players stayed in
// x -77..-38, z -16..11; narrow bridge either side, a candidate for the Arena Workbench), part 3 the round room at the east end
// (19.5y in every direction from (126.3, 0)); part 2 is trash on the bridge between them
[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 76, NameID = 2665, Incomplete = true)]
public class T08BigBridge(ModuleInit init) : BossModule(init, init.Primary.Position.X < 0 ? BridgeCenter : RoomCenter, init.Primary.Position.X < 0 ? Bridge : Room)
{
    private static readonly WPos BridgeCenter = new(-57.5f, -2.5f);
    private static readonly ArenaBoundsRect Bridge = new(19.5f, 14);
    private static readonly WPos RoomCenter = new(126.3f, 0);
    private static readonly ArenaBoundsCircle Room = new(19.5f);

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.Enkidu), ArenaColor.Object);
    }
}
