namespace BossMod.Heavensward.Raid.A5NRatfinx;

public enum OID : uint
{
    Boss = 0x14E9, // R1.400, x1
    Helper = 0x19A, // R0.500, x13
    Smartbomb = 0x14EA, // R1.600, x6
    Gobbledygroper = 0x14ED, // R3.700, x1
    GlassyEyedCobra = 0x14EF, // R1.200, x1
    Exit = 0x1E850B, // R0.500, x1, EventObj type
    Actor1E8536 = 0x1E8536, // R2.000, x2, EventObj type
    Shortcut = 0x1E873C, // R0.500, x1, EventObj type
    Actor1E8E9B = 0x1E8E9B, // R0.500, x1, EventObj type
    Actor1E8F2F = 0x1E8F2F, // R0.500, x4, EventObj type
    Actor1E8FB8 = 0x1E8FB8, // R2.000, x6, EventObj type
    Actor1E958B = 0x1E958B, // R0.500, x2, EventObj type
    Actor1E958F = 0x1E958F, // R0.500, x1, EventObj type
    Actor1E9590 = 0x1E9590, // R0.500, x1, EventObj type
    Actor1E9591 = 0x1E9591, // R0.500, x1, EventObj type
    Actor1E965F = 0x1E965F, // R0.500, x1, EventObj type
    Actor1E9786 = 0x1E9786, // R2.000, x1, EventObj type
    Actor1E9877 = 0x1E9877, // R2.000, x1, EventObj type
    Exit1 = 0x1E9941, // R2.000, x1, EventObj type
    Actor1E9C4D = 0x1E9C4D, // R0.500, x4, EventObj type
    Actor1E9C59 = 0x1E9C59, // R2.000, x1, EventObj type
    KoboldKey = 0x1E9DC4, // R2.000, x1, EventObj type
    KoboldKey1 = 0x1E9DC5, // R2.000, x1, EventObj type
    Actor1E9FB5 = 0x1E9FB5, // R2.000, x1, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Gobbledygroper/GlassyEyedCobra->player, no cast, single-target
    SteelScales = 5517, // GlassyEyedCobra->self, 3.0s cast, single-target
    BombsAway = 5520, // Boss->self, 2.0s cast, single-target
    BigBurst = 5521, // Smartbomb->self, no cast, range 35 circle
    Boost = 5522, // Boss->self, 6.0s cast, single-target
    Gobswing = 5523, // Boss->self, no cast, range 50 circle
    TheLionsBreath = 5524, // Gobbledygroper->self, no cast, range 6+R ?-degree cone
    Gobjab = 5525, // Boss->player, no cast, single-target
    Gobstraight = 5526, // Boss->self, no cast, range 40+R width 4 rect
    AutoAttack1 = 5527, // Boss->player, no cast, single-target
    Guzzle = 5528, // Boss->self, no cast, single-target
    Ability5529 = 5529, // Helper->self, no cast, single-target
    AutoAttack2 = 5530, // Boss->player, no cast, single-target
    Relaxant = 5531, // Boss->self, no cast, single-target
    ShockTherapy = 5532, // Boss->self, 3.0s cast, single-target
    ShockTherapy1 = 5533, // Helper->self, no cast, range 45 circle
    Glupgloop = 5534, // Boss->location, 3.0s cast, range 8 circle
    Ability5767 = 5767, // Helper->self, no cast, single-target
}

public enum IconID : uint
{
    Icon23 = 23, // player
}

public enum TetherID : uint
{
    Tether16 = 16, // player->Helper
}

class Glupgloop(BossModule module) : Components.StandardAOEs(module, AID.Glupgloop, 8);

// TODO: Icon23 -> Glupgloop (cast type 2, range 8): 1/6 marks, 8.2s later, 1 hit, 1 marked at once

class SmartbombAdds(BossModule module) : Components.Adds(module, (uint)OID.Smartbomb);
class GobbledygroperAdds(BossModule module) : Components.Adds(module, (uint)OID.Gobbledygroper);
class GlassyEyedCobraAdds(BossModule module) : Components.Adds(module, (uint)OID.GlassyEyedCobra);

class A5NRatfinxStates : StateMachineBuilder
{
    public A5NRatfinxStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<SmartbombAdds>()
            .ActivateOnEnter<GobbledygroperAdds>()
            .ActivateOnEnter<GlassyEyedCobraAdds>()
            .ActivateOnEnter<Glupgloop>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 136, NameID = 4687, Incomplete = true)]
public class A5NRatfinx(ModuleInit init) : BossModule(init, new(-3.8f, -198.1f), new ArenaBoundsCircle(29)); // TODO: arena from where players stood, not traced
