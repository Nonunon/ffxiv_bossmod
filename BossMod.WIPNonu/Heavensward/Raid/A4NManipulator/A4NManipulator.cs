namespace BossMod.Heavensward.Raid.A4NManipulator;

public enum OID : uint
{
    Boss = 0xF3E, // R3.600, x1
    Helper = 0xF3F, // R0.500, x9
    SteamBit = 0xF40, // R0.600, x17
    SteamGasket = 0xF41, // R1.000, x13
    PanzerDoll = 0xF42, // R1.000, x2
    JagdDoll = 0xF43, // R0.800, x3
    SteamBit1 = 0x134D, // R0.600, x1
    Exit = 0x1E850B, // R0.500, x2, EventObj type
    Actor1E8536 = 0x1E8536, // R0.500-2.000, x2, EventObj type
    Actor1E99F6 = 0x1E99F6, // R0.500-2.000, x2, EventObj type
}

public enum AID : uint
{
    CarnageZero = 3934, // Boss->self, 3.0s cast, single-target
    HydrothermalMissile = 3936, // Boss->players, no cast, range 3 circle
    Discoid = 3937, // Boss->self, 3.0s cast, single-target
    EmergencyQuarantine = 3938, // Boss->self, 4.0s cast, single-target
    Carnage = 3939, // Boss->self, 5.0s cast, single-target
    AutoAttack = 3943, // SteamBit1->player, no cast, single-target
    Exhaust = 3949, // JagdDoll->self, no cast, range 8+R circle
    LaserAbsorption = 3951, // SteamBit->Boss/SteamBit, no cast, single-target
    AutoAttack1 = 3960, // JagdDoll->player, no cast, single-target
    MortalRevolution = 4013, // Boss->self, 6.0s cast, range 50 ???
    PerpetualRay = 4920, // Boss->player, no cast, single-target
    LaserDiffusion = 4921, // SteamBit->players, no cast, range 4 circle
    Explosion = 4922, // SteamGasket->self, no cast, range 4 circle
    Panzerfaust = 4923, // PanzerDoll->player, no cast, single-target
    AutoAttack2 = 5008, // PanzerDoll->player, no cast, single-target
    PerpetualRay1 = 5047, // Boss->player, no cast, single-target
    JudgmentNisi = 5053, // Boss->player, 3.0s cast, single-target
    JudgmentNisi1 = 5054, // Helper->player, 3.5s cast, single-target
    SeedOfTheSky = 5072, // Helper->location, 3.0s cast, range 5 circle
    MortalRevolution1 = 5096, // Helper->self, 6.0s cast, range 10 circle
}

public enum IconID : uint
{
    Icon31 = 31, // player
    Icon36 = 36, // player
    Icon37 = 37, // player
}

public enum TetherID : uint
{
    Tether17 = 17, // SteamBit->player
}

class JudgmentNisi(BossModule module) : Components.SingleTargetCast(module, AID.JudgmentNisi);
class JudgmentNisi1(BossModule module) : Components.SingleTargetCast(module, AID.JudgmentNisi1);
class SeedOfTheSky(BossModule module) : Components.StandardAOEs(module, AID.SeedOfTheSky, 5);
class MortalRevolution1(BossModule module) : Components.StandardAOEs(module, AID.MortalRevolution1, 10);

// TODO: Icon31 (7 marks) not followed by a known action on the marked player
// TODO: Icon36 -> PerpetualRay1 (cast type 1, range 0): 1/7 marks, 0.9s later, 1 hit, 1 marked at once
// TODO: Icon37 -> LaserDiffusion (cast type 2, range 4): 1/7 marks, 2.7s later, 1 hit, 1 marked at once

class LaserDiffusionSpread(BossModule module) : Components.UniformStackSpread(module, 0, 4, alwaysShowSpreads: true)
{
    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == (uint)TetherID.Tether17 && WorldState.Actors.Find(tether.Target) is var target && target != null)
            AddSpread(target, WorldState.FutureTime(5.3f));
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == (uint)TetherID.Tether17)
        {
            var id = tether.Target;
            Spreads.RemoveAll(sp => sp.Target.InstanceID == id);
        }
    }

    public override void Update()
    {
        Spreads.RemoveAll(sp => sp.Activation.AddSeconds(1) < WorldState.CurrentTime);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.LaserDiffusion)
            Spreads.RemoveAll(sp => spell.Targets.Any(t => t.ID == sp.Target.InstanceID));
    }
}

class PanzerDollAdds(BossModule module) : Components.Adds(module, (uint)OID.PanzerDoll);
class JagdDollAdds(BossModule module) : Components.Adds(module, (uint)OID.JagdDoll);

class A4NManipulatorStates : StateMachineBuilder
{
    public A4NManipulatorStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<PanzerDollAdds>()
            .ActivateOnEnter<JagdDollAdds>()
            .ActivateOnEnter<LaserDiffusionSpread>()
            .ActivateOnEnter<JudgmentNisi>()
            .ActivateOnEnter<JudgmentNisi1>()
            .ActivateOnEnter<SeedOfTheSky>()
            .ActivateOnEnter<MortalRevolution1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 115, NameID = 3772, Incomplete = true)]
public class A4NManipulator(ModuleInit init) : BossModule(init, new(0, -2), new ArenaBoundsCircle(21)); // TODO: core spot where players stood (91% of samples), not traced; some samples ~100y out
