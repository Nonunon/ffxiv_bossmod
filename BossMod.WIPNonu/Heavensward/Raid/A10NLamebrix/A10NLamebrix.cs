namespace BossMod.Heavensward.Raid.A10NLamebrix;

public enum OID : uint
{
    Boss = 0x1802, // R1.750, x1
    Helper = 0x1807, // R0.500, x19 (spawn during fight), mixed types
    Floor = 0x1EA1A1, // R0.500-2.000, x12, EventObj type: the three buttons, their traps and the saws, told apart by layout id
    Actor1e8536 = 0x1E8536, // R2.000, x1, EventObj type
    Ingress = 0x1EA1AF, // R0.500, x1, EventObj type
    ExhaustVent = 0x1EA1AE, // R2.000, x1, EventObj type
    Actor1e8f2f = 0x1E8F2F, // R0.500, x1, EventObj type
    Actor1e8fb8 = 0x1E8FB8, // R2.000, x1, EventObj type
    Exit = 0x1E9CDB, // R0.500, x1, EventObj type
    BlizzardArrow = 0x1804, // R3.800, x2
    Gobpress = 0x1803, // R9.000, x0 (spawn during fight)
    Actor1ea209 = 0x1EA209 // R0.500, x0 (spawn during fight), EventObj type
}

public enum AID : uint
{
    BombToss = 6862, // Boss->players, no cast, range 6 circle (stack, measured from our logs)
    AutoAttack = 870, // Boss->player, no cast, single-target
    GoblinRush = 6679, // Boss->players, no cast, single-target
    GobswayRumblerocks = 6864, // Boss->self, no cast, range 50 circle
    IlluminatiHandCannon = 6866, // Boss->self, 3.0s cast, range 50+R width 6 rect
    TrapFrostbite = 6833, // Boss->location, 2.8s cast, jumps on the north button
    Jump = 6818, // Boss->location, no cast, ???
    Frostbite = 6855, // BlizzardArrow->self, no cast, range 50+R width 4 rect
    TrapImpact = 6832, // Boss->location, 2.8s cast, jumps on the middle button
    Impact = 6854, // Helper->location, no cast, range 4 circle
    CriticalWrathVisual = 6812, // Boss->self, no cast, single-target
    CriticalWrath = 6861, // Helper->players, no cast, range 4 circle
    SteamRollerVisual = 6857, // Gobpress->self, 14.0s cast, single-target
    SteamRollerCrush = 6836, // Helper->self, 14.7s cast, range 15+R width 20 rect
    SteamRollerPush = 6858, // Helper->self, no cast, range 23+R width 20 rect
    GobrushRushgob = 6863, // Boss->players, 5.0s cast, single-target
    Weaponskill1 = 6841, // Helper->self, no cast, single-target
    SingleCharge = 6807, // Boss->self, 4.3s cast, single-target
    GobspinWhooshdrops = 6860, // Boss->self, no cast, range 8 circle
    Weaponskill2 = 6840, // Helper->self, no cast, single-target
    GobswipeConklops = 6859, // Boss->self, no cast, range 50 circle
    Laceration = 6856, // Helper->self, no cast, range 10+R width 4 rect
    GobslashSlicetops = 6865,
    GobslashSlicetopsHit = 7629,
}

public enum SID : uint
{
    Frostbite = 268, // BlizzardArrow->player, extra=0x0
    VulnerabilityUp = 202, // Helper/Boss->player, extra=0x1/0x2/0x3
    Stun = 149, // none->player, extra=0x0
    Paralysis = 216, // none->player, extra=0x0
    Electrocution = 288, // none->player, extra=0x0
}

public enum IconID : uint
{
    BombToss = 62, // player
    CriticalWrath = 25, // player->self
    Prey = 23,
}
public enum TetherID : uint
{
    GobslashSlicetops = 57,
}

class IlluminatiHandCannon(BossModule module) : Components.StandardAOEs(module, AID.IlluminatiHandCannon, new AOEShapeRect(51.8f, 3f));

