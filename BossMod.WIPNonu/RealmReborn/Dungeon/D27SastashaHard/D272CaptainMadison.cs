namespace BossMod.RealmReborn.Dungeon.D27SastashaHard.D272CaptainMadison;

public enum OID : uint
{
    Boss = 0xCBB,
    CaptainsGuard = 0xCBC,
    CaptainsBoy = 0xCBD,
    CaptainsLeech = 0xCBE,
    CaptainsSlave = 0xCBF, // R0.500, Tackles a player and latches on (Grappled 608) until it dies
}

public enum SID : uint
{
    Grappled = 608, // CaptainsSlave->player, extra=0x64, can't move until the slave dies
}

public enum AID : uint
{
    AutoAttack = 870, // CaptainsBoy/Boss/CaptainsGuard->player, no cast, single-target
    Thunder = 968, // CaptainsLeech->player, 1.0s cast, single-target
    Water = 971, // CaptainsLeech->player, 1.0s cast, single-target
    Bloodstain = 1099, // CaptainsGuard->self, 2.5s cast, range 5 circle
    Rive = 1299, // CaptainsBoy->self, 2.5s cast, range 30+R width 2 rect
    Hornswaggle = 3062, // Boss->self, no cast, range 5+R cone
    WalkThePlank = 3067, // Boss->self, no cast, range 8+R circle, stuns; Scuttle follows ~2.2s later (solo runs only so far)
    Scuttle = 3063, // Boss->location, no cast, jumps there; Keelhaul follows 1.2s later
    Keelhaul = 3064, // Boss->self, no cast, range 12+R cone, along the jump; knocks back
    Aim = 3065, // Boss->self, no cast, single-target, then a marker and Musket
    Musket = 3066, // Boss->player, no cast, single-target, every ~1.25s at the marked player until he takes enough damage
    Tackle = 3068, // CaptainsSlave->player, no cast, single-target, then latches on
}

class Bloodstain(BossModule module) : Components.StandardAOEs(module, AID.Bloodstain, 5); // BMR draws 7.5
class Rive(BossModule module) : Components.StandardAOEs(module, AID.Rive, new AOEShapeRect(30.5f, 1)); // TODO: plus the boy's hitbox
// Kill order (Nonu): a Captain's Slave above everything, since it Tackles a player and holds them still until it dies (one held
// the White Mage 4.9s, then four grabbed all four players at once, 2026-11-30 run); then the weak crew (wiki); then Madison
class Slaves(BossModule module) : Components.Adds(module, (uint)OID.CaptainsSlave, 3)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        var held = Raid.WithoutSlot().Where(p => p.FindStatus(SID.Grappled) != null).Select(p => p.Name).ToList();
        if (held.Count > 0)
            hints.Add($"Kill the Captain's Slave on {string.Join(", ", held)}!");
    }
}
class Crew(BossModule module) : Components.AddsMulti(module, [(uint)OID.CaptainsGuard, (uint)OID.CaptainsBoy, (uint)OID.CaptainsLeech], 1);

// Walk the Plank (no cast, 8+R circle round him, hits 4.4-6.1y, stuns) opened his charge loop in all four solo runs and never in
// the two party runs. Then Scuttle jumps him at a player, and 1.2-1.7s after landing Keelhaul hits that player with a cone from the
// landing spot. If he lands beside the player the cone turns toward them (Scuttle facing 121/-149/140 became Keelhaul 176/-93/0,
// 2026-11-30 solo PLD run); in the 2026-12-02 party run he twice landed exactly on the White Mage and Keelhaul kept the jump's
// facing (131 and 112). Drawn 14y and 120 degrees plus a 3y circle on the landing spot. The charged player (nearest the landing
// spot) can't get out in time, so for them it's an outline like a cleave; everyone else gets it filled (in one of 13 casts it
// also hit two players beside the target).
class Keelhaul(BossModule module) : Components.GenericAOEs(module, AID.Keelhaul)
{
    private static readonly AOEShapeCone _shape = new(14, 60.Degrees());
    private static readonly AOEShapeCircle _landing = new(3);
    private (WPos Spot, Angle Jump, Actor? Target, DateTime At)? _next;
    private DateTime _plank;

