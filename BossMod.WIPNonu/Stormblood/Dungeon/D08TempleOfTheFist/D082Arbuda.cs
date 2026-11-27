namespace BossMod.Stormblood.Dungeon.D08TempleOfTheFist.D082Arbuda;

public enum OID : uint
{
    Boss = 0x1B55, // R2.800, x1
    Arbuda = 0x18D6, // R0.500, x45
    TheWayOfTheBlade = 0x1B8D, // R0.600, x4
    TheWayOfTheFist = 0x1B8F, // R0.600, x4
    Marjorie = 0xF8A73, // R0.500, x1, EventNpc type
    Actor1EA350 = 0x1EA350, // R2.000, x3, EventObj type
    Actor1EA4E0 = 0x1EA4E0, // R2.000, x40, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    FourfoldShear = 8153, // Boss->players, 4.0s cast, single-target
    CardinalShift = 8154, // Boss->self, no cast, range 80+R circle
    ForeAndAft = 8155, // Boss->self, 3.8s cast, single-target
    PortAndStar = 8156, // Boss->self, 3.8s cast, single-target
    Shear = 8157, // Arbuda->self, 4.0s cast, range 30+R ?-degree cone
    KillerInstinct = 8158, // Boss->self, 3.0s cast, single-target
    Ability8159 = 8159, // Arbuda->self, no cast, single-target
    CounterParry = 8160, // Arbuda->player, no cast, single-target
    Hellseal = 8161, // Boss->self, 4.5s cast, single-target
    Hellseal1 = 8162, // Arbuda->player, no cast, single-target
    Tapas = 8163, // Boss->self, 3.0s cast, single-target
    Tapas1 = 8164, // Arbuda->location, 3.0s cast, range 5 circle
    Hellseal2 = 8207, // Arbuda->player, no cast, single-target
}

public enum IconID : uint
{
    Icon88 = 88, // player
    Icon89 = 89, // player
}

class FourfoldShear(BossModule module) : Components.SingleTargetCast(module, AID.FourfoldShear);
class Tapas1(BossModule module) : Components.StandardAOEs(module, AID.Tapas1, 5);

// TODO: Icon88 -> Hellseal1 (cast type 1, range 0): 1/2 marks, 6.4s later, 1 hit, 2 marked at once
// TODO: Icon89 -> Hellseal1 (cast type 1, range 0): 1/2 marks, 6.4s later, 1 hit, 2 marked at once

class Shear(BossModule module) : Components.StandardAOEs(module, AID.Shear, new AOEShapeCone(30.5f, 22.5f.Degrees()));

class D082ArbudaStates : StateMachineBuilder
{
    public D082ArbudaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Shear>()
            .ActivateOnEnter<FourfoldShear>()
            .ActivateOnEnter<Tapas1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 236, NameID = 6118, Incomplete = true)]
public class D082Arbuda(ModuleInit init) : BossModule(init, new(-248.4f, -100.5f), new ArenaBoundsCircle(18)); // TODO: arena from where players stood, not traced