// 14.7s cast, and the press has to be killed in the meantime: the zone is drawn all along, but leaving can wait until the end
class SteamRoller(BossModule module) : Components.StandardAOEs(module, AID.SteamRollerCrush, new AOEShapeRect(15.5f, 10f))
{
    private const float LeaveBefore = 3f; // at most 7.5y to walk

    public override void Update()
    {
        Risky = Casters.Any(c => Module.CastFinishAt(c.CastInfo) < WorldState.FutureTime(LeaveBefore));
    }
}

class GobrushRushgob(BossModule module) : Components.SingleTargetCast(module, AID.GobrushRushgob);
class CriticalWrath(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.CriticalWrath, AID.CriticalWrath, 4f, 5f);
class Gobpress(BossModule module) : Components.Adds(module, (uint)OID.Gobpress, 1);

// TODO: GobslashSlicetops (BMR BaitAwayTethers) not ported

class SingleCharge(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _out = new(8f);
    private static readonly AOEShapeDonut _in = new(5f, 50f);
    private AOEInstance[] _aoe = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void OnActorNpcYell(Actor actor, ushort id)
    {
        AOEShape? shape = id switch
        {
            4224 => _out,
            4225 => _in,
            _ => null
        };
        if (shape != null)
            _aoe = [new(shape, actor.Position, default, WorldState.FutureTime(5.2f))];
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.GobswipeConklops or (uint)AID.GobspinWhooshdrops)
            _aoe = [];
    }
}

// East and west edges: stun, paralysis and electrocution from 8y off the middle on (nine stuns in six logs, all at 8.0-8.3), always on.
// The floor goes on to 9.5y, so it is possible to walk in, and the saws knock people 10y sideways right into it.
class ElectricFloor(BossModule module) : Components.GenericAOEs(module, default, "Get off the electric floor!")
{
    private static readonly AOEShapeRect _shape = new(20, 1, 20);
    private static readonly AOEShapeRect _shapeAI = new(20, 1.25f, 20); // a bit of room, the edge itself already stuns

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        yield return new(_shape, new(-9, 0));
        yield return new(_shape, new(9, 0));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        hints.AddForbiddenZone(_shapeAI, new(-9, 0));
        hints.AddForbiddenZone(_shapeAI, new(9, 0));
    }
}

enum Trap { Arrows, Weights, Spikes }

// The three buttons. Whoever steps on one while it is up sets off its trap, boss and players alike. It comes back up 6s after a press and
// takes a step again 2s later; all three are off during the Gobpress phase.
class Buttons(BossModule module) : Components.GenericAOEs(module, default, "Get off the button!")
{
    private const float Rearm = 2f;
    private static readonly AOEShapeCircle _shape = new(1); // event ranges in the layout
    private static readonly AOEShapeCircle _shapeAI = new(1.5f);
    private readonly DateTime[] _live = new DateTime[3]; // default = down or off

    public static WPos Position(Trap trap) => new(0, trap switch
    {
        Trap.Arrows => -12,
        Trap.Weights => 0,
        _ => 12
    });

    public static Trap? Find(Actor actor) => actor.OID != (uint)OID.Floor ? null : actor.LayoutID switch
    {
        0x62FCED => Trap.Arrows,
        0x62FCEC => Trap.Weights,
        0x62FCEB => Trap.Spikes,
        _ => null
    };

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        for (var i = 0; i < _live.Length; ++i)
            if (_live[i] != default)
                yield return new(_shape, Position((Trap)i), default, _live[i]);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var b in ActiveAOEs(slot, actor))
            hints.AddForbiddenZone(_shapeAI, b.Origin, default, b.Activation);
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (Find(actor) is { } trap)
            _live[(int)trap] = (state & 0xFFFF) == 0x0008 ? WorldState.FutureTime(Rearm) : default; // 0x0020 = pressed, 0x0002 = off
    }
}

