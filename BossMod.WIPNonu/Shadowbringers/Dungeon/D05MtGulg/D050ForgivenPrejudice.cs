namespace BossMod.Shadowbringers.Dungeon.D05MtGulg.D050ForgivenPrejudice;

public enum OID : uint
{
    Boss = 0x28F2, //R=3.6-5.112
    ForgivenConformity = 0x28EE, //R=1.65
    ForgivenExtortion = 0x28EF, //R=2.7-4.509
    ForgivenVenery = 0x28F1, //R=1.6-2.0
    ForgivenApathy = 0x28F0 //R=8.4
}

public enum AID : uint
{
    AutoAttack = 870, // ForgivenExtortion/ForgivenVenery->player, no cast, single-target
    AutoAttack2 = 872, // Boss->player, no cast, single-target
    RavenousBite = 16812, // ForgivenExtortion->player, no cast, single-target
    SanctifiedAero = 16813, // ForgivenVenery->self, 5.0s cast, range 40 width 8 rect
    PunitiveLight = 16815, // Boss->self, 5.0s cast, range 20 circle
    Sanctification = 16814 // Boss->self, 5.0s cast, range 12 90-degree cone
}

class SanctifiedAero(BossModule module) : Components.StandardAOEs(module, AID.SanctifiedAero, new AOEShapeRect(40, 4));
class PunitiveLight(BossModule module) : Components.CastInterruptHint(module, AID.PunitiveLight, true, true, "Raidwide", true);
class Sanctification(BossModule module) : Components.StandardAOEs(module, AID.Sanctification, new AOEShapeCone(12, 45.Degrees()));

class D050ForgivenPrejudiceStates : StateMachineBuilder
{
    public D050ForgivenPrejudiceStates(BossModule module) : base(module)
    {
        // a trash pull before Forgiven Apathy: done once the pack is dead or Apathy engages
        TrivialPhase()
            .ActivateOnEnter<Sanctification>()
            .ActivateOnEnter<PunitiveLight>()
            .ActivateOnEnter<SanctifiedAero>()
            .Raw.Update = () => D050ForgivenPrejudice.Pack.All(oid => module.Enemies(oid).All(e => e.IsDead))
                || module.Enemies(OID.ForgivenApathy).Any(e => e.InCombat || e.IsTargetable);
    }
}

[ModuleInfo(Contributors = "Malediktus, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 659, NameID = 8269, Incomplete = true)]
public class D050ForgivenPrejudice(ModuleInit init) : SimpleBossModule(init)
{
    public static readonly uint[] Pack = [(uint)OID.Boss, (uint)OID.ForgivenVenery, (uint)OID.ForgivenExtortion, (uint)OID.ForgivenConformity];

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Pack.SelectMany(Enemies), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.ForgivenApathy), ArenaColor.Enemy);
    }

    private bool PackInCombat() => Pack.Any(oid => Enemies(oid).Any(e => e.InCombat));

    protected override bool CheckPull() => PackInCombat();

    // reset must mirror the pull: SimpleBossModule resets when the primary leaves combat, which would reload and re-pull every frame while only adds fight
    public override bool CheckReset() => !PackInCombat();
}
