namespace BossMod.RealmReborn.Dungeon.D31AmdaporKeepHard.D311Anchag;

public enum OID : uint
{
    Boss = 0xD60, // R2.520, x2
    Anchag = 0xD25, // R0.500, x7
}

public enum AID : uint
{
    AutoAttack = 3164, // Boss->players, no cast, range 8+R ?-degree cone
    Geirrothr = 3165, // Boss->self, no cast, range 6+R ?-degree cone
    HallOfSorrow = 3166, // Boss->location, 3.0s cast, range 8 circle
    Valfodr = 3167, // Boss->player, 3.0s cast, width 6 rect charge
    Yggr = 3168, // Anchag->player/D61, no cast, single-target
}

public enum IconID : uint
{
    Icon15 = 15, // player
}

public enum TetherID : uint
{
    Tether30 = 30, // Boss->D61/player
}

class HallOfSorrow(BossModule module) : Components.StandardAOEs(module, AID.HallOfSorrow, 8);

// TODO: Icon15 -> Yggr (cast type 1, range 0): 1/2 marks, 8.5s later, 1 hit, 1 marked at once

class D311AnchagStates : StateMachineBuilder
{
    public D311AnchagStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HallOfSorrow>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 29, NameID = 3272, Incomplete = true)]
public class D311Anchag(ModuleInit init) : BossModule(init, new(-124.9f, 8.2f), new ArenaBoundsCircle(21)); // TODO: arena from where players stood, not traced
