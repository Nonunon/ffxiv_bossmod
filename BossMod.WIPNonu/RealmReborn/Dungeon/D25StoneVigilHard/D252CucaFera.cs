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
    Seat = 0xBB4, // R0.500, x4, 'Bertha' in each corner, interact to man that cannon
    CucaFera = 0xD25, // R0.500, x20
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
    Whipstream = 2302, // CucaFera->location, no cast, range 8 circle
    Ability2303 = 2303, // Boss->self, no cast, single-target
    CannonballRicochet = 2304, // CucaFera->location, no cast, range 5 circle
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
    InvincibilityRoll = 325, // Boss, while Whipstream rolls
    Vertigo = 506, // Boss, 6s after a roll
    InvincibilityDiamondback = 529, // Boss, 6s after Diamondback
}

class HardStomp(BossModule module) : Components.RaidwideCast(module, AID.HardStomp);

// Players fight from the four cannons. Iron Kiss for damage, Spindly Finger to stun. Shots fired while the boss has either
// Invincibility come back as Cannonball Ricochet on that cannon (every ricochet in the 2026-12-03 shared AST log fell in one).
// Hard Stomp is a raidwide that a Spindly Finger stun cuts short (all 9 casts in Nonu's 12-04 kill). If the four House
// Durendaire Knights die, the stomps get through and wipe (Nonu's 12-04 wipe: knights died at +196..+261, stomp at +258).
class CannonHints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        var boss = Module.PrimaryActor;
        if (boss.CastInfo?.IsSpell(AID.HardStomp) == true)
            hints.Add("Stun Hard Stomp with Spindly Finger!");
        else if (Cannons.Reflecting(boss))
            hints.Add("Hold cannon fire: shots are reflected");
        else if (boss.FindStatus(SID.Vertigo) != null)
            hints.Add("Vertigo: fire away");
        var knights = Module.Enemies(OID.HouseDurendaireKnight).Concat(Module.Enemies(OID.HouseDurendaireKnight1))
            .Concat(Module.Enemies(OID.HouseDurendaireKnight2)).Concat(Module.Enemies(OID.HouseDurendaireKnight3)).Count(k => !k.IsDead);
        hints.Add(knights > 0 ? $"Knights alive: {knights}/4" : "Knights alive: 0/4, Enrage imminent!");
    }
}

// The AI mans the nearest free cannon (interact with its Bertha seat), then fires Iron Kiss at adds (see BestAddShot) or the
// boss, holding off her while she reflects. Using a cannon puts you in the OperatingSiegeMachine condition with the seat
// targeted, and untargeting it gets you out (Nonu). Our own seat comes from that condition (ws.Client.BallistaMode); other
// players are taken as seated while they target a seat from within 3.3y. Hard Stomp comes as often as every 9s and Spindly
// Finger has a 30s recast, so one stunner per cast: the seated player whose last Spindly Finger is oldest, with anyone ready
// joining in 2s into the cast if she isn't stunned yet. The AI gets off the cannon (clear target) for a Whipstream roll toward
// this corner (its line shows ~2.8s before it gets there) and for Paleoaevis on it that no other cannon covers, then sits back
// down on the nearest free seat once the roll has passed and the adds are dead; the stunner stays put through its stomp.
// Falling Sky (2336, no cast) at the pull and later throws everyone out of the seats.
class Cannons(BossModule module) : BossComponent(module)
{
    private const float SeatMax = 3.3f; // seated players sat 2.0-3.2y from their seat on 12-04, 1-2y on 12-05
    private const float SeatOffset = 1.5f; // where a seated player sits, outward from the seat
    private const float SeatInteract = 1.5f; // walk this close before interacting
    private const float AddReach = 15; // adds targeting us this close get fought by hand
    private const float SeatReach = 4; // anyone this close to a seat is taken to be using it
    private const float ShotRadius = 5;
    private const float MinShot = 15; // TODO: real minimum unknown (wiki: too close can't be hit); humans never fired under 14.5y
    private const float MaxShot = 40;
    private const float SpindlyRecast = 30;
    private readonly Dictionary<ulong, DateTime> _lastSpindly = [];
    // the seats and knights sit in the party's ally slots, so only real players count here
    private IEnumerable<Actor> Players => Raid.WithoutSlot(excludeNPCs: true);

