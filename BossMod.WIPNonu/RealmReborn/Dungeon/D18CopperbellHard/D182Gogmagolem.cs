namespace BossMod.RealmReborn.Dungeon.D18CopperbellHard.D182Gogmagolem;

public enum OID : uint
{
    Boss = 0x94D, // R2.200, x1
    BlastingCap = 0x94F, // R0.600, x4
    KindlingSprite = 0x951, // R0.800, x6
    WaymakerBomb = 0xA7B, // R0.500, x1
    WaymakerBomb1 = 0x1E8FB7, // R0.500, x6, EventObj type
    Actor1E8FEA = 0x1E8FEA, // R0.500, x2, EventObj type
}

public enum AID : uint
{
    StoneSkull = 443, // Boss->player, no cast, single-target
    AutoAttack = 872, // Boss->player, no cast, single-target
    Fire = 966, // KindlingSprite->player, 1.0s cast, single-target
    Rockslide = 1681, // Boss->self, no cast, range 45+R width 8 rect
    Plaincracker = 1682, // Boss->self, 1.0s cast, range 6+R circle
    EarthenHeart = 1683, // Boss->location, 2.5s cast, range 6 circle
    DarkFireIII = 1685, // KindlingSprite->location, no cast, range 5 circle
    Burst = 1691, // WaymakerBomb->location, no cast, range 6 circle
    SelfDestruct = 1693, // BlastingCap->self, 2.0s cast, range 6+R circle
}

public enum IconID : uint
{
    Icon1 = 1, // player
}

class Plaincracker(BossModule module) : Components.StandardAOEs(module, AID.Plaincracker, 8.2f);
class EarthenHeart(BossModule module) : Components.StandardAOEs(module, AID.EarthenHeart, 6);
class SelfDestruct(BossModule module) : Components.StandardAOEs(module, AID.SelfDestruct, 6.6f);

// TODO: Icon1 -> Fire (cast type 1, range 0): 8/19 marks, 5.6s later, 1 hit, 1 marked at once

class KindlingSpriteAdds(BossModule module) : Components.Adds(module, (uint)OID.KindlingSprite);

class D182GogmagolemStates : StateMachineBuilder
{
    public D182GogmagolemStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<KindlingSpriteAdds>()
            .ActivateOnEnter<Plaincracker>()
            .ActivateOnEnter<EarthenHeart>()
            .ActivateOnEnter<SelfDestruct>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 18, NameID = 2285, Incomplete = true)]
public class D182Gogmagolem(ModuleInit init) : BossModule(init, new(27.9f, 110.9f), new ArenaBoundsCircle(21)); // TODO: arena from where players stood, not traced