    private Angle Direction(WPos spot, Angle jump, Actor? target)
        => target != null && !target.Position.InCircle(spot, 1) ? Angle.FromDirection(target.Position - spot) : jump;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_next is not var (spot, jump, target, at) || target == actor)
            yield break;
        yield return new(_shape, spot, Direction(spot, jump, target), at);
        yield return new(_landing, spot, default, at);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (_next is var (spot, jump, target, _) && target == pc)
        {
            _shape.Outline(Arena, spot, Direction(spot, jump, target), ArenaColor.Danger);
            _landing.Outline(Arena, spot, default, ArenaColor.Danger);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.WalkThePlank:
                _plank = WorldState.CurrentTime;
                break;
            case AID.Scuttle:
                var target = Raid.WithoutSlot().MinBy(p => (p.Position - spell.TargetXZ).LengthSq());
                _next = (spell.TargetXZ, spell.Rotation, target, WorldState.FutureTime(1.3f));
                break;
            case AID.Keelhaul:
                ++NumCasts;
                _next = null;
                break;
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_next == null && (WorldState.CurrentTime - _plank).TotalSeconds < 2.5)
            hints.Add("Walk the Plank: he charges someone next");
        else if (_next is var (_, _, target, _) && target != null)
            hints.Add($"Keelhaul on {target.Name}");
    }
}

// after Aim a marker goes on a player and he shoots them every ~1.25s until he takes enough damage (up to six shots in the
// 2026-11-30 run)
class Musket(BossModule module) : BossComponent(module)
{
    private Actor? _target;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == 1)
            _target = actor;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.Scuttle or AID.Hornswaggle)
            _target = null;
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_target != null)
            hints.Add($"Musket on {_target.Name}: burn Madison to stop it");
    }
}

class D272CaptainMadisonStates : StateMachineBuilder
{
    public D272CaptainMadisonStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Bloodstain>()
            .ActivateOnEnter<Rive>()
            .ActivateOnEnter<Slaves>()
            .ActivateOnEnter<Crew>()
            .ActivateOnEnter<Keelhaul>()
            .ActivateOnEnter<Musket>()
            .Raw.Update = () => module.PrimaryActor.IsDeadOrDestroyed && !((D272CaptainMadison)module).CrewLeft || ((D272CaptainMadison)module).DoneElsewhere;
    }
}

// ported from BossModReborn (Zaventh); 0 errors on the 2026-11-30 PLD run, everyone inside the rectangle
[ModuleInfo(Contributors = "Zaventh, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 28, NameID = 3015, Incomplete = true)]
// Nonu's wall run (2026-11-30 solo WHM): player centres stopped at x -121.3/-86.1 and z 114.5/153.7 all along each wall, so the
// walls are 0.5y further out; the old (-103,136) 36x40 sat ~2y north (unreachable strip north, AI pushed in from the south wall)
public class D272CaptainMadison(ModuleInit init) : BossModule(init, new(-103.7f, 134.1f), new ArenaBoundsRect(18.1f, 20.1f))
{
    // He shows up three times: the fight, a fleeing copy in his room for the add waves, and an untargetable cutscene copy on the
    // Kraken's deck (~250y away) that stands there ~76s before the Kraken spawns; that last one loaded this module and drew his
    // rectangle on the way to the Kraken; drawing nothing still left an empty radar window (Nonu). vbm unloads a module whose fight
    // ends, but only if it was active on an earlier update, so for a copy outside his room the module starts and ends one frame later.
    private bool Elsewhere => !PrimaryActor.IsTargetable && !PrimaryActor.Position.InCircle(Center, 60);
    private DateTime _startedElsewhere;
    // At low HP he runs off: this copy is removed and a fleeing one walks out of the room, while his last crew wave and the Slaves
    // fight on for up to ~22s (2026-12-02 party run). Ending the fight with him dropped them from the radar (Nonu), so it ends when
    // they're gone too.
    public bool CrewLeft => Enemies(OID.CaptainsGuard).Concat(Enemies(OID.CaptainsBoy)).Concat(Enemies(OID.CaptainsLeech)).Concat(Enemies(OID.CaptainsSlave)).Any(e => !e.IsDead);
    public bool DoneElsewhere => Elsewhere && _startedElsewhere != default && WorldState.CurrentTime > _startedElsewhere;

    protected override bool CheckPull()
    {
        if (base.CheckPull())
            return true;
        if (!Elsewhere)
            return false;
        _startedElsewhere = WorldState.CurrentTime;
        return true;
    }
}
