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

// Scuttle jumps him to a spot and Keelhaul hits from there 1.2s later along the jump: hits 0-10y out and up to 42 degrees off
// (2026-11-30 run), drawn 14y and 120 degrees from the Scuttle; the player he lands on is hit too, from any side (3 of 7 hits
// at 0.0y, behind his facing), so a 3y circle on the landing spot as well
class Keelhaul(BossModule module) : Components.GenericAOEs(module, AID.Keelhaul)
{
    private static readonly AOEShapeCone _shape = new(14, 60.Degrees());
    private static readonly AOEShapeCircle _landing = new(3);
    private AOEInstance? _next;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_next is { } k)
        {
            yield return k;
            yield return k with { Shape = _landing };
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Scuttle)
            _next = new(_shape, spell.TargetXZ, spell.Rotation, WorldState.FutureTime(1.2f));
        else if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _next = null;
        }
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
            .ActivateOnEnter<Musket>();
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
    // rectangle on the way to the Kraken (Nonu). Nothing is drawn for a copy that isn't in his room.
    private bool Elsewhere => !PrimaryActor.IsTargetable && !PrimaryActor.Position.InCircle(Center, 60);

    public override void DrawArena(int pcSlot, Actor pc, bool haveRisks, AIHints hints)
    {
        if (!Elsewhere)
            base.DrawArena(pcSlot, pc, haveRisks, hints);
    }
}
