namespace BossMod.RealmReborn.Dungeon.D20LostCityOfAmdapor.D203Diabolos;

public enum OID : uint
{
    Boss = 0xA7C, // R1.500, x1
    GravityOrb = 0xA8B, // R1.500, left by Graviball, stays and pulses
    DiabolicGate = 0xB84, // R0.500, x2, untargetable
    DiabolicalGateA = 0x1E9470, // R0.500, EventObj type, the eight doors on a 22y ring round the centre
    DiabolicalGateB = 0x1E9471,
    DiabolicalGateC = 0x1E9472,
    DiabolicalGateD = 0x1E9473,
    DiabolicalGateE = 0x1E913E,
    DiabolicalGateF = 0x1E913F,
    DiabolicalGateG = 0x1E9140,
    DiabolicalGateH = 0x1E9141,
}

public enum AID : uint
{
    AutoAttack = 1882, // Boss->players, no cast, range 9+R cone, frontal at his target
    Camisado = 1883, // Boss->player, no cast, single-target, tankbuster with no tell
    Nightmare = 1884, // Boss->self, 3.7s cast, range 50 circle, sleep
    Graviball = 1890, // Boss->player, 1.7s cast, single-target, fires a Gravity Orb at the icon target
    CriticalGravity = 1891, // GravityOrb->self, no cast, range 8+R circle, every ~15s
    Noctoshield = 1892, // Boss->self, no cast, single-target
    RuinousOmen = 1893, // Boss->self, 14.7s cast, range 50, three stacks of Diabolic Curse unless Voidbound by the doors
    UltimateTerror = 1894, // Boss->self, 3.7s cast, donut
    NightTerror = 1895, // Boss->location, 2.7s cast, range 8 circle
}

public enum SID : uint
{
    DiabolicCurse = 424, // damage taken up, stacks
    Sleep = 423,
}

public enum IconID : uint
{
    Graviball = 1, // player, ~5s before the cast
}

class Nightmare(BossModule module) : Components.RaidwideCast(module, AID.Nightmare, "Raidwide + sleep");
class NightTerror(BossModule module) : Components.StandardAOEs(module, AID.NightTerror, 8);
// hits 8.8-10.8y out, misses at 0.7-6.4y (and 17.8y and 20.4y) in the 2026-11-28 run: get in close; outer edge unmeasured
class UltimateTerror(BossModule module) : Components.StandardAOEs(module, AID.UltimateTerror, new AOEShapeDonut(7, 20));
class Frontal(BossModule module) : Components.Cleave(module, AID.AutoAttack, new AOEShapeCone(10.5f, 45.Degrees())); // width a guess

// the orb lands near its target and pulses Critical Gravity (9.5y) every ~15s for the rest of the fight
class GravityOrb(BossModule module) : Components.Voidzone(module, 9.5f, (uint)OID.GravityOrb);
class Graviball(BossModule module) : Components.GenericBaitAway(module, centerAtTarget: true)
{
    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Graviball)
            CurrentBaits.Add(new(Module.PrimaryActor, actor, new AOEShapeCircle(9.5f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Graviball)
            CurrentBaits.Clear();
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (CurrentBaits.Any(b => b.Target == actor))
            hints.Add("Graviball: take the orb away from the party and the doors");
        else
            base.AddHints(slot, actor, hints);
    }
}

// Ruinous Omen is beaten by going through a pair of matching doors during the cast (Voidbound while in transit). Only some
// doors can be opened: at the start of the 2026-11-28 run two went targetable, at (-15.7,-15.7) and (22.2,0). Nobody used them
// in that run, so the doors are only drawn and called out, the AI doesn't open them yet.
// TODO: which doors pair up, how they're opened, and whether the AI should use them
class RuinousOmen(BossModule module) : Components.RaidwideCast(module, AID.RuinousOmen, "Ruinous Omen: go through a matching door pair!")
{
    private static readonly OID[] _gates = [OID.DiabolicalGateA, OID.DiabolicalGateB, OID.DiabolicalGateC, OID.DiabolicalGateD, OID.DiabolicalGateE, OID.DiabolicalGateF, OID.DiabolicalGateG, OID.DiabolicalGateH];

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var g in _gates.SelectMany(o => Module.Enemies(o)).Where(g => g.IsTargetable))
            Arena.AddCircle(g.Position, 1.5f, Casters.Count > 0 ? ArenaColor.Safe : ArenaColor.Object);
    }
}

class D203DiabolosStates : StateMachineBuilder
{
    public D203DiabolosStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Nightmare>()
            .ActivateOnEnter<NightTerror>()
            .ActivateOnEnter<UltimateTerror>()
            .ActivateOnEnter<Frontal>()
            .ActivateOnEnter<GravityOrb>()
            .ActivateOnEnter<Graviball>()
            .ActivateOnEnter<RuinousOmen>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 22, NameID = 2564, Incomplete = true)]
public class D203Diabolos(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the round room (doors on a 22.1y ring round (0,0)) with its southeast corridor closed
    private static readonly WPos ArenaCenter = new(0, 0);
    private static readonly ArenaBoundsCustom ArenaShape = new(25, new([new RelPolygonWithHoles([new(7.41f, -22.73f), new(11.5f, -20.94f), new(15.83f, -17.88f), new(19.15f, -14.3f), new(21.71f, -9.96f), new(23.5f, -4.34f), new(23.75f, 0f), new(23.5f, 4.34f), new(21.71f, 9.97f), new(17.89f, 15.82f), new(14.29f, 19.17f), new(12.5f, 20.06f), new(7.44f, 22.79f), new(0.02f, 23.75f), new(-4.34f, 23.5f), new(-9.96f, 21.71f), new(-14.3f, 19.15f), new(-17.88f, 15.83f), new(-20.94f, 11.5f), new(-22.73f, 7.41f), new(-23.75f, 2.8f), new(-23.75f, -2.8f), new(-22.73f, -7.41f), new(-20.94f, -11.5f), new(-17.88f, -15.83f), new(-14.3f, -19.15f), new(-9.96f, -21.71f), new(-4.34f, -23.5f), new(2.8f, -23.75f)])]));
}