    private static readonly ActionID IronKiss = ActionID.MakeSpell(Roleplay.AID.IronKiss);
    private static readonly ActionID SpindlyFinger = ActionID.MakeSpell(Roleplay.AID.SpindlyFinger);

    // set while the AI is getting off its seat, so the module keeps the zones it would otherwise clear for a seated player
    public bool Leaving { get; private set; }

    // modules never see players' own casts, but each shot makes that corner's gun fire 2307/2308; the shooter sits next to it
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (caster.OID != (uint)OID.Bertha || (AID)spell.Action.ID is not (AID.IronKiss or AID.SpindlyFinger))
            return;
        if (Players.Where(p => p.Position.InCircle(caster.Position, SeatReach + 1)).MinBy(p => (p.Position - caster.Position).LengthSq()) is not { } shooter)
            return;
        if ((AID)spell.Action.ID == AID.SpindlyFinger)
            _lastSpindly[shooter.InstanceID] = WorldState.CurrentTime;
    }

    public bool Seated(Actor p)
    {
        if (p == Raid.Player())
            return WorldState.Client.BallistaMode;
        return WorldState.Actors.Find(p.TargetID) is var t && t != null && t.OID == (uint)OID.Seat && p.Position.InCircle(t.Position, SeatMax);
    }

    // Adds fighting us (their target is us): Paleoaevis sit on whoever mans a cannon (autos plus Electric Velitation aimed at
    // them), and the cannon can't hit them that close (under MinShot); only another seated player 15-40y off can. Nonu's 12-05
    // AST run: 4 arrived at +83.6 and lived to the wipe. Those nobody else can shoot get fought by hand, off the cannon. Going by
    // their target rather than distance keeps the AI from flipping between seat and fight as they shuffle around (12-05 panic).
    private List<Actor> AddsOnMe(Actor actor) => [.. Module.Enemies(OID.Paleoaevis).Concat(Module.Enemies(OID.Sordes))
        .Where(a => !a.IsDead && a.IsTargetable && a.TargetID == actor.InstanceID && a.Position.InCircle(actor.Position, AddReach)
            && !Players.Any(p => p != actor && Seated(p) && a.Position.InCircle(p.Position, MaxShot) && !a.Position.InCircle(p.Position, MinShot)))];

    // only a roll is worth getting off for: at L50 it did 1130-2170 to a seated player, Electric Velitation 540-770 (and the
    // Paleoaevis follow whoever sits, aiming it at them), Cannonball Ricochet 660-1170 to every seated player regardless
    private bool InRoll(int slot, Actor actor, WPos pos) => Module.FindComponent<Whipstream>()?.ActiveAOEs(slot, actor).Any(a => a.Check(pos)) == true;

    private bool SeatClear(int slot, Actor actor, Actor seat)
        => !InRoll(slot, actor, seat.Position) && !InRoll(slot, actor, seat.Position + (seat.Position - Arena.Center).Normalized() * SeatOffset);

    // Diamondback's Invincibility lands 0.8s after its cast ends, so a shot fired then is still reflected (+27.7 and +112.6 in Nonu's
    // 12-04 13:57 solo run); hold from the cast start. The roll's Invincibility has no tell (model state 4 the same frame).
    public static bool Reflecting(Actor boss) => boss.CastInfo?.IsSpell(AID.Diamondback) == true
        || boss.FindStatus(SID.InvincibilityDiamondback) != null || boss.FindStatus(SID.InvincibilityRoll) != null;

    private bool SpindlyReady(Actor p) => !_lastSpindly.TryGetValue(p.InstanceID, out var t) || (WorldState.CurrentTime - t).TotalSeconds > SpindlyRecast;

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        Leaving = false;
        var boss = Module.PrimaryActor;
        if (boss.IsDead)
            return;

        // she only takes cannon fire (no job action touched her in Nonu's 12-05 AST run), so the AI shouldn't pick her as a target
        hints.SetPriority(boss, AIHints.Enemy.PriorityPointless);
        var onMe = AddsOnMe(actor);

        if (!Seated(actor))
        {
            // adds on us that no other cannon can shoot: kill them by hand before sitting back down
            if (onMe.Count > 0)
            {
                foreach (var a in onMe)
                    hints.SetPriority(a, 1);
                return;
            }
            var taken = Players.Where(p => p != actor && Seated(p)).Select(p => WorldState.Actors.Find(p.TargetID)).ToList();
            var seat = Module.Enemies(OID.Seat)
                .Where(s => !taken.Contains(s) && !Players.Any(p => p != actor && p.Position.InCircle(s.Position, SeatReach)))
                .MinBy(s => (s.Position - actor.Position).LengthSq());
            // a roll heading for that seat: wait it out nearby rather than run across the room for another (12-05: 27y trips)
            if (seat == null || !SeatClear(slot, actor, seat))
                return;
            hints.InteractWithTarget = seat;
            // the seat only takes the interact from close (Nonu sat 1-2y from it), but core's interact goal scores 101 within 2.09y
            // and 100 within 3.5y, so the AI parked 2y off for 8s on 12-05 until Nonu stepped in; this goal outweighs it
            hints.GoalZones.Add(AIHints.GoalSingleTarget(seat.Position, SeatInteract, 100));
            // the interact only goes through with no cast or animation lock; MaxCastTime holds vbm's own casts, and cancelling
            // covers a rotation plugin's (Wrath Combo kept hard-casting at Cuca Fera)
            hints.MaxCastTime = 0;
            if (actor.Position.InCircle(seat.Position, SeatReach))
                hints.WantCancelCast = true;
            return;
        }

        var target = boss.PosRot.XYZ();
        var reflecting = Reflecting(boss);
        var stunning = false;
        if (boss.CastInfo?.IsSpell(AID.HardStomp) == true && boss.FindStatus(SID.Stun) == null)
        {
            var ready = Players.Where(p => Seated(p) && SpindlyReady(p)).ToList();
            var stunner = ready.MinBy(p => _lastSpindly.GetValueOrDefault(p.InstanceID));
            var late = boss.CastInfo.ElapsedTime > 2;
            if (SpindlyReady(actor) && (stunner == actor || late))
            {
                hints.ActionsToExecute.Push(SpindlyFinger, boss, ActionQueue.Priority.High, targetPos: target);
                stunning = true;
            }
        }

        if (!stunning && (InRoll(slot, actor, actor.Position) || onMe.Count > 0))
        {
            Leaving = true;
            hints.WantClearTarget = true;
            return;
        }
        if (BestAddShot(actor.Position, boss, reflecting) is { } add)
            hints.ActionsToExecute.Push(IronKiss, add, ActionQueue.Priority.Medium, targetPos: add.PosRot.XYZ());
        else if (!reflecting)
            hints.ActionsToExecute.Push(IronKiss, boss, ActionQueue.Priority.Medium, targetPos: target);
    }

    // Adds come in waves (8 Sordes ~+44, then 4 Paleoaevis and 8 Sordes ~+82, more Paleoaevis later): Sordes go for the knights,
    // Paleoaevis for the seated players. Iron Kiss (2712 in 5y; a Sordes has 5022) goes on the add whose circle catches the most
    // adds, the boss counting half when she isn't reflecting (a circle on her while she is would bounce back). Only adds between
    // MinShot and MaxShot from the shooter count; with none, the shot goes on the boss.
    private Actor? BestAddShot(WPos from, Actor boss, bool reflecting)
    {
        var adds = Module.Enemies(OID.Sordes).Concat(Module.Enemies(OID.Paleoaevis)).Where(a => !a.IsDead && a.IsTargetable).ToList();
        Actor? best = null;
        var bestScore = 0f;
        foreach (var a in adds)
        {
            if (!a.Position.InCircle(from, MaxShot) || a.Position.InCircle(from, MinShot))
                continue;
            var onBoss = a.Position.InCircle(boss.Position, ShotRadius + boss.HitboxRadius);
            if (onBoss && reflecting)
                continue;
            var score = adds.Count(o => o.Position.InCircle(a.Position, ShotRadius + o.HitboxRadius)) + (onBoss ? 0.5f : 0) - a.HPRatio * 0.1f;
            if (score > bestScore)
            {
                bestScore = score;
                best = a;
            }
        }
        return best;
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var s in Module.Enemies(OID.Seat))
            Arena.Actor(s, Players.Any(p => Seated(p) && p.TargetID == s.InstanceID) ? ArenaColor.Object : ArenaColor.Safe, true);
    }
}
// aimed at whoever the Paleoaevis are on, 4 of them chaining it 0.5-1.5s apart (540-770 each at L50): drawn, but not dodged,
// since chasing every circle had the AI dancing instead of killing them or shooting (Nonu, 12-05)
class ElectricVelitation : Components.StandardAOEs
{
    public ElectricVelitation(BossModule module) : base(module, AID.ElectricVelitation, 5) => Risky = false;
}
class TailChase(BossModule module) : Components.StandardAOEs(module, AID.TailChase, 4);

