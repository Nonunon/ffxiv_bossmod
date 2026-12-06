namespace BossMod.RealmReborn.Dungeon.D25StoneVigilHard.D252CucaFera;

public enum OID : uint
{
    Boss = 0xBB8, // R6.250, x1
    Paleoaevis = 0xBB9, // R1.760, x4
    Sordes = 0xBBA, // R1.000, x15
    HouseDurendaireKnight = 0xBBB, // R0.500, x2
    HouseDurendaireKnight1 = 0xBBC, // R0.500, x2
    HouseDurendaireKnight2 = 0xBBD, // R0.500, x2
    HouseDurendaireKnight3 = 0xBBE, // R0.500, x2
    Bertha = 0xC1B, // R0.500, x16, the guns that fire
    Seat = 0xBB4, // R0.500, x4, 'Bertha' in each corner; targeting it mans that cannon
    Helper = 0xD25, // R0.500, x20
}

public enum AID : uint
{
    FastBlade = 717, // HouseDurendaireKnight/HouseDurendaireKnight1->Boss, no cast, single-target
    TrueThrust = 722, // HouseDurendaireKnight2/HouseDurendaireKnight3->Boss, no cast, single-target
    AutoAttack = 870, // Paleoaevis/HouseDurendaireKnight/HouseDurendaireKnight1->player/Boss, no cast, single-target
    AutoAttack1 = 871, // HouseDurendaireKnight2/HouseDurendaireKnight3->Boss, no cast, single-target
    AutoAttack2 = 872, // Boss/Sordes->HouseDurendaireKnight/HouseDurendaireKnight1/HouseDurendaireKnight2/HouseDurendaireKnight3, no cast, single-target
    HardStomp = 2299, // Boss->self, 5.0s cast, range 40+R circle
    Diamondback = 2300, // Boss->self, 2.5s cast, single-target
    Whipstream = 2302, // Helper->location, no cast, range 8 circle
    RollEnd = 2303, // Boss->self, no cast, single-target
    CannonballRicochet = 2304, // Helper->location, no cast, range 5 circle
    ElectricVelitation = 2305, // Paleoaevis->location, 3.0s cast, range 5 circle
    TailChase = 2306, // Sordes->self, 2.5s cast, range 3+R circle
    IronKiss = 2307, // Bertha->location, no cast, range 5 circle
    SpindlyFinger = 2308, // Bertha->location, no cast, range 5 circle
    CannonballRicochet1 = 2309, // Bertha->Boss, no cast, single-target
    FallingSky = 2336, // Boss->self, no cast, range 50+R circle
}

public enum SID : uint
{
    Stun = 149, // Bertha->Boss, Spindly Finger
    InvincibilityRoll = 325, // Boss, while she rolls
    Vertigo = 506, // Boss, 6s after a roll
    InvincibilityDiamondback = 529, // Boss, 6s after Diamondback
}

class HardStomp(BossModule module) : Components.RaidwideCast(module, AID.HardStomp, "Raidwide, stun it with Spindly Finger!");
class ElectricVelitation(BossModule module) : Components.StandardAOEs(module, AID.ElectricVelitation, 5);
class TailChase(BossModule module) : Components.StandardAOEs(module, AID.TailChase, 4);

// She rolls from the middle toward one corner cannon and back: an 8y circle about every 1.4s, no cast, ended by RollEnd. The
// first steps sit on the middle; the first one off it gives the line. Steps reached ~16.8y out in the 12-03/12-04 logs, but on
// 12-05 the roll still caught Nonu 0.2y outside a 25y path and threw her into the wall, so the path runs to the wall.
class Whipstream(BossModule module) : Components.GenericAOEs(module, AID.Whipstream)
{
    private static readonly AOEShapeRect Path = new(34, 8, 8);
    private AOEInstance? _aoe;
    public bool Rolling { get; private set; }

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => Utils.ZeroOrOne(_aoe);

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.Whipstream:
                Rolling = true;
                var dir = spell.TargetXZ - Arena.Center;
                if (_aoe is { } aoe)
                    _aoe = aoe with { Activation = WorldState.FutureTime(1.4f) };
                else if (dir.LengthSq() > 0.25f)
                    _aoe = new(Path, Arena.Center, Angle.FromDirection(dir), WorldState.FutureTime(1.4f));
                break;
            case AID.RollEnd:
                Rolling = false;
                _aoe = null;
                break;
        }
    }

    public override void Update()
    {
        // fallback if RollEnd is missed
        if (_aoe is { } aoe && WorldState.CurrentTime > aoe.Activation.AddSeconds(3))
        {
            _aoe = null;
            Rolling = false;
        }
    }
}

