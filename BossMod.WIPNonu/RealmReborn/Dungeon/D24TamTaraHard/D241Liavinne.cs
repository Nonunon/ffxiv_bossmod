namespace BossMod.RealmReborn.Dungeon.D24TamTaraHard.D241Liavinne;

public enum OID : uint
{
    Boss = 0xBEA, // R0.500, x1
    BestMan = 0xBE8, // R0.500, x20
    BestMan1 = 0xBE9, // R0.500, x3
}

public enum AID : uint
{
    AutoAttack = 872, // BestMan->player, no cast, single-target
    AutoAttack1 = 873, // Boss->player, no cast, single-target
    QuickNock = 2389, // Boss->player, no cast, range 8+R ?-degree cone
    Inhumanity = 2390, // Boss->player, no cast, single-target
    RottingArrow = 2391, // Boss->player, no cast, range 10 circle
    Tantrum = 2393, // Boss->self, 2.5s cast, range 60+R circle
    SpontaneousCombustion = 2394, // BestMan->self, no cast, range 60+R circle
}

public enum IconID : uint
{
    Icon189 = 189, // player
}

class Tantrum(BossModule module) : Components.RaidwideCast(module, AID.Tantrum);

// TODO: Icon189 -> SpontaneousCombustion (cast type 5, range 60): 1/2 marks, 1.1s later, 4 hit, 1 marked at once

class BestManAdds(BossModule module) : Components.Adds(module, (uint)OID.BestMan);

class D241LiavinneStates : StateMachineBuilder
{
    public D241LiavinneStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BestManAdds>()
            .ActivateOnEnter<Tantrum>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 24, NameID = 2852, Incomplete = true)]
public class D241Liavinne(ModuleInit init) : BossModule(init, new(38.2f, 91.9f), new ArenaBoundsCircle(16)); // TODO: arena from where players stood, not traced
