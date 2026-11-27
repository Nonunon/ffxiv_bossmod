namespace BossMod.RealmReborn.Dungeon.D21HalataliHard.D213Narasimha;

public enum OID : uint
{
    Boss = 0xACC, // R3.000, x1
    MumuepoTheBeholden = 0xAA4, // R0.500, x1
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    Fire = 966, // MumuepoTheBeholden->player, 1.0s cast, single-target, his ordinary spell
    Standstill = 2127, // MumuepoTheBeholden->self, 4.0s cast, gaze: roots whoever looks (status 434, tethered) before Thal's Fury
    ThalsFury = 2128, // MumuepoTheBeholden->location, 12.0s cast, range 18 circle
    Fireball = 2130, // Boss->location, 2.5s cast, range 6 circle
    HeatBreath = 2131, // Boss->self, 2.0s cast, range 60+R 90-degree cone
    TailSmash = 2132, // Boss->self, 2.4s cast, range 12+R 90-degree cone
    DeadlyHold = 2133, // Boss->player, no cast, single-target
    WildCharge = 2134, // Boss->player, no cast, single-target
}

public enum TetherID : uint
{
    Tether1 = 1, // player->1B2
}

class Standstill(BossModule module) : Components.CastGaze(module, AID.Standstill);
class ThalsFury(BossModule module) : Components.StandardAOEs(module, AID.ThalsFury, 18);
class Fireball(BossModule module) : Components.StandardAOEs(module, AID.Fireball, 6);
class HeatBreath(BossModule module) : Components.StandardAOEs(module, AID.HeatBreath, new AOEShapeCone(63, 45.Degrees()));
class TailSmash(BossModule module) : Components.StandardAOEs(module, AID.TailSmash, new AOEShapeCone(15, 45.Degrees()));

class D213NarasimhaStates : StateMachineBuilder
{
    public D213NarasimhaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Standstill>()
            .ActivateOnEnter<ThalsFury>()
            .ActivateOnEnter<Fireball>()
            .ActivateOnEnter<HeatBreath>()
            .ActivateOnEnter<TailSmash>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 21, NameID = 2603, Incomplete = true)]
// round platform: the vnavmesh wall trace is a near-perfect 20y circle (22 points, median 0.06y off), widened to 21y because
// players stood up to 20.8y out. Mumuepo the Beholden is fought alongside and dies first; the room unseals with Narasimha.
public class D213Narasimha(ModuleInit init) : BossModule(init, new(-258, 18.2f), new ArenaBoundsCircle(21))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.MumuepoTheBeholden), ArenaColor.Enemy);
    }
}
