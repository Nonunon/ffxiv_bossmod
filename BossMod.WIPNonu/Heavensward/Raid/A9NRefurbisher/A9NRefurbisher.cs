namespace BossMod.Heavensward.Raid.A9NRefurbisher;

public enum OID : uint
{
    Boss = 0x18CD, // R8.400, x1
    PanzerDollScrap = 0x18CE, // R1.500, x7
    GobtankScrap = 0x18CF, // R3.600, x3
    VangobScrap = 0x18D0, // R2.380, x3
    Scrap = 0x18D1, // R1.800, x12
    FullMetalFaust = 0x18D2, // R2.500, x1
    PowerGenerator = 0x18D3, // R1.000, x4
    PowerGenerator1 = 0x1EA1AD, // R0.500, x6, EventObj type
}

public enum AID : uint
{
    AutoAttack = 871, // PanzerDollScrap/VangobScrap/FullMetalFaust->player, no cast, single-target
    AutoAttack1 = 4055, // GobtankScrap->player, no cast, single-target
    RightArmReassembly = 6702, // Boss->self, no cast, single-target
    Ability6837 = 6837, // PanzerDollScrap->self, no cast, single-target
    Ability6838 = 6838, // VangobScrap->self, no cast, single-target
    Ability6839 = 6839, // GobtankScrap->self, no cast, single-target
    AutoAttack2 = 6910, // Boss->player, no cast, single-target
    EnergyDischarge = 6922, // PowerGenerator->self, no cast, range 6 circle
    Stockpile = 6924, // Boss->self, 5.0s cast, range 50 circle
    Scrap = 6925, // Boss->self, no cast, range 30+R width 8 rect
    ScrapBurst = 6926, // Boss->self, 3.0s cast, range 50 ???
    Scrapline = 6928, // Boss->self, 5.0s cast, range 30+R 270-degree cone
    PanzerVor = 7173, // FullMetalFaust->self, 5.0s cast, range 50+R circle
    Kaltstrahl = 7174, // FullMetalFaust->self, no cast, range 6+R ?-degree cone
    Panzerschreck = 7175, // FullMetalFaust->self, no cast, range 100 circle
}

public enum IconID : uint
{
    Icon23 = 23, // player
}

public enum TetherID : uint
{
    Tether12 = 12, // FullMetalFaust->Boss
    Tether17 = 17, // PanzerDollScrap/GobtankScrap/VangobScrap->player
    Tether41 = 41, // PanzerDollScrap/FullMetalFaust->Boss
}

class Stockpile(BossModule module) : Components.RaidwideCast(module, AID.Stockpile);
class Scrapline(BossModule module) : Components.StandardAOEs(module, AID.Scrapline, new AOEShapeCone(38.4f, 135.Degrees()));
class PanzerVor(BossModule module) : Components.RaidwideCast(module, AID.PanzerVor);

// TODO: Icon23 -> Kaltstrahl (cast type 3, range 6): 2/24 marks, 3.0s later, 2.5 hit, 4 marked at once

class PanzerDollScrapAdds(BossModule module) : Components.Adds(module, (uint)OID.PanzerDollScrap);
class GobtankScrapAdds(BossModule module) : Components.Adds(module, (uint)OID.GobtankScrap);
class VangobScrapAdds(BossModule module) : Components.Adds(module, (uint)OID.VangobScrap);
class FullMetalFaustAdds(BossModule module) : Components.Adds(module, (uint)OID.FullMetalFaust);

class A9NRefurbisherStates : StateMachineBuilder
{
    public A9NRefurbisherStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<PanzerDollScrapAdds>()
            .ActivateOnEnter<GobtankScrapAdds>()
            .ActivateOnEnter<VangobScrapAdds>()
            .ActivateOnEnter<FullMetalFaustAdds>()
            .ActivateOnEnter<Stockpile>()
            .ActivateOnEnter<Scrapline>()
            .ActivateOnEnter<PanzerVor>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 186, NameID = 5170, Incomplete = true)]
public class A9NRefurbisher(ModuleInit init) : BossModule(init, new(1.3f, -246.9f), new ArenaBoundsCircle(20)); // TODO: arena from where players stood, not traced
