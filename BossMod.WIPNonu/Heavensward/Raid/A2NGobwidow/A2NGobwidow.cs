namespace BossMod.Heavensward.Raid.A2NGobwidow;

public enum OID : uint
{
    Boss = 0xF17, // R9.600, x4
    GordianHardhelm = 0xF10, // R1.400, x3
    GordianHardmind = 0xF11, // R1.400, x2
    GordianSoldier = 0xF13, // R0.700, x18
    BoomtypeMagitekGobwalkerGVII = 0xF15, // R2.240, x3
    JagdDoll = 0xF16, // R2.000, x5
    KingGobtankGIV = 0xF18, // R4.000, x1
    Bomb = 0xF19, // R0.800, x6
    Actor1E9837 = 0x1E9837, // R2.000, x8, EventObj type
    SteamSpoutingContraption = 0x1E99B3, // R2.000, x2, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // GordianHardhelm/GordianHardmind/GordianSoldier->player, no cast, single-target
    AutoAttack1 = 871, // JagdDoll->player, no cast, single-target
    GoblinRush = 4047, // GordianSoldier->player, no cast, single-target
    AutoAttack2 = 4049, // BoomtypeMagitekGobwalkerGVII->player, no cast, single-target
    AutoAttack3 = 4055, // Boss->player, no cast, single-target
    CarpetBomb = 4058, // KingGobtankGIV->self, no cast, single-target
    Explosion = 4060, // Bomb->self, no cast, range 24 circle
    BodyhurtBreakblock = 4902, // GordianHardhelm->self, no cast, range 20 ???
    BrainhurtBreakblock = 4903, // GordianHardmind->self, no cast, range 20 ???
    Gobbieboom = 4905, // GordianSoldier->self, no cast, range 30+R circle
    Heavydoom = 4907, // BoomtypeMagitekGobwalkerGVII->player, 2.0s cast, single-target
    Meltyspume = 4908, // BoomtypeMagitekGobwalkerGVII->player, no cast, single-target
    Kaltstrahl = 4909, // JagdDoll->self, no cast, range 6+R ?-degree cone
    Blitzstrahl = 4911, // JagdDoll->location, 3.0s cast, range 4 circle
    Bangyzoom = 4912, // Boss->self, 2.0s cast, range 20 ???
    Brainshaker = 5071, // GordianHardhelm/GordianHardmind->player, no cast, single-target
}

class Heavydoom(BossModule module) : Components.SingleTargetCast(module, AID.Heavydoom);
class Blitzstrahl(BossModule module) : Components.StandardAOEs(module, AID.Blitzstrahl, 4);

class GordianHardhelmAdds(BossModule module) : Components.Adds(module, (uint)OID.GordianHardhelm);
class GordianHardmindAdds(BossModule module) : Components.Adds(module, (uint)OID.GordianHardmind);
class GordianSoldierAdds(BossModule module) : Components.Adds(module, (uint)OID.GordianSoldier);
class BoomtypeMagitekGobwalkerGVIIAdds(BossModule module) : Components.Adds(module, (uint)OID.BoomtypeMagitekGobwalkerGVII);
class JagdDollAdds(BossModule module) : Components.Adds(module, (uint)OID.JagdDoll);
class BombAdds(BossModule module) : Components.Adds(module, (uint)OID.Bomb);

class A2NGobwidowStates : StateMachineBuilder
{
    public A2NGobwidowStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<GordianHardhelmAdds>()
            .ActivateOnEnter<GordianHardmindAdds>()
            .ActivateOnEnter<GordianSoldierAdds>()
            .ActivateOnEnter<BoomtypeMagitekGobwalkerGVIIAdds>()
            .ActivateOnEnter<JagdDollAdds>()
            .ActivateOnEnter<BombAdds>()
            .ActivateOnEnter<Heavydoom>()
            .ActivateOnEnter<Blitzstrahl>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 113, NameID = 3760, Incomplete = true)]
public class A2NGobwidow(ModuleInit init) : BossModule(init, new(-2.7f, -78.5f), new ArenaBoundsCircle(27)); // TODO: arena from where players stood, not traced