// Every trap goes off 4.1s after its button is pressed. The boss announces his own jumps with a cast, players don't.
class Traps(BossModule module) : Components.GenericAOEs(module)
{
    private const float Delay = 4.1f;
    private static readonly AOEShapeRect _arrow = new(53.8f, 2f);
    private static readonly AOEShapeCircle _impact = new(4f);
    private readonly DateTime[] _activation = new DateTime[3];

    private bool Active(Trap trap) => _activation[(int)trap].AddSeconds(1) > WorldState.CurrentTime;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (Active(Trap.Arrows))
        {
            yield return new(_arrow, new(6f, 25f), 180f.Degrees(), _activation[(int)Trap.Arrows]);
            yield return new(_arrow, new(-6f, -25f), default, _activation[(int)Trap.Arrows]);
        }
        if (Active(Trap.Weights))
        {
            for (var i = -1; i <= 1; ++i)
                yield return new(_impact, new(0f, 12f * i), default, _activation[(int)Trap.Weights]);
        }
    }

    // the spikes come up through the whole floor, so there is nowhere to send anyone; no log has them yet
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Active(Trap.Spikes))
            hints.Add("Floor spikes soon!");
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        Trap? trap = (AID)spell.Action.ID switch
        {
            AID.TrapFrostbite => Trap.Arrows,
            AID.TrapImpact => Trap.Weights,
            _ => null
        };
        if (trap is { } t)
            _activation[(int)t] = Module.CastFinishAt(spell, 1f + Delay); // he lands on it 1s after the cast
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (Buttons.Find(actor) is { } trap && (state & 0xFFFF) == 0x0020)
            _activation[(int)trap] = WorldState.FutureTime(Delay);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.Frostbite:
                _activation[(int)Trap.Arrows] = default;
                break;
            case AID.Impact:
                _activation[(int)Trap.Weights] = default;
                break;
        }
    }
}

// Three rows of saws, one over each button, from both sides at once. They show up 6.1s before the first of three cuts, 3s apart, and each
// cut throws whoever it hits 10y sideways, onto the electric floor. The gaps between the rows are safe all along.
class Laceration(BossModule module) : Components.GenericAOEs(module, AID.Laceration)
{
    private static readonly AOEShapeRect _shape = new(10f, 2f, 10f);
    private static readonly AOEShapeRect _shapeAI = new(10f, 2.5f, 10f); // a graze is enough to end up on the electric floor
    private DateTime _next;
    private int _cuts;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_next == default)
            yield break;
        for (var i = -1; i <= 1; ++i)
            yield return new(_shape, new(0f, 12f * i), 90f.Degrees(), _next);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var c in ActiveAOEs(slot, actor))
            hints.AddForbiddenZone(_shapeAI, c.Origin, c.Rotation, c.Activation);
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID != (uint)OID.Floor || actor.LayoutID != 0x62FCF3) // middle row, all three move together
            return;
        switch (state)
        {
            case 0x00040008: // out
                _next = WorldState.FutureTime(6.1f);
                _cuts = 0;
                break;
            case 0x00040020: // cut
                _next = ++_cuts < 3 ? WorldState.FutureTime(3f) : default;
                break;
            case 0x00010002: // gone
                _next = default;
                break;
        }
    }
}

class BombTossStack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.BombToss, AID.BombToss, 6, 5.2f);

class A10NLamebrixStates : StateMachineBuilder
{
    public A10NLamebrixStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BombTossStack>()
            .ActivateOnEnter<IlluminatiHandCannon>()
            .ActivateOnEnter<SteamRoller>()
            .ActivateOnEnter<GobrushRushgob>()
            .ActivateOnEnter<CriticalWrath>()
            .ActivateOnEnter<Gobpress>()
            .ActivateOnEnter<SingleCharge>()
            .ActivateOnEnter<ElectricFloor>()
            .ActivateOnEnter<Buttons>()
            .ActivateOnEnter<Traps>()
            .ActivateOnEnter<Laceration>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 187, NameID = 5180, Incomplete = true)]
public class A10NLamebrix(ModuleInit init) : BossModule(init, default, new ArenaBoundsRect(9.5f, 19.5f));
