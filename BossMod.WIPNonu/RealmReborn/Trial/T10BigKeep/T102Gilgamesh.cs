namespace BossMod.RealmReborn.Trial.T10BigKeep.T102Gilgamesh;

public enum OID : uint
{
    Boss = 0xE25, // R2.000, x1, inside the keep
    Helper = 0xE28, // R0.500, x26, named Gilgamesh / Dragon's Head, casts Icewind, Moonlight, Bloomshower, Sword Dance
    DragonsHead = 0xE2A, // R1.500, x4, spawn during fight, float along the edge
    IronChain = 0xE2B, // R1.000, spawn during fight, holds the Enchain target
    ElectrogeneticForce = 0xE42, // R1.000, the lightning orbs
}

public enum AID : uint
{
    AutoAttack = 3296, // Boss->player, no cast, single-target
    ElectrogeneticForce = 3326, // Boss->self, no cast, single-target
    InvisibleTouch = 3327, // ElectrogeneticForce->self, 2.0s cast, range 8 circle; 4 orbs 8y from the middle, then 8 on an outer ring ~3s later
    DragonsLair = 3328, // Boss->self, no cast, single-target, summons the heads
    Dragonfire = 3329, // DragonsHead->self, 3.0s cast, range 40+R width 4 rect
    Dragonspirit = 3330, // DragonsHead->self, 3.0s cast, range 6+R circle
    SwordDance = 3333, // Boss->self, 1.0s cast, single-target
    SwordDanceHit = 3334, // Helper->self, no cast, range 8+R 120-degree cone, 7 hits on the tank
    Enchain = 3335, // Boss->player, 3.0s cast, single-target, spawns an Iron Chain on the target (the Sage both times)
    WhirlwindSlash = 3349, // Boss->self, 3.0s cast, range 6+R circle
    BitterEnd = 3350, // Boss->self, no cast, range 8+R cone, on the tank (others hit up to 36 degrees off)
    IcewindB = 3337, // Helper->self, 2.5s cast, range 44+R width 4 rect
    Moonlight = 3338, // Helper->self, 2.0s cast, range 22+R circle, hit all 8 from 0.5 to 20.4y
    Bloomshower = 3339, // Helper->self, 2.5s cast, petal, a 90-degree donut sector 4-8y outward (see below)
    IcewindTrigger = 3483, // Boss->self, no cast, single-target
    MoonlightTrigger = 3484, // Boss->self, no cast, single-target
    BloomshowerTrigger = 3485, // Boss->self, no cast, single-target
    IcewindA = 3511, // Helper->self, 2.5s cast, range 44+R width 4 rect
    MoonlightA = 3512, // Helper->self, 2.0s cast, range 22+R circle
    BloomshowerA = 3513, // Helper->self, 2.5s cast, petal, a 90-degree donut sector 4-8y outward
}

public enum SID : uint
{
    Fetters = 668, // Boss->player, the Enchain target can't act
    Bleeding = 320, // Boss->player
}

public enum TetherID : uint
{
    Enchain1 = 1, // Boss->player, picks the Enchain target ~0.3s before the cast (or swaps in from 57 as it lands)
    Enchain31 = 31, // Boss->player, the chain itself, from the Iron Chain spawn until it dies
    Enchain57 = 57, // Boss->player, picks the Enchain target ~0.8s before the cast
}

// Icewind: 22 lines 4y wide on a grid 8y apart (north-south from z -22, east-west from x -3.6), in two waves 2s apart; the second
// wave is the first shifted 4y, so together they cover the floor. Only the next wave is risky, the one after is shown as a preview:
// stand in a square the first wave misses, then step diagonally (~5.7y) into one it just hit.
class Icewind(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeRect Shape = new(44.5f, 2);
    private readonly List<Actor> _casters = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_casters.Count == 0)
            yield break;
        var first = Module.CastFinishAt(_casters[0].CastInfo);
        foreach (var c in _casters)
        {
            var at = Module.CastFinishAt(c.CastInfo);
            var next = at < first.AddSeconds(1);
            yield return new(Shape, c.Position, c.CastInfo!.Rotation, at, next ? ArenaColor.Danger : ArenaColor.AOE, next);
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.IcewindA or AID.IcewindB)
        {
            _casters.Add(caster);
            _casters.SortBy(c => Module.CastFinishAt(c.CastInfo));
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.IcewindA or AID.IcewindB)
            _casters.Remove(caster);
    }
}

class Moonlight(BossModule module) : Components.RaidwideCast(module, AID.Moonlight);
class MoonlightA(BossModule module) : Components.RaidwideCast(module, AID.MoonlightA);

// Bloomshower: 24 petals in three rings round the middle (4 at 2y, 8 at 7.5y, 12 at 13y, 0.2-0.35s apart), each pointing outward.
// The sheet says an 8y cone with a flower omen, but the hollow middle is real: across two runs players stood 0.4-3.8y in front
// of a petal unhurt, while two hits landed at 4.7 and 5.4y, 43 degrees off. A 4-8y, 90-degree donut sector fits every position
// but one (a player 5.3y in front of a middle-ring petal, unhit); it is the quarter-donut Nonu saw in game.
class Bloomshower(BossModule module) : Components.StandardAOEs(module, AID.Bloomshower, new AOEShapeDonutSector(4, 8, 45.Degrees()));
class BloomshowerA(BossModule module) : Components.StandardAOEs(module, AID.BloomshowerA, new AOEShapeDonutSector(4, 8, 45.Degrees()));

