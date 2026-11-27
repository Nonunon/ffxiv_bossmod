namespace BossMod.Heavensward.Raid.A3NLivingLiquid;

public enum OID : uint
{
    Boss = 0x132D, // R3.500, x1
    LiquidLimb = 0x132E, // R1.600, x1
    GearLubricant = 0x132F, // R1.000, x2
    HydrateCore = 0x1331, // R0.800, x2
    LivingLiquid = 0x1332, // R0.500, x23
    Actor1E8536 = 0x1E8536, // R2.000, x3, EventObj type
    Shortcut = 0x1E873C, // R0.500, x1, EventObj type
    Actor1E9998 = 0x1E9998, // R0.500, x3, EventObj type
}

public enum AID : uint
{
    Ability3874 = 3874, // Boss->self, no cast, single-target
    Ability3876 = 3876, // Boss->self, no cast, single-target
    Ability3878 = 3878, // Boss->self, no cast, single-target
    Ability3880 = 3880, // HydrateCore->self, no cast, single-target
    Hydromorph = 3881, // HydrateCore->self, no cast, single-target
    Ability4160 = 4160, // HydrateCore->self, no cast, single-target
    AutoAttack = 4845, // Boss->player, no cast, single-target
    FluidSwing = 4846, // Boss->self, no cast, range 8+R ?-degree cone
    Splash = 4847, // Boss->self, no cast, range 80+R circle
    ProteanWave = 4848, // Boss->self, 3.0s cast, range 36+R ?-degree cone
    ProteanWave1 = 4849, // LivingLiquid->self, 3.0s cast, range 39+R ?-degree cone
    Sluice = 4850, // Boss->self, 3.0s cast, single-target
    Sluice1 = 4851, // LivingLiquid->players, no cast, range 5 circle
    Sluice2 = 4852, // LivingLiquid->location, 3.0s cast, range 5 circle
    FluidSwing1 = 4853, // Boss->self, no cast, range 8+R ?-degree cone
    Valve = 4854, // Boss->self, no cast, single-target
    Cascade = 4855, // Boss->self, 4.0s cast, range 80+R circle
    Ferrofluid = 4858, // Boss->self, 6.0s cast, range 80 ???
    AutoAttack1 = 4859, // Boss->player, no cast, single-target
    AutoAttack2 = 4860, // Boss/LiquidLimb->player, no cast, single-target
    FluidStrike = 4861, // Boss->self, no cast, range 10+R ?-degree cone
    FluidStrike1 = 4862, // Boss/LiquidLimb->self, no cast, range 10+R ?-degree cone
    WashAway = 4863, // Boss->self, 3.0s cast, range 80+R circle
    Contamination = 4867, // Boss->player, no cast, single-target
    Drainage = 4868, // Boss->players, no cast, range 6 circle
    SevereContamination = 4869, // Boss->self, no cast, range 80+R circle
    Magnetism = 4871, // LivingLiquid->self, no cast, range 80 ???
    Ultramagnetism = 4872, // LivingLiquid->self, no cast, range 80 ???
    OilBlast = 4874, // GearLubricant->self, no cast, range 80+R circle
}

public enum IconID : uint
{
    Icon26 = 26, // player
    Icon48 = 48, // player
    Icon49 = 49, // player
}

public enum TetherID : uint
{
    Tether5 = 5, // player->Boss
    Tether38 = 38, // player->player
}

class Sluice2(BossModule module) : Components.StandardAOEs(module, AID.Sluice2, 5);
class Cascade(BossModule module) : Components.RaidwideCast(module, AID.Cascade);
class WashAway(BossModule module) : Components.RaidwideCast(module, AID.WashAway);

class Sluice1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon26, AID.Sluice1, 5, 6.1f);
// TODO: Icon48 -> Magnetism (cast type 6, range 80): 3/7 marks, 7.3s later, 2 hit, 1 marked at once
// TODO: Icon49 -> Sluice1 (cast type 2, range 5): 3/7 marks, 1.0s later, 1 hit, 1 marked at once

class LiquidLimbAdds(BossModule module) : Components.Adds(module, (uint)OID.LiquidLimb);
class GearLubricantAdds(BossModule module) : Components.Adds(module, (uint)OID.GearLubricant);

class A3NLivingLiquidStates : StateMachineBuilder
{
    public A3NLivingLiquidStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<LiquidLimbAdds>()
            .ActivateOnEnter<GearLubricantAdds>()
            .ActivateOnEnter<Sluice1Spread>()
            .ActivateOnEnter<Sluice2>()
            .ActivateOnEnter<Cascade>()
            .ActivateOnEnter<WashAway>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 114, NameID = 3765, Incomplete = true)]
public class A3NLivingLiquid(ModuleInit init) : BossModule(init, new(58.2f, -63.4f), new ArenaBoundsCircle(20)); // TODO: arena from where players stood, not traced
