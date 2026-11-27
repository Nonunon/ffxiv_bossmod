namespace BossMod.Stormblood.Dungeon.D14SaintMociannesArboretumHard.D141Nullchu;

public enum OID : uint
{
    Boss = 0x242F, // R6.000, x1
    Helper = 0x233C, // R0.500, x24
    WitheredKaluk = 0x23D1, // R3.000, x5
    ArboretumLeech = 0x23D2, // R0.920, x6
    BloomingBiloko = 0x23D3, // R3.230, x2
    Raskovnik = 0x2430, // R1.600, x2
    ImmaculateApa = 0x250E, // R3.000, x1
    Actor1EA9F9 = 0x1EA9F9, // R0.500, x1, EventObj type
}

public enum AID : uint
{
    AutoAttack = 6499, // Boss->player, no cast, single-target
    VineWhip = 11848, // Boss->player, 3.0s cast, single-target
    OdiousAir = 11849, // Boss->self, 3.3s cast, range 8+R 120-degree cone
    FaultWarren = 11850, // Boss->players, 5.0s cast, range 6 circle
    Taproot = 11851, // Boss->self, 4.0s cast, single-target
    Taproot1 = 11852, // Helper->self, no cast, range 7 circle
    SludgeBomb = 11853, // Boss->self, no cast, single-target
    SludgeBomb1 = 11854, // Helper->self, 3.0s cast, range 6 circle
    Devour = 11855, // Boss->location, 4.0s cast, single-target
    OdiousAtmosphere = 11856, // Boss->self, 1.5s cast, range 40+R 180-degree cone
    OdiousAtmosphere1 = 11857, // Helper->self, no cast, range 40+R ?-degree cone
}

public enum IconID : uint
{
    Icon1 = 1, // player
    Icon62 = 62, // player
    Icon141 = 141, // player
}

class VineWhip(BossModule module) : Components.SingleTargetCast(module, AID.VineWhip);
class OdiousAir(BossModule module) : Components.StandardAOEs(module, AID.OdiousAir, new AOEShapeCone(14, 60.Degrees()));
class SludgeBomb1(BossModule module) : Components.StandardAOEs(module, AID.SludgeBomb1, 6);
class OdiousAtmosphere(BossModule module) : Components.StandardAOEs(module, AID.OdiousAtmosphere, new AOEShapeCone(46, 90.Degrees()));

class FaultWarrenStack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon62, AID.FaultWarren, 6, 5.1f);
class Taproot1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon141, AID.Taproot1, 7, 5.3f);
// TODO: Icon1 (1 marks) not followed by a known action on the marked player

class D141NullchuStates : StateMachineBuilder
{
    public D141NullchuStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<FaultWarrenStack>()
            .ActivateOnEnter<Taproot1Spread>()
            .ActivateOnEnter<VineWhip>()
            .ActivateOnEnter<OdiousAir>()
            .ActivateOnEnter<SludgeBomb1>()
            .ActivateOnEnter<OdiousAtmosphere>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 584, NameID = 7659, Incomplete = true)]
public class D141Nullchu(ModuleInit init) : BossModule(init, new(3.8f, -90.6f), new ArenaBoundsCircle(18)); // TODO: arena from where players stood, not traced
