namespace BossMod.RealmReborn.Dungeon.D24TamTaraHard.D243AvereBravearm;

public enum OID : uint
{
    Boss = 0xBF3, // R1.800, x1
    GroomToBe = 0xBF0, // R0.500, x14
    BestGargoyle = 0xBF1, // R2.300, x6
    BestVodoriga = 0xBF2, // R1.200, x4
    EddaPureheart = 0xBF4, // R0.500, x1
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    RedWedding = 2402, // EddaPureheart->self, no cast, range 50+R circle
    EyesForYou = 2403, // Boss->self, no cast, range 6+R ?-degree cone
    HeadOverHeels = 2404, // Boss->player, no cast, single-target
    Desolation = 2406, // BestGargoyle->self, 2.5s cast, range 55+R width 6 rect
    TerrorEye = 2407, // BestVodoriga->location, 2.5s cast, range 6 circle
}

class Desolation(BossModule module) : Components.StandardAOEs(module, AID.Desolation, new AOEShapeRect(57.3f, 3));
class TerrorEye(BossModule module) : Components.StandardAOEs(module, AID.TerrorEye, 6);

// Grooms-to-be crawl from the edge to Edda in the middle; each one that reaches her lights one of the 6 floor runes and makes
// Red Wedding hit harder (wiki), so they are killed before the boss
class GroomToBeAdds(BossModule module) : Components.Adds(module, (uint)OID.GroomToBe, 1);

class D243AvereBravearmStates : StateMachineBuilder
{
    public D243AvereBravearmStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<GroomToBeAdds>()
            .ActivateOnEnter<Desolation>()
            .ActivateOnEnter<TerrorEye>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 24, NameID = 2860, Incomplete = true)]
public class D243AvereBravearm(ModuleInit init) : BossModule(init, new(-50.9f, -12.2f), new ArenaBoundsCircle(20)); // navmesh: a 20y round room centred on Edda's runes
