namespace BossMod.Shadowbringers.Foray.DelubrumReginae.DRN2Dahu;

public enum OID : uint
{
    Boss = 0x30A6, // R4.6
    Marchosias = 0x30A7, // R2.5
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 6497, // Boss/CrownedMarchosias->player, no cast, single-target

    ReverberatingRoar = 22363, // Boss->self, no cast, single-target, visual (falling rocks)
    FallingRock = 22364, // Helper->location, 3.0s cast, range 4 circle puddle
    HotCharge = 22372, // Boss->location, 3.0s cast, width 8 rect charge

    AddAppear = 22360, // Marchosias/CrownedMarchosias->self, no cast, single-target, visual
    HeadDown = 22358, // Marchosias->location, 3.0s cast, width 4 rect charge
    LeftSidedShockwaveFirst = 22368, // Boss->self, 3.0s cast, range 20 180-degree cone
    RightSidedShockwaveFirst = 22369, // Boss->self, 3.0s cast, range 20 180-degree cone
    LeftSidedShockwaveSecond = 22370, // Boss->self, 1.0s cast, range 20 180-degree cone
    RightSidedShockwaveSecond = 22371, // Boss->self, 1.0s cast, range 20 180-degree cone
    FeralHowl = 22357, // Boss->self, 5.0s cast, single-target, visual (knockback)
    HuntersClaw = 22359, // Marchosias->self, 8.5s cast, range 8 circle puddle

    Firebreathe = 22373, // Boss->self, 5.0s cast, range 60 90-degree cone
    FirebreatheRotationVisual = 22361, // Boss->self, 5.0s cast, single-target, visual (rotating cone)
    FirebreatheRotation = 22362, // Boss->self, 0.5s cast, range 60 90-degree cone

    HeatBreath = 22374, // Boss->self/players, 4.0s cast, range 10 90-degree cone, tankbuster
    TailSwing = 22367, // Boss->self, 4.0s cast, range 10 circle
    RipperClaw = 22365 // Boss->self, 4.0s cast, range 10 90-degree cone
}

public enum IconID : uint
{
    RotateCW = 167, // Boss
    RotateCCW = 168 // Boss
}

// TODO: FeralHowl (BMR KnockbackFromCastTarget) not ported

// TODO: FirebreatheRotation (BMR GenericRotatingAOE) not ported

// TODO: Shockwave (BMR GenericAOEs) not ported

class DRN2DahuStates : StateMachineBuilder
{
    public DRN2DahuStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<FallingRock>()
            .ActivateOnEnter<HotCharge>()
            .ActivateOnEnter<Firebreathe>()
            .ActivateOnEnter<HeadDown>()
            .ActivateOnEnter<HuntersClaw>()
            .ActivateOnEnter<TailSwing>()
            .ActivateOnEnter<RipperClaw>();
    }
}

class FallingRock(BossModule module) : Components.StandardAOEs(module, AID.FallingRock, 4f);
class HotCharge(BossModule module) : Components.ChargeAOEs(module, AID.HotCharge, 4f)
{
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (((++NumCasts) & 1) == 0)
        {
            return;
        }
        hints.GoalZones.Add(AIHints.GoalSingleTarget(Module.PrimaryActor.CastInfo?.LocXZ ?? Arena.Center, 6f, 5f)); // follow the charge
    }
}

class Firebreathe(BossModule module) : Components.StandardAOEs(module, AID.Firebreathe, new AOEShapeCone(60f, 45f.Degrees()));
class HeadDown(BossModule module) : Components.ChargeAOEs(module, AID.HeadDown, 2f);
class HuntersClaw(BossModule module) : Components.StandardAOEs(module, AID.HuntersClaw, 8f);
// TODO: HeatBreath (BMR BaitAwayCast) not ported
class RipperClaw(BossModule module) : Components.StandardAOEs(module, AID.RipperClaw, new AOEShapeCone(10f, 45f.Degrees()));
class TailSwing(BossModule module) : Components.StandardAOEs(module, AID.TailSwing, 10f);

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus, LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 760, NameID = 9751, Incomplete = true)]
public class DRN2Dahu(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
