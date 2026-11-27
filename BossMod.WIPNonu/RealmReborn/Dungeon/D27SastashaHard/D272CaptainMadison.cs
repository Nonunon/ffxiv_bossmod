namespace BossMod.RealmReborn.Dungeon.D27SastashaHard.D272CaptainMadison;

public enum OID : uint
{
    Boss = 0xCBB,
    CaptainsGuard = 0xCBC,
    CaptainsBoy = 0xCBD,
    CaptainsLeech = 0xCBE,
    CaptainsSlave = 0xCBF,
}

public enum AID : uint
{
    AutoAttack = 870, // CaptainsBoy/Boss/CaptainsGuard->player, no cast, single-target
    Thunder = 968, // CaptainsLeech->player, 1.0s cast, single-target
    Water = 971, // CaptainsLeech->player, 1.0s cast, single-target
    Bloodstain = 1099, // CaptainsGuard->self, 2.5s cast, range 5 circle
    Rive = 1299, // CaptainsBoy->self, 2.5s cast, range 30+R width 2 rect
    Hornswaggle = 3062, // Boss->self, no cast, range 5+R cone
    Tackle = 3068, // CaptainsSlave->player, no cast, single-target
}

class Bloodstain(BossModule module) : Components.StandardAOEs(module, AID.Bloodstain, 5); // BMR draws 7.5
class Rive(BossModule module) : Components.StandardAOEs(module, AID.Rive, new AOEShapeRect(30.5f, 1)); // TODO: plus the boy's hitbox
class Crew(BossModule module) : Components.AddsMulti(module, [(uint)OID.CaptainsGuard, (uint)OID.CaptainsBoy, (uint)OID.CaptainsLeech]);

class D272CaptainMadisonStates : StateMachineBuilder
{
    public D272CaptainMadisonStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Bloodstain>()
            .ActivateOnEnter<Rive>()
            .ActivateOnEnter<Crew>();
    }
}

// ported from BossModReborn (Zaventh), not in any of our logs yet
[ModuleInfo(Contributors = "Zaventh, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 28, NameID = 3015, Incomplete = true)]
public class D272CaptainMadison(ModuleInit init) : BossModule(init, new(-103, 136), new ArenaBoundsRect(18, 20));
