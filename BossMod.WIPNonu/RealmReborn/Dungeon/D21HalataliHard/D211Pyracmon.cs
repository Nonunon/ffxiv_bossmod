namespace BossMod.RealmReborn.Dungeon.D21HalataliHard.D211Pyracmon;

public enum OID : uint
{
    Boss = 0xAC5, // R4.000, x1
    Helper = 0x1B2, // R0.500, x31, Helper type
    MammetAdmirer022A = 0xAC8, // R0.150, x1
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    Microwall = 2074, // MammetAdmirer022A->self, 6.5s cast, range 6 circle
    ThousandTonzeSwing = 2075, // Boss->self, 16.0s cast, range 20+R circle
    PredatorialInstinct = 2076, // Boss->self, no cast, range 50+R circle
    PiercingGlower = 2077, // Boss->self, 2.3s cast, range 17+R width 7 rect
    HundredTonzeSwing = 2080, // Boss->self, 4.0s cast, range 8+R circle
    EyeOfTheBeholder = 2081, // Boss->self, 1.0s cast, range 8-15+R 270-degree donut segment
    IronBall = 2141, // Helper->self, 0.7s cast, range 2+R circle (training skulls in the corridors, not in this room)
}

public enum TetherID : uint
{
    Tether1 = 1, // Helper->MammetAdmirer022A
}

// 1000 Tonze Swing (15.7s cast, 24y: more than the whole room) is survived inside a Mammet Admirer's Microwall. The mammet's
// 6y cast ends 1.8s before the swing and shields everyone inside it (status 169); in the 2026-11-27 run three of four made it.
class Microwall(BossModule module) : Components.GenericAOEs(module, AID.Microwall, invertedText: "Get into the Microwall!")
{
    private static readonly AOEShapeCircle _shape = new(6);
    private Actor? _mammet;
    private DateTime _at;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_mammet != null)
            yield return new(_shape, _mammet.Position, default, _at, Inverted: true);
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            (_mammet, _at) = (caster, Module.CastFinishAt(spell));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction && caster == _mammet)
            _mammet = null;
    }
}

class ThousandTonzeSwing(BossModule module) : Components.RaidwideCast(module, AID.ThousandTonzeSwing, "Raidwide: stand in the Microwall");
class PiercingGlower(BossModule module) : Components.StandardAOEs(module, AID.PiercingGlower, new AOEShapeRect(21, 3.5f));
class HundredTonzeSwing(BossModule module) : Components.StandardAOEs(module, AID.HundredTonzeSwing, 12);
// hits measured in the 2026-11-27 run: 8.6-16.3y out at 54-98 degrees off the boss's facing, nobody inside 8y (same shape as the
// reworked Aurum Vale Coincounter's Eye of the Beholder)
class EyeOfTheBeholder(BossModule module) : Components.StandardAOEs(module, AID.EyeOfTheBeholder, new AOEShapeDonutSector(8, 19, 135.Degrees()));

class D211PyracmonStates : StateMachineBuilder
{
    public D211PyracmonStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Microwall>()
            .ActivateOnEnter<ThousandTonzeSwing>()
            .ActivateOnEnter<PiercingGlower>()
            .ActivateOnEnter<HundredTonzeSwing>()
            .ActivateOnEnter<EyeOfTheBeholder>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 21, NameID = 2597, Incomplete = true)]
// round room: circle fitted to the vnavmesh wall trace (33 wall points, median 0.17y off); ledges and a ring path lie outside it
public class D211Pyracmon(ModuleInit init) : BossModule(init, new(-68.8f, -103.5f), new ArenaBoundsCircle(21.4f));