// The four House Durendaire Knights hold her: once they're all dead (Sordes go for them), Hard Stomp wipes the party.
class Knights(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        var alive = Module.Enemies(OID.HouseDurendaireKnight).Concat(Module.Enemies(OID.HouseDurendaireKnight1)).Concat(Module.Enemies(OID.HouseDurendaireKnight2)).Concat(Module.Enemies(OID.HouseDurendaireKnight3)).Count(k => !k.IsDead);
        hints.Add(alive > 0 ? $"Knights alive: {alive}/4" : "Knights alive: 0/4, Enrage imminent!");
    }
}

class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Paleoaevis, (uint)OID.Sordes]);

// The fight is played from the four corner cannons ('Bertha'). Targeting a cannon's seat mans it (Nonu), the
// OperatingSiegeMachine condition comes on (ws.Client.BallistaMode) and the hotbar becomes Iron Kiss (2712 in 5y, the GCD) and
// Spindly Finger (stun, 30s recast). Untargeting the seat gives the job actions back while the condition stays on (xan, and the
// 12-05 13:02 log), so being on a cannon is the condition plus the seat targeted. Core's interact on the seat never worked
// (12-05: the AI stood 2y off with it requested for 50s), so the seat goes into the AI's target list instead.
//
// The AI:
// - off a cannon, with adds on it that no manned cannon can shoot: fights them by hand
// - otherwise walks to the nearest free seat and targets it once close; with a roll heading there, it waits clear of the path
// - on a cannon: Spindly Finger on Hard Stomp (one stunner per cast, the seated player whose last one is oldest, anyone ready
//   joins 2s in), else Iron Kiss on the best add cluster 15-40y off, else on her while she can be hit; she reflects shots while
//   rolling or invincible (Cannonball Ricochet back on the shooter), so those hold
// - gets off (untargets the seat) for a roll or Velitation landing on it, or an add in melee that no other cannon covers;
//   adds still walking in get shot
class Cannons(BossModule module) : BossComponent(module)
{
    private const float SeatRange = 3.5f; // seated players sat 1-3y from their seat
    private const float ShotRadius = 5;
    private const float MinShot = 15; // TODO: real minimum unknown (wiki: too close can't be hit); humans never fired under 14.5y
    private const float MaxShot = 32; // from the seat, not the player: Iron Kiss says 40y, but the server takes it to ~32.6y off the seat
                                      // and rejects from ~32.7 (12-05 19:55 and 21:44, two different standing spots); the AI re-sent a
                                      // rejected one ~7 times a second. 34y from the player still let 33-34y shots through at 21:44.
    private const float AddReach = 15; // off a cannon, adds targeting us this close get fought by hand instead of walking to a seat
    private const float AddMelee = 6; // on a cannon, adds stay shootable until this close (12-05 16:04: leaving at 15y left the
                                      // cannon with the pack still 3-4s out, walking in through its own shots)
    private const float SpindlyRecast = 30;
    private readonly Dictionary<ulong, DateTime> _lastSpindly = [];
    private readonly Dictionary<ulong, ulong> _aim = []; // shooter -> add it's shooting at
    private DateTime _diamondbackEnd;
    private IEnumerable<Actor> Players => Raid.WithoutSlot(excludeNPCs: true); // the seats and knights sit in ally slots

    private static readonly ActionID IronKiss = ActionID.MakeSpell(Roleplay.AID.IronKiss);
    private static readonly ActionID SpindlyFinger = ActionID.MakeSpell(Roleplay.AID.SpindlyFinger);

    public bool Leaving { get; private set; }

    private Actor? SeatOf(Actor p) => WorldState.Actors.Find(p.TargetID) is { OID: (uint)OID.Seat } s && p.Position.InCircle(s.Position, SeatRange) ? s : null;
    public bool Manning(Actor p) => SeatOf(p) != null && (p != Raid.Player() || WorldState.Client.BallistaMode);

    // Diamondback's status lands 1.1-1.2s after the cast ends (12-05 19:00: 403.5 -> 404.6, 488.4 -> 489.6), and a shot fired in
    // that gap got reflected, so the hold bridges it (2s, or until the status shows)
    public bool Reflecting()
    {
        var boss = Module.PrimaryActor;
        return Module.FindComponent<Whipstream>()?.Rolling == true || boss.CastInfo?.IsSpell(AID.Diamondback) == true
            || WorldState.CurrentTime < _diamondbackEnd.AddSeconds(2)
            || boss.FindStatus(SID.InvincibilityDiamondback) != null || boss.FindStatus(SID.InvincibilityRoll) != null;
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (caster == Module.PrimaryActor && spell.IsSpell(AID.Diamondback))
            _diamondbackEnd = WorldState.CurrentTime;
    }