// Spins out from the middle toward one corner cannon and back: an 8y circle about every 1.4s, out to ~16.8y along the
// diagonal, then the boss ends it with 2303. The first steps sit on the middle; the first one off it gives the line.
class Whipstream(BossModule module) : Components.GenericAOEs(module, AID.Whipstream)
{
    private static readonly AOEShapeRect Path = new(25, 8, 8);
    private AOEInstance? _aoe;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => Utils.ZeroOrOne(_aoe);

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Whipstream)
        {
            var dir = spell.TargetXZ - Arena.Center;
            if (_aoe is { } aoe)
                _aoe = aoe with { Activation = WorldState.FutureTime(1.4f) };
            else if (dir.LengthSq() > 0.25f)
                _aoe = new(Path, Arena.Center, Angle.FromDirection(dir), WorldState.FutureTime(1.4f));
        }
        else if ((AID)spell.Action.ID == AID.Ability2303)
        {
            _aoe = null;
        }
    }

    public override void Update()
    {
        if (_aoe is { } aoe && WorldState.CurrentTime > aoe.Activation.AddSeconds(3))
            _aoe = null;
    }
}

class PaleoaevisAdds(BossModule module) : Components.Adds(module, (uint)OID.Paleoaevis);
class SordesAdds(BossModule module) : Components.Adds(module, (uint)OID.Sordes);

