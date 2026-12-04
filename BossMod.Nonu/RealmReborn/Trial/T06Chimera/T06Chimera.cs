namespace BossMod.RealmReborn.Trial.T06Chimera;

public enum OID : uint
{
    Boss = 0x6A3, // R3.700, x1
    CacophonyIce = 0x6A4, // R1.000, orb after a gelid charge, chases its icon target, explodes ~7s after spawning
    CacophonyThunder = 0x8AE, // R2.000, orb after a static charge, explodes ~6s after spawning
    IcePatch = 0x1E8D9C, // R0.500, EventObj type, left by ram's keeper ~1s after it lands, lasts ~63s
    StaticCloud = 0x1E8D9D, // R0.500, EventObj type, appears ~1.5s before each static charge
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    TheRamsBreath = 1102, // Boss->self, 2.0s cast, range 6+R 120-degree cone, heavy
    TheDragonsBreath = 1103, // Boss->self, 2.0s cast, range 6+R 120-degree cone, paralysis
    TheRamsVoice = 1104, // Boss->self, 3.0s cast, range 6+R circle, frostbite
    TheDragonsVoice = 1105, // Boss->self, 4.5s cast, range 7-30 donut, paralysis outside melee
    TheRamsKeeper = 1106, // Boss->location, 3.0s cast, range 6 circle, leaves an ice patch
    Cacophony = 1107, // Boss->self, no cast, single-target, summons the ice orb
    ChaoticChorus = 1108, // CacophonyIce/CacophonyThunder->self, no cast, range 6 circle
    TheScorpionsSting = 1282, // Boss->self, 2.0s cast, range 6+R 90-degree cone, behind him, poison
    StaticCharge = 1283, // Boss->self, no cast, single-target, next dragon's breath is instant
    GelidCharge = 1284, // Boss->self, no cast, single-target, next ram's breath is instant
    TheRamsVoiceCharged = 1285, // Boss->self, 2.5s cast, range 50+R circle, raidwide, frostbite
    TheRamsBreathInstant = 1336, // Boss->self, no cast, range 6+R 120-degree cone, 6-15s after a gelid charge
    TheDragonsBreathInstant = 1337, // Boss->self, no cast, range 6+R 120-degree cone, 10-13s after a static charge
    TheDragonsVoiceCharged = 1338, // Boss->self, 2.0s cast, range 7-30 donut, the quick one
    TheRamsKeeperCharged = 1339, // Boss->location, 2.5s cast, range 6 circle, leaves an ice patch
    CacophonyThunder = 1340, // Boss->self, no cast, single-target, summons the thunder orb
    TheLionsBreath = 1342, // Boss->self, no cast, range 6+R cone, small frontal auto-cleave
}

public enum SID : uint
{
    Heavy = 14,
    Paralysis = 17,
    Poison = 18,
    Frostbite = 268,
    Static = 326, // Boss->Boss, extra=0x0, after static charge, replaced by gelid
    Gelid = 327, // Boss->Boss, extra=0x0, after gelid charge, replaced by static
}

public enum IconID : uint
{
    Cacophony = 1, // player
}

// each head aims its own way: the casts already carry it in their rotation (dragon's breath starts at his facing +45, ram's at
// -45, the sting at +180), but the charged instants come from his facing, so those need the head's offset (Nonu saw them drawn
// straight ahead; dragon's misses 15-17 degrees right of his facing and ram's 17-21 left agree)
static class Breaths
{
    public static readonly AOEShapeCone Cast = new(9.7f, 60.Degrees());
    public static readonly AOEShapeCone RamInstant = new(9.7f, 60.Degrees(), -45.Degrees());
    public static readonly AOEShapeCone DragonInstant = new(9.7f, 60.Degrees(), 45.Degrees());
}

