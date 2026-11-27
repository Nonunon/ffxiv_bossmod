namespace BossMod.Stormblood.Dungeon.D12SwallowsCompass.D122Daidarabotchi;

public enum OID : uint
{
    Boss = 0x21D8, // R12.000, x1
    Helper = 0x18D6, // R0.500, x37, Helper type
    WhiteBaboon = 0x222F, // R1.050, x5
    SaiTaisui = 0x224C, // R1.950, x2
    Actor1EA98A = 0x1EA98A, // R0.500, x1, EventObj type
    Actor1EA98B = 0x1EA98B, // R0.500, x1, EventObj type
    Actor1EA98C = 0x1EA98C, // R0.500, x1, EventObj type
}

public enum AID : uint
{
    GreaterPalm = 11163, // Boss->self, no cast, single-target
    GreaterPalm1 = 11164, // Boss->self, no cast, single-target
    GreaterPalm2 = 11165, // Helper->self, 4.5s cast, range 40+R width 20 rect
    GreaterPalm3 = 11166, // Helper->self, 4.5s cast, range 40+R width 20 rect
    Tributary = 11167, // Boss->self, 4.0s cast, single-target
    Tributary1 = 11168, // Helper->self, 3.0s cast, range 40+R 30-degree cone
    Mythmaker = 11171, // Boss->self, no cast, single-target
    Mythmaker1 = 11172, // Helper->self, no cast, range 40+R circle
    MountainFalls = 11173, // Helper->player, 5.0s cast, range 8 circle
    AutoAttack = 11473, // Boss->player, no cast, single-target
}

public enum IconID : uint
{
    Icon1 = 1, // player
    Icon135 = 135, // player
}

class GreaterPalm2(BossModule module) : Components.StandardAOEs(module, AID.GreaterPalm2, new AOEShapeRect(40.5f, 10));
class GreaterPalm3(BossModule module) : Components.StandardAOEs(module, AID.GreaterPalm3, new AOEShapeRect(40.5f, 10));
class Tributary1(BossModule module) : Components.StandardAOEs(module, AID.Tributary1, new AOEShapeCone(40.5f, 15.Degrees()));

class MountainFallsSpread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon135, AID.MountainFalls, 8, 5.1f);
// TODO: Icon1 (2 marks) not followed by a known action on the marked player

class D122DaidarabotchiStates : StateMachineBuilder
{
    public D122DaidarabotchiStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<MountainFallsSpread>()
            .ActivateOnEnter<GreaterPalm2>()
            .ActivateOnEnter<GreaterPalm3>()
            .ActivateOnEnter<Tributary1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 536, NameID = 7202, Incomplete = true)]
public class D122Daidarabotchi(ModuleInit init) : BossModule(init, new(26.2f, 312.4f), new ArenaBoundsCircle(20)); // TODO: arena from where players stood, not traced