class InvisibleTouch(BossModule module) : Components.StandardAOEs(module, AID.InvisibleTouch, 8);
class Dragonfire(BossModule module) : Components.StandardAOEs(module, AID.Dragonfire, new AOEShapeRect(41.5f, 2));
class Dragonspirit(BossModule module) : Components.StandardAOEs(module, AID.Dragonspirit, 7.5f);
class WhirlwindSlash(BossModule module) : Components.StandardAOEs(module, AID.WhirlwindSlash, 8);
class BitterEnd(BossModule module) : Components.Cleave(module, AID.BitterEnd, new AOEShapeCone(10, 45.Degrees()));

// Sword Dance: a 1s cast, then 7 cones on the tank from a helper at his position over ~3s; his front stays out of bounds for
// everyone else until the last one
class SwordDance(BossModule module) : Components.GenericAOEs(module, AID.SwordDanceHit)
{
    private static readonly AOEShapeCone Shape = new(8.5f, 60.Degrees());
    private DateTime _start;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_start != default && actor.InstanceID != Module.PrimaryActor.TargetID)
            yield return new(Shape, Module.PrimaryActor.Position, Module.PrimaryActor.Rotation, _start);
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.SwordDance)
        {
            _start = Module.CastFinishAt(spell);
            NumCasts = 0;
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction && ++NumCasts >= 7)
            _start = default;
    }
}

// Enchain: Gilgamesh tethers a player (1 or 57) just before the 3s cast; when it lands they are Fettered (can't act or move,
// bleeding) and an Iron Chain spawns where they stand. The chain carries Vulnerability Down (406, really damage taken down)
// by how close Gilgamesh is, rechecked as he moves: 4 stacks within ~5y, 2 stacks out to ~14y, none past that (three runs).
// So the target runs 15y+ from him while the tether is up, and the tank keeps him away from the chain until it dies.
class Enchain(BossModule module) : BossComponent(module)
{
    private const float KeepAway = 15;
    private const float TankKeepAway = 18; // he stands ~3y off his target, so this keeps him 15y from the chain
    private Actor? _target;

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (source == Module.PrimaryActor && tether.ID is (uint)TetherID.Enchain1 or (uint)TetherID.Enchain57)
            _target = WorldState.Actors.Find(tether.Target);
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.Enchain)
            _target = WorldState.Actors.Find(spell.TargetID) ?? _target;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Enchain)
            _target = null;
    }

    private Actor? Chain => Module.Enemies(OID.IronChain).FirstOrDefault(c => !c.IsDead && c.IsTargetable);

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.Role == Role.Tank && Module.PrimaryActor.TargetID == actor.InstanceID && Chain is var c && c != null)
            hints.Add("Pull Gilgamesh away from the Iron Chain!", (Module.PrimaryActor.Position - c.Position).Length() < KeepAway);
        if (_target == actor)
            hints.Add("Chained: get away from Gilgamesh!", (actor.Position - Module.PrimaryActor.Position).Length() < KeepAway);
        else if (_target != null)
            hints.Add("Chain incoming: kill the Iron Chain", false);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_target == actor)
            hints.AddForbiddenZone(ShapeDistance.Circle(Module.PrimaryActor.Position, KeepAway));
        if (actor.Role == Role.Tank && Module.PrimaryActor.TargetID == actor.InstanceID && Chain is var c && c != null)
            hints.AddForbiddenZone(ShapeDistance.Circle(c.Position, TankKeepAway));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (pc.Role == Role.Tank && Chain is var c && c != null)
            Arena.AddCircle(c.Position, KeepAway, (Module.PrimaryActor.Position - c.Position).Length() < KeepAway ? ArenaColor.Danger : ArenaColor.Safe);
        if (_target == null)
            return;
        Arena.AddLine(Module.PrimaryActor.Position, _target.Position, _target == pc ? ArenaColor.Danger : ArenaColor.Safe);
        if (_target == pc)
            Arena.AddCircle(Module.PrimaryActor.Position, KeepAway, ArenaColor.Danger);
    }
}

class T102GilgameshStates : StateMachineBuilder
{
    public T102GilgameshStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Icewind>()
            .ActivateOnEnter<Moonlight>()
            .ActivateOnEnter<MoonlightA>()
            .ActivateOnEnter<InvisibleTouch>()
            .ActivateOnEnter<Dragonfire>()
            .ActivateOnEnter<Dragonspirit>()
            .ActivateOnEnter<WhirlwindSlash>()
            .ActivateOnEnter<BitterEnd>()
            .ActivateOnEnter<SwordDance>()
            .ActivateOnEnter<Bloomshower>()
            .ActivateOnEnter<BloomshowerA>()
            .ActivateOnEnter<Enchain>();
    }
}

// inside the keep: players and the Dragon's Heads stayed within ~20y of the middle (the walkway in from part 1 is west)
[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 85, NameID = 2665, Incomplete = true)]
public class T102Gilgamesh(ModuleInit init) : BossModule(init, new(-25.6f, 0), new ArenaBoundsCircle(20))
{
    // wiki: free the chained player, and kill at least three Dragon's Heads before they fly off (50s) into Dragonstrike
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var e in hints.PotentialTargets)
            e.Priority = (OID)e.Actor.OID switch
            {
                OID.IronChain => 2,
                OID.DragonsHead => 1,
                _ => 0
            };
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.DragonsHead), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.IronChain), ArenaColor.Object);
    }
}