class TheRamsBreath(BossModule module) : Components.StandardAOEs(module, AID.TheRamsBreath, Breaths.Cast);
class TheDragonsBreath(BossModule module) : Components.StandardAOEs(module, AID.TheDragonsBreath, Breaths.Cast);
class TheScorpionsSting(BossModule module) : Components.StandardAOEs(module, AID.TheScorpionsSting, new AOEShapeCone(9.7f, 45.Degrees())); // the cast already points behind him
class TheRamsVoice(BossModule module) : Components.StandardAOEs(module, AID.TheRamsVoice, new AOEShapeCircle(9.7f));
class TheRamsVoiceCharged(BossModule module) : Components.RaidwideCast(module, AID.TheRamsVoiceCharged); // hit everyone at 9.2-11.7y, where the plain one missed at 10
class TheDragonsVoice(BossModule module) : Components.GroupedAOEs(module, [AID.TheDragonsVoice, AID.TheDragonsVoiceCharged], new AOEShapeDonut(7, 30));
class TheRamsKeeper(BossModule module) : Components.GroupedAOEs(module, [AID.TheRamsKeeper, AID.TheRamsKeeperCharged], new AOEShapeCircle(6));
class IcePatch(BossModule module) : Components.Voidzone(module, 6, (uint)OID.IcePatch); // TODO: patch size not measured, drawn as the keeper's 6y

// a charge puts an element buff on him (gelid 327, static 326; they replace each other and never fall off) and makes the next
// breath of that kind instant, 6-15s later; until it fires his front is drawn for everyone, as a warning only for a tank he faces
class ChargedBreath(BossModule module) : Components.GenericAOEs(module)
{
    private string _kind = "";
    private AOEShapeCone? _shape;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_shape != null)
        {
            var tankingIt = actor.InstanceID == Module.PrimaryActor.TargetID && actor.Role == Role.Tank;
            yield return new(_shape, Module.PrimaryActor.Position, Module.PrimaryActor.Rotation, Risky: !tankingIt);
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_kind.Length > 0)
            hints.Add($"{_kind} charged: instant frontal soon");
    }

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (actor != Module.PrimaryActor)
            return;
        if ((SID)status.ID == SID.Gelid)
            (_kind, _shape) = ("Ram's Breath", Breaths.RamInstant);
        else if ((SID)status.ID == SID.Static)
            (_kind, _shape) = ("Dragon's Breath", Breaths.DragonInstant);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.TheRamsBreathInstant or AID.TheDragonsBreathInstant)
            (_kind, _shape) = ("", null);
    }
}

// the orb spawns right after the icon, chases its target and explodes 5.5-7s later (from D093 Chimera in Cutter's Cry)
class Cacophony(BossModule module) : Components.GenericAOEs(module, AID.ChaoticChorus)
{
    private static readonly AOEShapeCircle Shape = new(6);
    private readonly List<(Actor Orb, DateTime Activation)> _orbs = [];
    private BitMask _targets;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _orbs.Select(o => new AOEInstance(Shape, o.Orb.Position, default, o.Activation));

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_targets[slot] && _orbs.Count > 0)
            hints.Add("Kite the orb!");
        else
            base.AddHints(slot, actor, hints);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (_targets[slot])
            foreach (var o in _orbs)
                hints.AddForbiddenZone(ShapeDistance.Circle(o.Orb.Position, 10));
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID is OID.CacophonyIce or OID.CacophonyThunder)
            _orbs.Add((actor, WorldState.FutureTime((OID)actor.OID == OID.CacophonyIce ? 7 : 6)));
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Cacophony)
            _targets.Set(Raid.FindSlot(actor.InstanceID));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _orbs.RemoveAll(o => o.Orb == caster);
            if (_orbs.Count == 0)
                _targets.Reset();
        }
    }
}

class T06ChimeraStates : StateMachineBuilder
{
    public T06ChimeraStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<TheRamsBreath>()
            .ActivateOnEnter<TheDragonsBreath>()
            .ActivateOnEnter<TheScorpionsSting>()
            .ActivateOnEnter<TheRamsVoice>()
            .ActivateOnEnter<TheRamsVoiceCharged>()
            .ActivateOnEnter<TheDragonsVoice>()
            .ActivateOnEnter<TheRamsKeeper>()
            .ActivateOnEnter<IcePatch>()
            .ActivateOnEnter<ChargedBreath>()
            .ActivateOnEnter<Cacophony>();
    }
}

// the real ground is an open cape with a crevice, climbable rocks and a long tongue south-west (traced from Nonu's edge runs, see
// reference/chimera-arena.png); too uneven to draw well, so this is the 21y circle the fights stay in (every fight-run position fits)
[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 74, NameID = 2162, Incomplete = true)]
public class T06Chimera(ModuleInit init) : BossModule(init, new(541.2f, -745.8f), new ArenaBoundsCircle(21));
