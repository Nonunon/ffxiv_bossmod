namespace BossMod.Stormblood.Dungeon.D10HellsLid.D101OtakeMaru;

public enum OID : uint
{
    Boss = 0x20BC, // R5.600, x1
    Helper = 0x18D6, // R0.500, x62, Helper type
    Kamaitachi = 0x20C2, // R0.800, x3
    HellishNakedYumemi = 0x2101, // R1.800, x6
    Actor1EA1A1 = 0x1EA1A1, // R2.000, x49, EventObj type
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    HundredTonzeSwing = 10174, // Boss->self, 4.0s cast, range 8+R circle
    TenTonzeSlash = 10175, // Boss->self, 3.0s cast, range 40+R 60-degree cone
    Disrobe = 10177, // Boss->self, no cast, single-target
    Disrobe1 = 10178, // Helper->location, 3.0s cast, range 4 circle
    StoneCudgel = 10179, // Boss->self, no cast, range 6+R circle
    EruptiveLeap = 10180, // Boss->location, no cast, ???
    VolcanicDebris = 10181, // Helper->location, 3.0s cast, range 6 circle
}

public enum IconID : uint
{
    Icon1 = 1, // player
}

class HundredTonzeSwing(BossModule module) : Components.StandardAOEs(module, AID.HundredTonzeSwing, 13.6f);
class TenTonzeSlash(BossModule module) : Components.StandardAOEs(module, AID.TenTonzeSlash, new AOEShapeCone(45.6f, 30.Degrees()));
class Disrobe1(BossModule module) : Components.StandardAOEs(module, AID.Disrobe1, 4);
class VolcanicDebris(BossModule module) : Components.StandardAOEs(module, AID.VolcanicDebris, 6);

// TODO: Icon1 (1 marks) not followed by a known action on the marked player

class D101OtakeMaruStates : StateMachineBuilder
{
    public D101OtakeMaruStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HundredTonzeSwing>()
            .ActivateOnEnter<TenTonzeSlash>()
            .ActivateOnEnter<Disrobe1>()
            .ActivateOnEnter<VolcanicDebris>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 284, NameID = 6994, Incomplete = true)]
public class D101OtakeMaru(ModuleInit init) : BossModule(init, new(-68.8f, 126.6f), new ArenaBoundsCircle(20)); // TODO: arena from where players stood, not traced
