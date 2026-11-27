namespace BossMod.RealmReborn.Dungeon.D21HalataliHard.D212Catoblepas;

public enum OID : uint
{
    Boss = 0xAC9, // R4.600, x1
    Helper = 0x1B2, // R0.500, x31, Helper type
    TaintedEye = 0xACF, // R4.600, x1, Part type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    DemonEye = 2099, // Boss->self, 8.0s cast, gaze (status 435 on whoever looks)
    BullCharge = 2101, // Boss->self, no cast, range 4+R width 3 rect
    ColdStare = 2102, // Boss->self, 2.5s cast, range 40+R 90-degree cone
    Jettatura = 2103, // Boss->self, 2.0s cast, single-target
    Jettatura1 = 2104, // Helper->location, 4.0s cast, range 8 circle
    BestialRoar = 2105, // Boss->self, no cast, range 50+R circle
}

class DemonEye(BossModule module) : Components.CastGaze(module, AID.DemonEye);
class ColdStare(BossModule module) : Components.StandardAOEs(module, AID.ColdStare, new AOEShapeCone(44.6f, 45.Degrees()));
class Jettatura1(BossModule module) : Components.StandardAOEs(module, AID.Jettatura1, 8);

class D212CatoblepasStates : StateMachineBuilder
{
    public D212CatoblepasStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DemonEye>()
            .ActivateOnEnter<ColdStare>()
            .ActivateOnEnter<Jettatura1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 21, NameID = 2598, Incomplete = true)]
// round room: circle fitted to the vnavmesh wall trace (64 wall points, median 0.42y off); an outer ring lies past a thin wall
public class D212Catoblepas(ModuleInit init) : BossModule(init, new(149, 225), new ArenaBoundsCircle(21.7f));
