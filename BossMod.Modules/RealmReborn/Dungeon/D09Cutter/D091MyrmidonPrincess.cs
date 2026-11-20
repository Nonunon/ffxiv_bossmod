namespace BossMod.RealmReborn.Dungeon.D09Cutter.D091MyrmidonPrincess;

public enum OID : uint
{
    Boss = 0x48FB, // R3.000, x1
    MyrmidonMarshal = 0x48FC, // R2.400, spawn during fight; tethers boss and gives it vuln down
    MyrmidonGuard = 0x48FD, // R1.950, spawn during fight
    MyrmidonSoldier = 0x48FE, // R1.050, spawn during fight
    Helper = 0x233C, // R0.500, x1
}

public enum AID : uint
{
    AutoAttack = 870, // Boss/MyrmidonMarshal/MyrmidonGuard/MyrmidonSoldier->player, no cast, single-target
    StoneIIVisual = 44226, // Boss->self, 2.3+0.7s cast, single-target
    StoneII = 44227, // Helper->location, 3.0s cast, range 5 circle
    Silence = 44228, // Boss->player, 5.0s cast, single-target, interruptible
    MandibleBite = 44229, // Boss->self, 2.5s cast, range 6+R 90-degree cone
    Protection = 44230, // MyrmidonMarshal->Boss, no cast, single-target
    TrapJaws = 44231, // MyrmidonSoldier/MyrmidonGuard->player, no cast, single-target
}

public enum SID : uint
{
    VulnerabilityDown = 350, // MyrmidonMarshal->Boss, extra=0x0
}

public enum TetherID : uint
{
    Protection = 345, // MyrmidonMarshal->Boss
}

class StoneII(BossModule module) : Components.StandardAOEs(module, AID.StoneII, 5);
class Silence(BossModule module) : Components.CastInterruptHint(module, AID.Silence);
class MandibleBite(BossModule module) : Components.StandardAOEs(module, AID.MandibleBite, new AOEShapeCone(9, 45.Degrees()));

class D091MyrmidonPrincessStates : StateMachineBuilder
{
    public D091MyrmidonPrincessStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<StoneII>()
            .ActivateOnEnter<Silence>()
            .ActivateOnEnter<MandibleBite>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 12, NameID = 1585)]
public class D091MyrmidonPrincess(ModuleInit init) : BossModule(init, new(-25, 201), new ArenaBoundsCircle(20))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.MyrmidonMarshal), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.MyrmidonGuard), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.MyrmidonSoldier), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var e in hints.PotentialTargets)
        {
            e.Priority = (OID)e.Actor.OID switch
            {
                OID.MyrmidonMarshal => 2,
                OID.Boss => 0,
                _ => 1
            };
        }
    }
}
