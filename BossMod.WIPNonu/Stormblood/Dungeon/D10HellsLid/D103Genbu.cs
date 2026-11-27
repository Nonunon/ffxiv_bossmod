namespace BossMod.Stormblood.Dungeon.D10HellsLid.D103Genbu;

public enum OID : uint
{
    Boss = 0x20BF, // R3.500, x1
    Helper = 0x18D6, // R0.500, x62, Helper type
    ChelonianGate = 0x2116, // R9.000, x1
    ActorFA442 = 0xFA442, // R0.500, x1, EventNpc type
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    Caduceus = 10191, // Boss->player, no cast, single-target
    HellOfWater = 10192, // Boss->self, 3.0s cast, range 50 width 7 cross
    HellOfWaste = 10193, // Boss->self, 3.0s cast, single-target
    HellOfWaste1 = 10194, // Helper->players, no cast, range 8 circle
    HellOfWaves = 10195, // Boss->self, 3.0s cast, range 40+R circle
    SinisterTide = 10196, // Boss->self, 1.0s cast, single-target
    SinisterTide1 = 10197, // Helper->self, no cast, range 8 ???
    DivineCataract = 10199, // Boss->self, no cast, range 40+R circle
    ShellShower = 10320, // Helper->self, no cast, range 8 ???
}

public enum IconID : uint
{
    Icon43 = 43, // player
}

class HellOfWater(BossModule module) : Components.StandardAOEs(module, AID.HellOfWater, new AOEShapeCross(50, 3.5f));
class HellOfWaves(BossModule module) : Components.RaidwideCast(module, AID.HellOfWaves);

class HellOfWaste1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon43, AID.HellOfWaste1, 8, 3.1f);

class ChelonianGateAdds(BossModule module) : Components.Adds(module, (uint)OID.ChelonianGate);

class D103GenbuStates : StateMachineBuilder
{
    public D103GenbuStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ChelonianGateAdds>()
            .ActivateOnEnter<HellOfWaste1Spread>()
            .ActivateOnEnter<HellOfWater>()
            .ActivateOnEnter<HellOfWaves>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 284, NameID = 6996, Incomplete = true)]
public class D103Genbu(ModuleInit init) : BossModule(init, new(64.9f, -472.8f), new ArenaBoundsCircle(16)); // TODO: arena from where players stood, not traced
