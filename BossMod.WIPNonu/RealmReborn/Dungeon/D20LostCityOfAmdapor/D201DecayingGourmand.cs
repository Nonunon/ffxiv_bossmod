namespace BossMod.RealmReborn.Dungeon.D20LostCityOfAmdapor.D201DecayingGourmand;

public enum OID : uint
{
    Boss = 0xA80, // R2.850, x1
    VoraciousMaw = 0xA81, // R2.850, x1, Part type
    Hecteyes = 0xA93, // R1.800, x3
    Exit = 0x1E850B, // R0.500, x2, EventObj type
    Actor1E8F2F = 0x1E8F2F, // R0.500, x4, EventObj type
    Actor1E8FB8 = 0x1E8FB8, // R2.000, x5, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    AutoAttack1 = 872, // Hecteyes->player, no cast, single-target
    Attractant = 1845, // Boss->player, no cast, single-target
    Devour = 1846, // Boss->player, no cast, single-target
    DirtySneeze = 1847, // Boss->player, no cast, single-target
    Beatdown = 1848, // Boss->self, 2.0s cast, range 3+R width 3 rect
    SporeCloud = 1849, // Boss->self, no cast, range 40+R circle
    Spit = 1850, // Boss->self, no cast, range 0 ???
    Inhale = 1854, // Boss->player, no cast, single-target
    DeathRay = 1913, // Hecteyes->player, no cast, single-target
    HexEye = 1914, // Hecteyes->self, 2.5s cast, range 3+R circle
}

public enum TetherID : uint
{
    Tether17 = 17, // Boss->player
}

class Beatdown(BossModule module) : Components.StandardAOEs(module, AID.Beatdown, new AOEShapeRect(5.85f, 1.5f));
class HexEye(BossModule module) : Components.StandardAOEs(module, AID.HexEye, 4.8f);

class HecteyesAdds(BossModule module) : Components.Adds(module, (uint)OID.Hecteyes);

class D201DecayingGourmandStates : StateMachineBuilder
{
    public D201DecayingGourmandStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HecteyesAdds>()
            .ActivateOnEnter<Beatdown>()
            .ActivateOnEnter<HexEye>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 22, NameID = 2556, Incomplete = true)]
public class D201DecayingGourmand(ModuleInit init) : BossModule(init, new(92f, -19.8f), new ArenaBoundsCircle(24)); // TODO: arena from where players stood, not traced