    private bool InRoll(int slot, Actor actor, WPos pos) => Module.FindComponent<Whipstream>()?.ActiveAOEs(slot, actor).Any(a => a.Check(pos)) == true;
    private bool InVelitation(int slot, Actor actor) => Module.FindComponent<ElectricVelitation>()?.ActiveAOEs(slot, actor).Any(a => a.Check(actor.Position)) == true;

    private bool CoveredByOthers(Actor actor, Actor add) => Players.Any(p => p != actor && Manning(p) && (SeatOf(p)?.Position ?? p.Position) is var o && add.Position.InCircle(o, MaxShot) && !add.Position.InCircle(o, MinShot));

    private List<Actor> AddsOnMe(Actor actor) => [.. Module.Enemies(OID.Paleoaevis).Concat(Module.Enemies(OID.Sordes))
        .Where(a => !a.IsDead && a.IsTargetable && a.TargetID == actor.InstanceID && a.Position.InCircle(actor.Position, AddReach) && !CoveredByOthers(actor, a))];

    private bool SpindlyReady(Actor p) => !_lastSpindly.TryGetValue(p.InstanceID, out var t) || (WorldState.CurrentTime - t).TotalSeconds > SpindlyRecast;

    // modules never see players' own casts, but each shot makes that corner's gun fire 2307/2308; the shooter sits next to it
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (caster.OID == (uint)OID.Bertha && (AID)spell.Action.ID == AID.SpindlyFinger
            && Players.Where(p => p.Position.InCircle(caster.Position, 6)).MinBy(p => (p.Position - caster.Position).LengthSq()) is { } shooter)
            _lastSpindly[shooter.InstanceID] = WorldState.CurrentTime;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (!Manning(actor))
            hints.Add("Man a cannon: target a Bertha", false);
        else if (Reflecting())
            hints.Add("Hold fire: shots are reflected", false);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        Leaving = false;
        var boss = Module.PrimaryActor;
        if (boss.IsDead)
            return;
        var onMe = AddsOnMe(actor);

        if (!Manning(actor))
        {
            if (onMe.Count > 0)
            {
                foreach (var a in onMe)
                    hints.SetPriority(a, 2);
                return;
            }
            var taken = Players.Where(p => p != actor).Select(SeatOf).Where(s => s != null).ToList();
            var seat = Module.Enemies(OID.Seat).Where(s => s.IsTargetable && !taken.Contains(s)).MinBy(s => (s.Position - actor.Position).LengthSq());
            if (seat == null || InRoll(slot, actor, seat.Position))
                return;
            hints.GoalZones.Add(AIHints.GoalSingleTarget(seat.Position, 2.5f, 100));
            if (actor.Position.InCircle(seat.Position, SeatRange))
            {
                hints.PotentialTargets.Add(new(seat, 0, false, "cannon seat") { ShouldBeTargeted = true });
                // manning it is target, then interact (Nonu right-clicks it); core's interact alone never took (12-05), likely
                // because the seat wasn't targeted yet
                if (actor.TargetID == seat.InstanceID)
                    hints.InteractWithTarget = seat;
            }
            return;
        }

        var stunning = false;
        if (boss.CastInfo?.IsSpell(AID.HardStomp) == true && boss.FindStatus(SID.Stun) == null && SpindlyReady(actor))
        {
            var stunner = Players.Where(p => Manning(p) && SpindlyReady(p)).MinBy(p => _lastSpindly.GetValueOrDefault(p.InstanceID));
            if (stunner == actor || boss.CastInfo.ElapsedTime > 2)
            {
                hints.ActionsToExecute.Push(SpindlyFinger, boss, ActionQueue.Priority.High, targetPos: boss.PosRot.XYZ());
                stunning = true;
            }
        }

        // seated, nothing can be dodged, so get off for a roll or Velitation landing here, or an add that's reached us
        if (!stunning && (InRoll(slot, actor, actor.Position) || InVelitation(slot, actor) || onMe.Any(a => a.Position.InCircle(actor.Position, AddMelee + a.HitboxRadius))))
        {
            Leaving = true;
            hints.WantClearTarget = true;
            return;
        }

        // keep the seat targeted: a targeting preset (Retarget "Always") otherwise flips to her every few frames, and the
        // condition drops ~0.5s after the seat is untargeted (12-05 16:04, Nonu's "priority target tester")
        if (SeatOf(actor) is { } mine)
            hints.PotentialTargets.Add(new(mine, 0, false, "cannon seat") { ShouldBeTargeted = true });

