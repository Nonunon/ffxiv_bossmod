namespace BossMod.RealmReborn.Dungeon.D25StoneVigilHard.D251Gorynich;

public enum OID : uint
{
    Boss = 0xBB6, // R5.300, x1
    HaranguingHarrier = 0xBA7, // R0.500, x4
    VigilHeir = 0xBB7, // R1.000, x2
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    AutoAttack1 = 872, // VigilHeir->player, no cast, single-target
    Rake = 2293, // Boss->player, 3.0s cast, single-target
    TheLionsBreath = 2294, // Boss->self, 3.0s cast, range 6+R ?-degree cone
    Swinge = 2295, // Boss->self, 3.0s cast, range 40+R ?-degree cone
    AgonyCone = 2296, // VigilHeir->self, 2.7s cast on death, range 20+R 60-degree cone
    Agony = 2297, // VigilHeir->self, 2.7s cast on death, range 15 circle
}

public enum TetherID : uint
{
    Tether5 = 5, // VigilHeir->Boss
}

class Rake(BossModule module) : Components.SingleTargetCast(module, AID.Rake);
// TODO: angles unconfirmed (swinge hit players up to 20 degrees off its axis, lion's breath never hit anyone)
class TheLionsBreath(BossModule module) : Components.StandardAOEs(module, AID.TheLionsBreath, new AOEShapeCone(11.3f, 60.Degrees()));
class Swinge(BossModule module) : Components.StandardAOEs(module, AID.Swinge, new AOEShapeCone(45.3f, 45.Degrees()));
// Each Vigil Heir casts one of these as it dies (wiki: the boss gains Haste and Damage Up if it's caught in it); the cone was
// missing from the first skeleton (2296, 2026-12-03 shared AST log), its 60 degrees from the VFX name, not measured.
class Agony(BossModule module) : Components.StandardAOEs(module, AID.Agony, 15);
class AgonyCone(BossModule module) : Components.StandardAOEs(module, AID.AgonyCone, new AOEShapeCone(21, 30.Degrees()));

class VigilHeirAdds(BossModule module) : Components.Adds(module, (uint)OID.VigilHeir);

class D251GorynichStates : StateMachineBuilder
{
    public D251GorynichStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<VigilHeirAdds>()
            .ActivateOnEnter<Rake>()
            .ActivateOnEnter<TheLionsBreath>()
            .ActivateOnEnter<Swinge>()
            .ActivateOnEnter<Agony>()
            .ActivateOnEnter<AgonyCone>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2778, Incomplete = true)]
public class D251Gorynich(ModuleInit init) : BossModule(init, new(-52.5f, 9.1f), new ArenaBoundsCircle(20)); // TODO: arena from where players stood, they spread 35y north-south but only 18y east-west
