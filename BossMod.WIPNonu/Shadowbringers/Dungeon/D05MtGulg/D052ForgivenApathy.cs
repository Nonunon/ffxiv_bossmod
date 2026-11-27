namespace BossMod.Shadowbringers.Dungeon.D05MtGulg.D052ForgivenApathy;

public enum OID : uint
{
    Boss = 0x28F0, //R=8.4
    Helper = 0x233C, //R=0.5
    //trash that can be pulled into to miniboss
    ForgivenConformity = 0x28EE, //R=1.65
    ForgivenExtortion = 0x28EF, //R=2.7
    ForgivenPrejudice = 0x28F2, //R=3.6
}

public enum AID : uint
{
    AutoAttack = 870, // ForgivenConformity/ForgivenExtortion->player, no cast, single-target
    AutoAttack2 = 872, // ForgivenPrejudice->player, no cast, single-target
    RavenousBite = 16812, // ForgivenExtortion->player, no cast, single-target
    AetherialPull = 16242, // Boss->self, no cast, single-target
    AetherialPull2 = 16243, // Helper->self, no cast, range 50 circle, pull 50 between hitboxes, can most likely be ignored
    EarthShaker = 16244, // Boss->self, 5.0s cast, single-target
    EarthShaker2 = 16245, // Helper->self, 5.0s cast, range 60 60-degree cone
    Sanctification = 16814, // ForgivenPrejudice->self, 5.0s cast, range 12 90-degree cone
    PunitiveLight = 16815, // ForgivenPrejudice->self, 5.0s cast, range 20 circle
}

class PunitiveLight(BossModule module) : Components.CastInterruptHint(module, AID.PunitiveLight, true, true, "Raidwide", true);
class Sanctification(BossModule module) : Components.StandardAOEs(module, AID.Sanctification, new AOEShapeCone(12f, 45f.Degrees()));
class EarthShaker(BossModule module) : Components.StandardAOEs(module, AID.EarthShaker2, new AOEShapeCone(60f, 30f.Degrees()));

class D052ForgivenApathyStates : StateMachineBuilder
{
    public D052ForgivenApathyStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Sanctification>()
            .ActivateOnEnter<PunitiveLight>()
            .ActivateOnEnter<EarthShaker>();
    }
}

[ModuleInfo(Contributors = "Malediktus, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 659, NameID = 8267, Incomplete = true)]
public class D052ForgivenApathy(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
