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
    TheRamsVoiceCharged = 1285, // Boss->self, 2.5s cast, sheet says range 50+R circle, every hit so far within 9.8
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
    Frostbite = 285,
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
class TheRamsVoice(BossModule module) : Components.GroupedAOEs(module, [AID.TheRamsVoice, AID.TheRamsVoiceCharged], new AOEShapeCircle(9.7f)); // TODO: confirm the charged one isn't bigger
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
            .ActivateOnEnter<TheDragonsVoice>()
            .ActivateOnEnter<TheRamsKeeper>()
            .ActivateOnEnter<IcePatch>()
            .ActivateOnEnter<ChargedBreath>()
            .ActivateOnEnter<Cacophony>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 74, NameID = 2162, Incomplete = true)]
// open ground on a cape (Nonu's edge lap, a corner run and the fight runs): the outline is the farthest floor anyone reached
// along each 5-degree ray from the fight spot, capped at 45y (the tongue to the south-west runs past 140y); the climbable rock
// either side of the north-east crevice (7y above the floor) is cut out, the crevice itself stays in
public class T06Chimera(ModuleInit init) : BossModule(init, new(541, -745.6f), CapeBounds)
{
    private static readonly WDir[] Outline = [new(0.00f, 34.93f), new(2.01f, 23.01f), new(3.91f, 22.18f), new(5.83f, 21.76f), new(7.51f, 20.65f), new(8.51f, 18.24f), new(10.03f, 17.37f), new(11.78f, 16.82f), new(13.20f, 15.73f), new(14.20f, 14.20f), new(15.57f, 13.06f), new(17.03f, 11.92f), new(19.61f, 11.32f), new(21.79f, 10.16f), new(23.48f, 8.55f), new(24.45f, 6.55f), new(39.61f, 6.98f), new(40.06f, 3.51f), new(39.75f, 0.00f), new(38.65f, -3.38f), new(38.40f, -6.77f), new(41.58f, -11.14f), new(41.21f, -15.00f), new(39.78f, -18.55f), new(38.01f, -21.94f), new(34.07f, -23.86f), new(30.56f, -25.65f), new(26.43f, -26.43f), new(22.59f, -26.93f), new(14.82f, -21.16f), new(13.06f, -22.63f), new(11.18f, -23.97f), new(9.05f, -24.85f), new(6.55f, -24.43f), new(4.39f, -24.90f), new(2.09f, -23.93f), new(0.00f, -20.60f), new(-1.87f, -21.43f), new(-3.86f, -21.87f), new(-5.80f, -21.65f), new(-8.08f, -22.21f), new(-10.33f, -22.16f), new(-12.88f, -22.31f), new(-15.99f, -22.84f), new(-19.05f, -22.70f), new(-21.48f, -21.48f), new(-23.50f, -19.72f), new(-25.88f, -18.12f), new(-28.32f, -16.35f), new(-31.02f, -14.47f), new(-34.11f, -12.41f), new(-37.46f, -10.04f), new(-41.62f, -7.34f), new(-44.83f, -3.92f), new(-45.00f, -0.00f), new(-44.83f, 3.92f), new(-44.32f, 7.81f), new(-43.47f, 11.65f), new(-42.29f, 15.39f), new(-40.78f, 19.02f), new(-38.97f, 22.50f), new(-36.86f, 25.81f), new(-34.47f, 28.93f), new(-31.82f, 31.82f), new(-28.93f, 34.47f), new(-25.81f, 36.86f), new(-22.50f, 38.97f), new(-19.02f, 40.78f), new(-15.39f, 42.29f), new(-11.65f, 43.47f), new(-7.81f, 44.32f), new(-3.92f, 44.83f)];
    private static readonly WDir[] RockWest = [new(0.08f, -20.16f), new(6.85f, -27.20f), new(7.10f, -27.09f), new(8.10f, -26.36f), new(8.89f, -25.59f), new(9.50f, -24.87f)];
    private static readonly WDir[] RockEast = [new(13.11f, -21.61f), new(20.40f, -20.84f), new(20.30f, -20.73f), new(19.29f, -20.13f), new(18.65f, -19.71f), new(18.30f, -19.54f), new(17.93f, -19.47f), new(16.51f, -19.82f), new(14.70f, -20.86f), new(13.51f, -21.40f)];

    public static readonly ArenaBoundsCustom CapeBounds = BuildBounds();

    private static ArenaBoundsCustom BuildBounds()
    {
        var rocks = new PolygonClipper.Operand();
        rocks.AddContour(RockWest);
        rocks.AddContour(RockEast);
        return new(45, new PolygonClipper().Difference(new(Outline), rocks));
    }
}