class D252CucaFeraStates : StateMachineBuilder
{
    public D252CucaFeraStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<PaleoaevisAdds>()
            .ActivateOnEnter<SordesAdds>()
            .ActivateOnEnter<HardStomp>()
            .ActivateOnEnter<ElectricVelitation>()
            .ActivateOnEnter<TailChase>()
            .ActivateOnEnter<Whipstream>()
            .ActivateOnEnter<CannonHints>()
            .ActivateOnEnter<Cannons>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2775, Incomplete = true)]
public class D252CucaFera(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // a seated player can't move, but the AI trying to (Electric Velitation circles on the seat) blocks the 1s cannon casts: the
    // dead spells in Nonu's 13:57 run each ended right after the circle landed. Seated, the AI ignores zones and stays, unless
    // Cannons is getting it off the seat to dodge.
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (FindComponent<Cannons>() is { } cannons && cannons.Seated(actor) && !cannons.Leaving)
        {
            hints.ForbiddenZones.Clear();
            hints.GoalZones.Clear();
        }
    }

    private static readonly WPos ArenaCenter = new(0.4f, -248.1f);
    // vnavmesh floor (inflated 0.5y), cut at the south entrance; centre kept on the roll pivot
    private static readonly ArenaBoundsCustom ArenaShape = new(31, new([new RelPolygonWithHoles([new(17.03f, -21.94f), new(19.4f, -22.42f), new(20.92f, -21.81f), new(21.86f, -20.55f), new(21.61f, -17.36f), new(23.35f, -15.88f), new(23.35f, 16.08f), new(21.6f, 17.58f), new(21.6f, 21.37f), new(19.71f, 22.63f), new(17.04f, 22.14f), new(15.58f, 23.85f), new(-16.63f, 23.85f), new(-18.09f, 22.14f), new(-20.79f, 22.63f), new(-22.67f, 21.07f), new(-22.41f, 17.81f), new(-24.4f, 16.08f), new(-24.4f, -15.88f), new(-22.44f, -17.59f), new(-22.93f, -20.29f), new(-21.37f, -22.17f), new(-18.11f, -21.91f), new(-16.38f, -23.9f), new(15.33f, -23.9f)])]));
}
