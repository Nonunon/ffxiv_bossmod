namespace BossMod.Heavensward.Raid.A6NBlaster;

public enum OID : uint
{
    Boss = 0x15CB, // R2.250, x1
    BlasterMirage = 0x15CC, // R2.250, x4
    SteamBomb = 0x15CD, // R1.000, x3
    Brawler = 0x15CE, // R2.250, x1
    Swindler = 0x15CF, // R2.250, x1
    Vortexer = 0x15D0, // R2.250, x1
    GelidGaol = 0x15D1, // R2.880, x1
    Waterspout = 0x15D2, // R3.200, x1
    Helper = 0x15D3, // R0.500, x49, Helper type
    Exit = 0x1E850B, // R0.500, x1, EventObj type
    Actor1E8F2F = 0x1E8F2F, // R0.500, x4, EventObj type
    Actor1E8FB8 = 0x1E8FB8, // R2.000, x9, EventObj type
    Actor1E958C = 0x1E958C, // R0.500, x4, EventObj type
    Actor1E958D = 0x1E958D, // R0.500, x4, EventObj type
    Exit1 = 0x1E9941, // R2.000, x1, EventObj type
    Actor1E9FC8 = 0x1E9FC8, // R2.000, x1, EventObj type
}

public enum AID : uint
{
    BallisticMissile = 5620, // Boss->self, no cast, single-target
    Attachment = 5633, // Brawler->self, no cast, single-target
    ElementalJammer = 5659, // Vortexer->self, 3.0s cast, single-target
    BallisticMissile1 = 5666, // Vortexer->self, no cast, single-target
    AutoAttack = 5897, // Boss->player, no cast, single-target
    BruteForce = 5898, // Boss->player, no cast, single-target
    MindBlast = 5899, // Boss->self, no cast, range 80+R circle
    Minefield = 5901, // Helper->location, 3.0s cast, range 5 circle
    Mine = 5902, // SteamBomb->self, no cast, range 12 circle
    Mirage = 5906, // BlasterMirage->location, no cast, range 5 circle
    Supercharge = 5907, // BlasterMirage->self, 5.0s cast, range 70+R width 5 rect
    AutoAttack1 = 5908, // Brawler->player, no cast, single-target
    MagickedMark = 5909, // Brawler->player, no cast, single-target
    SingleBuster = 5911, // Brawler->self, no cast, range 70+R width 8 rect
    DoubleBuster = 5912, // Brawler->self, no cast, range 70+R width 16 rect
    RocketDrill = 5913, // Brawler->player, no cast, single-target
    AutoAttack2 = 5914, // Swindler->player, no cast, single-target
    MagickedMark1 = 5915, // Swindler->player, no cast, single-target
    Height = 5916, // Swindler->self, 5.0s cast, single-target
    HeightError = 5917, // Helper->player, no cast, single-target
    Enumeration = 5918, // Helper->self, no cast, range 5 ???
    BioArithmeticks = 5919, // Swindler->self, 3.0s cast, range 80+R circle
    AutoAttack3 = 5920, // Vortexer->player, no cast, single-target
    BruteForce1 = 5921, // Vortexer->player, no cast, single-target
    UltraFlash = 5922, // Vortexer->self, 8.0s cast, range 80+R circle
    CrashingWave = 5924, // Helper->self, no cast, range 8 circle
    EarthMissile = 5926, // Helper->location, 3.0s cast, range 5 circle
    IceMissile = 5927, // Helper->player, no cast, range 6 circle
    SuperCyclone = 5928, // Vortexer->self, 3.0s cast, range 80+R circle
}

public enum IconID : uint
{
    Icon8 = 8, // player
    Icon37 = 37, // player
    Icon64 = 64, // player
    Icon66 = 66, // player
    Icon67 = 67, // player
    Icon68 = 68, // player
}

class Minefield(BossModule module) : Components.StandardAOEs(module, AID.Minefield, 5);
class Supercharge(BossModule module) : Components.StandardAOEs(module, AID.Supercharge, new AOEShapeRect(72.25f, 2.5f));
class BioArithmeticks(BossModule module) : Components.RaidwideCast(module, AID.BioArithmeticks);
class UltraFlash(BossModule module) : Components.RaidwideCast(module, AID.UltraFlash);
class EarthMissile(BossModule module) : Components.StandardAOEs(module, AID.EarthMissile, 5);
class SuperCyclone(BossModule module) : Components.RaidwideCast(module, AID.SuperCyclone);

class MirageSpread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon8, AID.Mirage, 5, 5.1f);
class IceMissileSpread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon67, AID.IceMissile, 6, 5.3f);
// TODO: Icon37 -> HeightError (cast type 1, range 0): 1/24 marks, 5.1s later, 1 hit, 8 marked at once
// TODO: Icon64 -> Enumeration (cast type 6, range 5): 1/1 marks, 5.1s later, 1 hit, 1 marked at once
// TODO: Icon66 -> Enumeration (cast type 6, range 5): 1/1 marks, 5.1s later, 1 hit, 1 marked at once
// TODO: Icon68 (2 marks) not followed by a known action on the marked player

class A6NBlasterStates : StateMachineBuilder
{
    public A6NBlasterStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<MirageSpread>()
            .ActivateOnEnter<IceMissileSpread>()
            .ActivateOnEnter<Minefield>()
            .ActivateOnEnter<Supercharge>()
            .ActivateOnEnter<BioArithmeticks>()
            .ActivateOnEnter<UltraFlash>()
            .ActivateOnEnter<EarthMissile>()
            .ActivateOnEnter<SuperCyclone>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 137, NameID = 4699, Incomplete = true)]
public class A6NBlaster(ModuleInit init) : BossModule(init, new(0, -230), new ArenaBoundsRect(22, 112)); // TODO: four platforms along z (about -320, -260, -200, -140), one per boss; this box only spans them. The module ends when the first Blaster dies, so Brawler, Swindler and Vortexer need their own handling
