namespace BossMod.Heavensward.Raid.A6NVortexer;

public enum OID : uint
{
    Boss = 0x15D0, // R2.250, x1
    GelidGaol = 0x15D1, // R2.880, x1
    Waterspout = 0x15D2, // R3.200, x1
    Helper = 0x15D3, // R0.500, x49, Helper type
    Actor1E8FB8 = 0x1E8FB8, // R2.000, x9, EventObj type
    Actor1E958C = 0x1E958C, // R0.500, x4, EventObj type
    Actor1E958D = 0x1E958D, // R0.500, x4, EventObj type
}

public enum AID : uint
{
    ElementalJammer = 5659, // Boss->self, 3.0s cast, single-target
    BallisticMissile = 5666, // Boss->self, no cast, single-target
    AutoAttack = 5920, // Boss->player, no cast, single-target
    BruteForce = 5921, // Boss->player, no cast, single-target
    UltraFlash = 5922, // Boss->self, 8.0s cast, range 80+R circle
    CrashingWave = 5924, // Helper->self, no cast, range 8 circle
    EarthMissile = 5926, // Helper->location, 3.0s cast, range 5 circle
    IceMissile = 5927, // Helper->player, no cast, range 6 circle
    SuperCyclone = 5928, // Boss->self, 3.0s cast, range 80+R circle
}

public enum IconID : uint
{
    Icon67 = 67, // player
    Icon68 = 68, // player
}

class UltraFlash(BossModule module) : Components.RaidwideCast(module, AID.UltraFlash);
class EarthMissile(BossModule module) : Components.StandardAOEs(module, AID.EarthMissile, 5);
class SuperCyclone(BossModule module) : Components.RaidwideCast(module, AID.SuperCyclone);

class IceMissileSpread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon67, AID.IceMissile, 6, 5.3f);
// TODO: Icon68 (2 marks) not followed by a known action on the marked player

class A6NVortexerStates : StateMachineBuilder
{
    public A6NVortexerStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<IceMissileSpread>()
            .ActivateOnEnter<UltraFlash>()
            .ActivateOnEnter<EarthMissile>()
            .ActivateOnEnter<SuperCyclone>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 137, NameID = 4706, Incomplete = true)]
public class A6NVortexer(ModuleInit init) : BossModule(init, new(-1.4f, -317.2f), new ArenaBoundsCircle(23)); // TODO: arena from where players stood, not traced
