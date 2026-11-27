namespace BossMod.Heavensward.Dungeon.D01DuskVigil.D012SerYuhelmeric;

public enum OID : uint
{
    Boss = 0xE8A, // R0.900, x1
    FrozenChirurgeon = 0xD25, // R0.500, x14, Helper type
    FrozenKnight = 0xE8B, // R0.700, x7
    FrozenChirurgeon1 = 0xE8C, // R0.700, x7
    HailstormSprite = 0xEE6, // R0.960, x9
    BarracksDoor = 0x1E98B9, // R2.000, x2, EventObj type
    TornJournalPage = 0x1E98BD, // R0.500, x2, EventObj type
    TornJournalPage1 = 0x1E98BF, // R0.500, x2, EventObj type
    Actor1E98C1 = 0x1E98C1, // R2.000, x2, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss/FrozenKnight->player/3943, no cast, single-target
    Skullsplinter = 3677, // Boss->player, 5.0s cast, single-target
    Tumulus = 3678, // Boss->self, 3.0s cast, range 6 circle
    DeathSpiral = 3680, // Boss->self, 3.0s cast, range 30 circle
    Overturn = 3682, // FrozenKnight->self, 5.0s cast, range 20+R 90-degree cone
    DeadAlive = 3683, // FrozenKnight->self, 3.0s cast, single-target
    Rictus = 3684, // FrozenKnight->self, 5.0s cast, range 10 circle
    Blizzard = 3686, // FrozenChirurgeon1->player/3945, 3.0s cast, single-target
    BlackEruption = 3687, // FrozenChirurgeon1->self, 3.0s cast, single-target
    BlackEruption1 = 3688, // FrozenChirurgeon->location, 3.0s cast, range 5 circle
    LifelessWind = 3689, // FrozenChirurgeon1->self, 5.0s cast, range 10 circle
    BrainDrain = 3691, // Boss->self, 3.0s cast, range 60+R circle
    DarkBlizzardIII = 4833, // FrozenChirurgeon1->location, 3.0s cast, range 5 circle
    HellSlash = 5019, // Boss->player, no cast, single-target
}

public enum IconID : uint
{
    Icon218 = 218, // player
}

class Skullsplinter(BossModule module) : Components.SingleTargetCast(module, AID.Skullsplinter);
class Tumulus(BossModule module) : Components.StandardAOEs(module, AID.Tumulus, 6);
class DeathSpiral(BossModule module) : Components.RaidwideCast(module, AID.DeathSpiral);
class Overturn(BossModule module) : Components.StandardAOEs(module, AID.Overturn, new AOEShapeCone(20.7f, 45.Degrees()));
class Rictus(BossModule module) : Components.StandardAOEs(module, AID.Rictus, 10);
class Blizzard(BossModule module) : Components.SingleTargetCast(module, AID.Blizzard);
class BlackEruption1(BossModule module) : Components.StandardAOEs(module, AID.BlackEruption1, 5);
class LifelessWind(BossModule module) : Components.StandardAOEs(module, AID.LifelessWind, 10);
class BrainDrain(BossModule module) : Components.RaidwideCast(module, AID.BrainDrain);
class DarkBlizzardIII(BossModule module) : Components.StandardAOEs(module, AID.DarkBlizzardIII, 5);

// TODO: Icon218 -> Skullsplinter (cast type 1, range 0): 3/9 marks, 5.1s later, 1 hit, 1 marked at once

class FrozenKnightAdds(BossModule module) : Components.Adds(module, (uint)OID.FrozenKnight);
class FrozenChirurgeon1Adds(BossModule module) : Components.Adds(module, (uint)OID.FrozenChirurgeon1);

class D012SerYuhelmericStates : StateMachineBuilder
{
    public D012SerYuhelmericStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<FrozenKnightAdds>()
            .ActivateOnEnter<FrozenChirurgeon1Adds>()
            .ActivateOnEnter<Skullsplinter>()
            .ActivateOnEnter<Tumulus>()
            .ActivateOnEnter<DeathSpiral>()
            .ActivateOnEnter<Overturn>()
            .ActivateOnEnter<Rictus>()
            .ActivateOnEnter<Blizzard>()
            .ActivateOnEnter<BlackEruption1>()
            .ActivateOnEnter<LifelessWind>()
            .ActivateOnEnter<BrainDrain>()
            .ActivateOnEnter<DarkBlizzardIII>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 36, NameID = 3406, Incomplete = true)]
public class D012SerYuhelmeric(ModuleInit init) : BossModule(init, new(193.5f, -122.3f), new ArenaBoundsCircle(21)); // TODO: arena from where players stood, not traced