        var reflecting = Reflecting();
        if (BestAddShot(actor, boss, reflecting) is { } add)
            hints.ActionsToExecute.Push(IronKiss, add, ActionQueue.Priority.Medium, targetPos: add.PosRot.XYZ());
        else if (!reflecting)
            hints.ActionsToExecute.Push(IronKiss, boss, ActionQueue.Priority.Medium, targetPos: boss.PosRot.XYZ());
    }

    // Iron Kiss goes on the add whose circle catches the most adds, 15-40y off; the boss counts half when she can be hit, and a
    // circle that would touch her while she reflects is skipped. The aim sticks to its add until another catches at least one
    // more: Sordes running past re-picked the best add every 0.2s (12-05 19:00 +47..+55), restarting the 1s cast over and over.
    private Actor? BestAddShot(Actor shooter, Actor boss, bool reflecting)
    {
        var from = SeatOf(shooter)?.Position ?? shooter.Position;
        var adds = Module.Enemies(OID.Paleoaevis).Concat(Module.Enemies(OID.Sordes)).Where(a => !a.IsDead && a.IsTargetable).ToList();
        Actor? best = null, kept = null;
        float bestScore = 0, keptScore = 0;
        _aim.TryGetValue(shooter.InstanceID, out var aimed);
        foreach (var a in adds)
        {
            if (!a.Position.InCircle(from, MaxShot) || a.Position.InCircle(from, MinShot))
                continue;
            var onBoss = a.Position.InCircle(boss.Position, ShotRadius + boss.HitboxRadius);
            if (onBoss && reflecting)
                continue;
            // two shots kill an add (5022 HP, 2712 a shot); one walking in on us comes first (12-05 20:56: a Paleoaevis on Nonu
            // walked 42y -> 3y in 13s while the aim sat on a parked cluster 33y off; a +3 still lost to it), one on another player next
            var threat = a.TargetID == shooter.InstanceID ? 10 : Players.Any(p => p.InstanceID == a.TargetID) ? 1 : 0;
            var score = adds.Count(o => o.Position.InCircle(a.Position, ShotRadius + o.HitboxRadius)) + threat + (onBoss ? 0.5f : 0) - a.HPRatio * 0.1f;
            if (a.InstanceID == aimed)
            {
                kept = a;
                keptScore = score;
            }
            if (score > bestScore)
            {
                bestScore = score;
                best = a;
            }
        }
        if (kept != null && keptScore > bestScore - 1)
            best = kept;
        if (best != null)
            _aim[shooter.InstanceID] = best.InstanceID;
        else
            _aim.Remove(shooter.InstanceID);
        return best;
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var s in Module.Enemies(OID.Seat))
            Arena.Actor(s, Players.Any(p => SeatOf(p) == s) ? ArenaColor.Object : ArenaColor.Safe, true);
    }
}

class D252CucaFeraStates : StateMachineBuilder
{
    public D252CucaFeraStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HardStomp>()
            .ActivateOnEnter<ElectricVelitation>()
            .ActivateOnEnter<TailChase>()
            .ActivateOnEnter<Whipstream>()
            .ActivateOnEnter<Knights>()
            .ActivateOnEnter<Adds>()
            .ActivateOnEnter<Cannons>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2775, Incomplete = true)]
public class D252CucaFera(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // a seated player can't move, and the AI trying to (zones on the seat) blocks the cannon's 1s casts, so on a cannon the AI
    // ignores zones and stays, unless Cannons is getting it off
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (FindComponent<Cannons>() is { } cannons && cannons.Manning(actor) && !cannons.Leaving)
        {
            hints.ForbiddenZones.Clear();
            hints.GoalZones.Clear();
        }
    }

    private static readonly WPos ArenaCenter = new(0.4f, -248.1f);
    // vnavmesh floor (inflated 0.5y), cut at the south entrance; centre kept on the roll pivot
    private static readonly ArenaBoundsCustom ArenaShape = new(31, new([new RelPolygonWithHoles([new(17.03f, -21.94f), new(19.4f, -22.42f), new(20.92f, -21.81f), new(21.86f, -20.55f), new(21.61f, -17.36f), new(23.35f, -15.88f), new(23.35f, 16.08f), new(21.6f, 17.58f), new(21.6f, 21.37f), new(19.71f, 22.63f), new(17.04f, 22.14f), new(15.58f, 23.85f), new(-16.63f, 23.85f), new(-18.09f, 22.14f), new(-20.79f, 22.63f), new(-22.67f, 21.07f), new(-22.41f, 17.81f), new(-24.4f, 16.08f), new(-24.4f, -15.88f), new(-22.44f, -17.59f), new(-22.93f, -20.29f), new(-21.37f, -22.17f), new(-18.11f, -21.91f), new(-16.38f, -23.9f), new(15.33f, -23.9f)])]));
}
