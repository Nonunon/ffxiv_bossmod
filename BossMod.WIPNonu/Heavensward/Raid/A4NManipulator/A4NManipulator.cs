namespace BossMod.Heavensward.Raid.A4NManipulator;

public enum OID : uint
{
    Boss = 0xF3E, // R3.600, x1
    Helper = 0xF3F, // R0.500, x7, mixed types
    Actor1e8536 = 0x1E8536, // R2.000, x1, EventObj type
    Exit = 0x1E850B, // R0.500, x1, EventObj type
    Actor1e99f6 = 0x1E99F6, // R2.000, x1, EventObj type
    RightForeleg = 0x100B, // R2.500-2.700, x2, mixed types
    LeftForeleg = 0x100C, // R2.500-2.700, x2, mixed types
    RightHindleg = 0x100D, // R2.700, x1, Part type
    LeftHindleg = 0x100E, // R2.700, x1, Part type
    LaserBit = 0x134D, // R0.600, x1
    SteamGasket = 0xF41, // R1.000, x0 (spawn during fight)
    PanzerDoll = 0xF42, // R1.000, x0 (spawn during fight)
    SteamBit = 0xF40, // R0.600, x0 (spawn during fight)
    JagdDoll = 0xF43 // R0.800, x0 (spawn during fight)
}

public enum AID : uint
{
    AetherochemicalLaser = 3943, // LaserBit->player, no cast, single-target
    HydrothermalMissile = 3936, // Boss->players, no cast, range 3 circle
    Discoid = 3937, // Boss->self, 3.0s cast, single-target
    Explosion = 4922, // SteamGasket->self, no cast, range 4 circle
    PerpetualRay1 = 4920, // Boss->player, no cast, single-target
    EmergencyQuarantine = 3938, // Boss->self, 4.0s cast, single-target
    SeedOfTheSky = 5072, // Helper->location, 3.0s cast, range 5 circle
    AutoAttack = 5008, // PanzerDoll->player, no cast, single-target
    Panzerfaust = 4923, // PanzerDoll->player, no cast, single-target
    MortalRevolution = 4013, // Boss->self, 6.0s cast, range 50 ???
    MortalRevolutionQuarantine = 5096, // Helper->self, 6.0s cast, range 10 circle
    Carnage = 3939, // Boss->self, 5.0s cast, single-target
    LaserAbsorption = 3951, // SteamBit->Boss/SteamBit, no cast, single-target
    LaserDiffusion = 4921, // SteamBit->players, no cast, range 4 circle
    ForwardCannon = 3960, // JagdDoll->player, no cast, single-target
    Exhaust = 3949, // JagdDoll->self, no cast, range 8+R circle
    CarnageZero = 3934, // Boss->self, 3.0s cast, single-target
    JudgmentNisiA = 5053, // Boss->player, 3.0s cast, single-target
    JudgmentNisiB = 5054, // Helper->player, 3.5s cast, single-target
    PerpetualRay2 = 5047, // Boss->player, no cast, single-target
}

public enum SID : uint
{
    Heavy = 1141, // none->SteamGasket, extra=0x50
    StunResistance = 39, // none->LeftForeleg, extra=0x0
    Quarantine = 932, // none->player, extra=0x0
    LuminousAetheroplasm = 706, // JagdDoll->player, extra=0x1/0x2
    DecreeNisiA = 707, // Boss->player, extra=0x5/0x4/0x3/0x2/0x1
    DecreeNisiB = 708, // Helper->player, extra=0x5/0x4/0x3/0x2/0x1
}

public enum IconID : uint
{
    Discoid = 31, // player->self
    NisiA = 37, // player->self
    NisiB = 36, // player->self
}

public enum TetherID : uint
{
    Carnage = 17, // SteamBit->player
}

class MortalRevolution(BossModule module) : Components.RaidwideCast(module, AID.MortalRevolution);
class SeedOfTheSky(BossModule module) : Components.StandardAOEs(module, AID.SeedOfTheSky, 5f);
class MortalRevolutionQuarantine(BossModule module) : Components.StandardAOEs(module, AID.MortalRevolutionQuarantine, 10f);
class EmergencyQuarantine(BossModule module) : Components.CastHint(module, AID.EmergencyQuarantine, "Two players get quarantined");
class CarnageZero(BossModule module) : Components.CastHint(module, AID.CarnageZero, "Lasers target random players");
class LaserDiffusion(BossModule module) : Components.BaitAwayTethers(module, new AOEShapeCircle(4f), (uint)TetherID.Carnage, centerAtTarget: true);
class ManipulatorAdds(BossModule module) : Components.AddsMulti(module, [(uint)OID.PanzerDoll, (uint)OID.JagdDoll], 1);

// TODO: SteamGasket (BMR Voidzone) not ported

// TODO: Exhaust (BMR Voidzone) not ported

// TODO: JudgmentNisi (BMR BossComponent) not ported; Nonu skeleton kept the casts as tankbusters
class JudgmentNisiA(BossModule module) : Components.SingleTargetCast(module, AID.JudgmentNisiA);
class JudgmentNisiB(BossModule module) : Components.SingleTargetCast(module, AID.JudgmentNisiB);

class A4NManipulatorStates : StateMachineBuilder
{
    public A4NManipulatorStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<JudgmentNisiA>()
            .ActivateOnEnter<JudgmentNisiB>()
            .ActivateOnEnter<MortalRevolution>()
            .ActivateOnEnter<SeedOfTheSky>()
            .ActivateOnEnter<MortalRevolutionQuarantine>()
            .ActivateOnEnter<EmergencyQuarantine>()
            .ActivateOnEnter<CarnageZero>()
            .ActivateOnEnter<LaserDiffusion>()
            .ActivateOnEnter<ManipulatorAdds>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 115, NameID = 3772, Incomplete = true)]
public class A4NManipulator(ModuleInit init) : BossModule(init, default, new ArenaBoundsCircle(24f))
{
    private static readonly uint[] _legs = [(uint)OID.RightForeleg, (uint)OID.LeftForeleg];

    protected override bool CheckPull() => base.CheckPull() || _legs.SelectMany(Enemies).Any(a => a.InCombat);

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy, true);
        Arena.Actors(_legs.SelectMany(Enemies), ArenaColor.Enemy);
    }
}
